"""A small client for Ollama's HTTP API (standard library only)."""
import json
import urllib.error
import urllib.request


class OllamaError(RuntimeError):
    pass


class Ollama:
    def __init__(self, url: str):
        self.url = url.rstrip("/")

    def _call(self, path: str, body: dict | None = None, timeout: float = 600):
        data = json.dumps(body).encode() if body is not None else None
        req = urllib.request.Request(self.url + path, data=data,
                                     headers={"Content-Type": "application/json"})
        try:
            with urllib.request.urlopen(req, timeout=timeout) as resp:
                return json.loads(resp.read() or b"{}")
        except urllib.error.HTTPError as e:
            raise OllamaError(f"{path}: HTTP {e.code} {e.read().decode(errors='replace')[:300]}") from e
        except (urllib.error.URLError, OSError) as e:
            raise OllamaError(f"can't reach Ollama at {self.url} ({e})") from e

    def version(self) -> str:
        return self._call("/api/version", timeout=5)["version"]

    def installed(self) -> dict[str, dict]:
        return {m["name"]: m for m in self._call("/api/tags", timeout=10).get("models", [])}

    def loaded(self) -> list[dict]:
        return self._call("/api/ps", timeout=10).get("models", [])

    def pull(self, model: str, on_progress=print) -> None:
        """Streams the download so long pulls show progress."""
        req = urllib.request.Request(self.url + "/api/pull",
                                     data=json.dumps({"model": model}).encode(),
                                     headers={"Content-Type": "application/json"})
        last = ""
        with urllib.request.urlopen(req, timeout=None) as resp:
            for line in resp:
                msg = json.loads(line)
                if "error" in msg:
                    raise OllamaError(f"pull {model}: {msg['error']}")
                status = msg.get("status", "")
                if msg.get("total"):
                    status += f" {msg.get('completed', 0) * 100 // msg['total']}%"
                if status != last:
                    on_progress(f"  {model}: {status}")
                    last = status

    def chat(self, model: str, messages: list[dict], **options) -> dict:
        """Native chat call. Returns the full reply, including Ollama's timing fields."""
        body = {"model": model, "messages": messages, "stream": False}
        if options:
            body["options"] = options
        return self._call("/api/chat", body)

    def chat_stream(self, model: str, messages: list[dict], tools: list | None = None, **options):
        """Native chat, streamed: yields each piece as Ollama sends it (the last has the timings)."""
        body = {"model": model, "messages": messages, "stream": True}
        if tools:
            body["tools"] = tools
        if options:
            body["options"] = options
        req = urllib.request.Request(self.url + "/api/chat", data=json.dumps(body).encode(),
                                     headers={"Content-Type": "application/json"})
        try:
            with urllib.request.urlopen(req, timeout=3600) as resp:
                for line in resp:
                    if line.strip():
                        piece = json.loads(line)
                        if "error" in piece:
                            raise OllamaError(f"chat {model}: {piece['error']}")
                        yield piece
        except urllib.error.HTTPError as e:
            raise OllamaError(f"/api/chat: HTTP {e.code} {e.read().decode(errors='replace')[:300]}") from e
        except (urllib.error.URLError, OSError) as e:
            raise OllamaError(f"can't reach Ollama at {self.url} ({e})") from e

    def chat_openai(self, model: str, prompt: str, max_tokens: int = 64) -> str:
        """Through the OpenAI-compatible endpoint, which is what the agent uses. It can't set the
        context length, so the model loads with the server's default: that's what doctor checks."""
        reply = self._call("/v1/chat/completions", {
            "model": model, "max_tokens": max_tokens,
            "messages": [{"role": "user", "content": prompt}]})
        return reply["choices"][0]["message"].get("content") or ""

    def unload(self, model: str) -> None:
        self._call("/api/generate", {"model": model, "keep_alive": 0}, timeout=60)


def tokens_per_second(reply: dict) -> tuple[float, float]:
    """(writing, reading) tokens per second from a native reply's timing fields."""
    def rate(count, ns):
        return round(reply.get(count, 0) / (reply.get(ns) or 1) * 1e9, 1)
    return rate("eval_count", "eval_duration"), rate("prompt_eval_count", "prompt_eval_duration")
