# Results

_Updated 2026-12-10 21:27. Newest result per model and benchmark; scores are 0-100 (± is the spread over repeats). One PDF per run in [reports/](../reports/)._

| Model | Bugs: find | Bugs: fix (easy) | Bugs: fix (hard) | Small functions (easy) | Small functions (hard) | Instructions | Smoke test | Large systems (easy) | Large systems (hard) | Tools: Git | Tools: SQLite | Tools: Unity |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **qwen3.6:35b** | 90.9 | 100 | 54.7 | – | – | 98.2 | – | 62.5 | 39 | 98 | 100 | 87.8 |
| **qwen4:35b-a3b** | – | – | – | 95.8 | 91.7 | – | 100 ±0 | – | – | – | – | – |

## Measurements

Averages over the repeats of each benchmark.

### Bugs: find

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 34.1 | 284.9 | 2408 | 1491.9 s | 83.3% | 83.3% | 26.2 min | 23.6% | 30.1% | 13.6 GB | 7 GB | 461.5 MB/s | 0 |

### Bugs: fix (easy)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 43.5 | 2197.4 | 15173 | 95.2 s | 100% | 100% | 5.2 min | 17.1% | 45.6% | 16.6 GB | 7.1 GB | 2972.6 MB/s | 0 |

### Bugs: fix (hard)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 35 | 3853.9 | 36714 | 7283.2 s | 33.3% | 33.3% | 146.5 min | 21.7% | 39.4% | 21.6 GB | 7.1 GB | 779.3 MB/s | 0 |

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

### Large systems (easy)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 29.8 | 2876.9 | 41323 | 2887 s | 0% | 0% | 86 min | 22.2% | 33.7% | 19.5 GB | 7.1 GB | 964.8 MB/s | 0 |

### Large systems (hard)

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 34.3 | 2829.1 | 65405 | 15483.2 s | 0% | 0% | 352.2 min | 20.6% | 45.4% | 22.4 GB | 7.1 GB | 1662.2 MB/s | 0 |

### Tools: Git

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 42.8 | 4837.3 | 15936 | 160.5 s | 80% | 100% | 9.1 min | 17.5% | 46.2% | 20.5 GB | 6.9 GB | 3458.7 MB/s | 0 |

### Tools: SQLite

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 45.3 | 2310.5 | 15670 | 30.1 s | 100% | 100% | 4.4 min | 17.1% | 46.2% | 22.3 GB | 6.9 GB | 3038 MB/s | 0 |

### Tools: Unity

| Model | Writing tok/s | Reading tok/s | Max context | Thinking | Passed 1st try | Passed | Time | CPU | GPU | RAM peak | VRAM peak | RAM→VRAM | Reloads |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| qwen3.6:35b | 19 | 2987.7 | 20175 | 1700.4 s | 25% | 75% | 52.5 min | 21.5% | 44.2% | 26.5 GB | 7.1 GB | 904 MB/s | 0 |

## Machines

- run 20261209-194152: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261209-200259: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261209-203544: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261209-215759: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261210-163917: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261210-194101: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
- run 20261210-203358: LENOVO Yoga Pro 9 16IMH9: NVIDIA GeForce RTX 4070 Laptop GPU 8.0 GB; Intel(R) Core(TM) Ultra 9 185H; 62.4 GB RAM; Ollama 0.40.21, context 65536
