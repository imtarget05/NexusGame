# NexusGame — Performance Report

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux (`Unix 6.18.65.0`), **4 vCPUs**, **.NET 8.0.34** (Release build, median of 7 runs after warmup).

## ThreatMath Serial vs. Parallel Benchmark
Measured directly against `Assets/NexusGame/Core/GameRules.cs` (`ThreatMath.Score`):

| Batch Size (`N`) | Serial Median (ms) | Parallel Median (ms) | Speedup (`Serial / Parallel`) | Finding |
|---:|---:|---:|---:|---|
| 50,000 | 0.688 | 0.918 | 0.75x | Thread-pool overhead dominates |
| 500,000 | 4.009 | 7.434 | 0.54x | Still below crossover on 4 vCPUs |
| 2,000,000 | 58.334 | 23.135 | **2.52x** | Parallel wins cleanly at large batch |

## Engineering Takeaway
Do **not** unconditionally parallelize small per-frame loops (`N <= 500k` simple arithmetic). Reserve `Parallel.For` (or Unity Jobs/Burst) for large batch workloads where compute dwarfs scheduling and cache-coherence overhead.

## Pending Measurements
- Unity Profiler CPU/GPU frame time, draw calls, and GC allocations in PlayMode require Unity `6000.3.10f1`.
