# Results

_Updated 2026-12-09 21:34. Newest result per model and benchmark; scores are 0-100 (± is the spread over repeats). One PDF per run in [reports/](../reports/)._

| Model | Small functions (easy) | Small functions (hard) | Instructions | Smoke test |
|---|---|---|---|---|
| **qwen3.6:35b** | – | – | 98.2 | – |
| **qwen4:35b-a3b** | 95.8 | 91.7 | – | 100 ±0 |

## Measurements

Averages over the repeats of each benchmark.

### Small functions (easy)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen4:35b-a3b | 25.6 | 256.5 | 810 | 229.2 s | 83.3% | 100% | 5.7 min | 22.2% | 30.4% | 15.4 GB | 6.9 GB | 398.6 MB/s | 0 |

### Small functions (hard)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen4:35b-a3b | 25 | 295.3 | 2156 | 726.2 s | 66.7% | 100% | 16.4 min | 22.8% | 30.7% | 16 GB | 6.9 GB | 350.4 MB/s | 0 |

### Instructions

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 40.9 | 1676.6 | 8292 | 3221.8 s | 93.9% | 97% | 58.5 min | 21.9% | 31% | 18.9 GB | 7 GB | 371.5 MB/s | 0 |

### Smoke test

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen4:35b-a3b | 23.5 | 4312.1 | 6433 | 2.2 s | 100% | 100% | 0.4 min | 17.8% | 40.9% | 12.8 GB | 7.1 GB | 3133.7 MB/s | 2 |

## Machines

- run 20261209-194152: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261209-200259: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261209-203544: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
