# Results

_Updated 2026-12-09 19:43. Newest result per model and benchmark; scores are 0-100 (± is the spread over repeats). One PDF per run in [reports/](../reports/)._

| Model | Smoke test |
|---|---|
| **qwen4:35b-a3b** | 100 ±0 |

## Measurements

Averages over the repeats of each benchmark.

### Smoke test

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen4:35b-a3b | 23.5 | 4312.1 | 6433 | 2.2 s | 100% | 100% | 0.4 min | 17.8% | 40.9% | 12.8 GB | 7.1 GB | 3133.7 MB/s | 2 |

## Machines

- run 20261209-194152: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
