"""The recording proxy between the agent and Ollama.

It passes every request through, but asks Ollama to stream chat replies so it can timestamp
thinking and answering, and reads Ollama's exact timings from the last piece. The agent gets the
reply in the form it asked for (streamed or whole), so it behaves exactly as without the proxy.
"""
import hashlib
import http.client
import json
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlsplit

from .recorder import CallTimer

CHAT = "/v1/chat/completions"


def _merge_tool_calls(acc: list, deltas: list) -> None:
    """Ollama sends each tool call whole, but OpenAI-style streams may split one: merge by index."""
    for d in deltas:
        i = d.get("index", len(acc))
        while len(acc) <= i:
            acc.append({"id": None, "type": "function", "function": {"name": "", "arguments": ""}})
        call = acc[i]
        call["id"] = d.get("id") or call["id"]
        fn = d.get("function") or {}
        call["function"]["name"] += fn.get("name") or ""
        call["function"]["arguments"] += fn.get("arguments") or ""


class _Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.0"       # the connection closes after each reply: simple streaming
    upstream: tuple[str, int] = ("127.0.0.1", 11434)

    def log_message(self, *args):       # keep the benchmark's output clean
        pass

    def _conn(self) -> http.client.HTTPConnection:
        return http.client.HTTPConnection(*self.upstream, timeout=3600)

    def _passthrough(self, method: str, body: bytes | None) -> None:
        conn = self._conn()
        conn.request(method, self.path, body=body,
                     headers={"Content-Type": self.headers.get("Content-Type", "application/json")})
        resp = conn.getresponse()
        data = resp.read()
        self.send_response(resp.status)
        self.send_header("Content-Type", resp.getheader("Content-Type", "application/json"))
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        self._passthrough("GET", None)

    def do_POST(self):
        body = self.rfile.read(int(self.headers.get("Content-Length") or 0))
        if self.path.split("?")[0] != CHAT:
            return self._passthrough("POST", body)
        try:
            request = json.loads(body)
        except ValueError:
            return self._passthrough("POST", body)
        self._chat(request)

    def _chat(self, request: dict) -> None:
        client_stream = bool(request.get("stream"))
        up = dict(request, stream=True, stream_options={"include_usage": True})
        model = request.get("model", "?")
        timer = CallTimer("agent", model)
        conn = self._conn()
        conn.request("POST", CHAT, body=json.dumps(up), headers={"Content-Type": "application/json"})
        resp = conn.getresponse()
        if resp.status != 200:
            data = resp.read()
            timer.finish(error=f"HTTP {resp.status}: {data[:300].decode(errors='replace')}")
            self.send_response(resp.status)
            self.send_header("Content-Type", "application/json")
            self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            self.wfile.write(data)
            return

        if client_stream:
            self.send_response(200)
            self.send_header("Content-Type", "text/event-stream")
            self.send_header("Cache-Control", "no-cache")
            self.end_headers()

        content, reasoning, tool_calls = [], [], []
        finish_reason, usage, timings, first = None, {}, {}, None
        for raw in resp:
            line = raw.strip()
            if not line.startswith(b"data:"):
                continue
            payload = line[5:].strip()
            if payload == b"[DONE]":
                break
            chunk = json.loads(payload)
            first = first or chunk
            usage = chunk.get("usage") or usage
            timings = chunk.get("timings") or timings
            for choice in chunk.get("choices") or []:
                delta = choice.get("delta") or {}
                if delta.get("reasoning"):
                    reasoning.append(delta["reasoning"])
                    timer.thinking()
                if delta.get("content"):
                    content.append(delta["content"])
                    timer.answer()
                if delta.get("tool_calls"):
                    _merge_tool_calls(tool_calls, delta["tool_calls"])
                    timer.answer(tool_calls=len(delta["tool_calls"]))
                finish_reason = choice.get("finish_reason") or finish_reason
            if client_stream:
                # The usage piece goes to the agent only if it asked for usage itself.
                if chunk.get("choices") or (request.get("stream_options") or {}).get("include_usage"):
                    self.wfile.write(b"data: " + payload + b"\n\n")
                    self.wfile.flush()
        if client_stream:
            self.wfile.write(b"data: [DONE]\n\n")
            self.wfile.flush()

        timer.finish(
            prompt_tokens=usage.get("prompt_tokens"),
            completion_tokens=usage.get("completion_tokens"),
            cached_tokens=(usage.get("prompt_tokens_details") or {}).get("cached_tokens"),
            reading_tps=timings.get("prompt_per_second"),
            writing_tps=timings.get("predicted_per_second"),
            prompt_ms=timings.get("prompt_ms"), predicted_ms=timings.get("predicted_ms"),
            think_chars=sum(map(len, reasoning)), finish_reason=finish_reason,
            empty=not content and not tool_calls,
            bad_tool_args=sum(1 for c in tool_calls if not _valid_json(c["function"]["arguments"])),
            # short fingerprints of each call (tool + arguments), to spot an agent repeating itself
            tool_sigs=[hashlib.sha1((c["function"]["name"] + c["function"]["arguments"]).encode()).hexdigest()[:10]
                       for c in tool_calls],
        )
        if client_stream:
            return

        message = {"role": "assistant", "content": "".join(content)}
        if reasoning:
            message["reasoning"] = "".join(reasoning)
        if tool_calls:
            message["tool_calls"] = tool_calls
        reply = {"id": (first or {}).get("id", "chatcmpl-proxy"), "object": "chat.completion",
                 "created": (first or {}).get("created", int(time.time())), "model": model,
                 "system_fingerprint": (first or {}).get("system_fingerprint"),
                 "choices": [{"index": 0, "message": message, "finish_reason": finish_reason}],
                 "usage": usage}
        data = json.dumps(reply).encode()
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)


def _valid_json(text: str) -> bool:
    try:
        json.loads(text or "{}")
        return True
    except ValueError:
        return False


class Proxy:
    """Runs in a background thread for the whole benchmark run."""

    def __init__(self, ollama_url: str, port: int, bind: str = "127.0.0.1"):
        u = urlsplit(ollama_url)
        handler = type("Handler", (_Handler,), {"upstream": (u.hostname, u.port or 80)})
        self.server = ThreadingHTTPServer((bind, port), handler)
        self.server.daemon_threads = True
        self.port = port
        self.thread = threading.Thread(target=self.server.serve_forever, daemon=True)

    def __enter__(self):
        self.thread.start()
        return self

    def __exit__(self, *exc):
        self.server.shutdown()
        self.server.server_close()
