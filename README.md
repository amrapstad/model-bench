# model-bench

Compares local LLMs on a set of benchmarks, using the same setup the models run in day to day:
**Ollama** serves the model on the host, and an **OpenHands** agent runs in a **Docker** container
and talks to it.

> Work in progress: the benchmarks themselves are still to be added.

## Setup

| Part | What | Where |
|---|---|---|
| Model server | Ollama (systemd service on the host), OpenAI-compatible API at `http://127.0.0.1:11434/v1` | [`setup/ollama-override.conf`](setup/ollama-override.conf) |
| Agent | OpenHands SDK + tools in a Docker container; only the task's workspace is mounted in | [`setup/openhands.Dockerfile`](setup/openhands.Dockerfile) |

Current Ollama settings (`/etc/systemd/system/ollama.service.d/override.conf`):

- 64K context (`OLLAMA_CONTEXT_LENGTH=65536`), the same for every model so results compare fairly
- flash attention, `q8_0` KV cache
- one model loaded at a time, kept loaded for 30 minutes

### Requirements

- Linux with an NVIDIA GPU (tested: RTX 4070 Laptop, 8 GB) and enough RAM for MoE models that spill
  out of the GPU
- Ollama, Docker
- The models you want to compare: `ollama pull <model>`

## Layout

```
setup/      how the model server and the agent container are configured
```

Planned: `benchmarks/` (one folder per benchmark), `results/` (reports; per-run output is ignored).
