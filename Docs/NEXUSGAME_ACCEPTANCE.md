# Acceptance and evidence matrix
| ID | Requirement | Source delivered | Acceptance / remaining evidence |
|---|---|---|---|
| P0-01 | Core systems | GameRules, ArenaController | Generate scene; complete quest; inventory and cooldown tests pass |
| P0-02 | AI | simple direct pursuit and distance logic | verify movement and mission failure; add navmesh avoidance later |
| P0-03 | UI | runtime HUD | verify labels at target resolutions; polished menu and accessibility pending |
| P0-04 | Editor tooling | Encounter Editor and arena generator | designer adjusts fields, generates scene, persists config |
| P0-05 | Validation | configs and prefab missing scripts | inject invalid config; validator blocks build |
| P0-06 | Pooling | bounded pool, release/reuse | Unity PlayMode test passes; compare Profiler GC and frame time under fixed load |
| P0-07 | Testing | 10 EditMode + 1 PlayMode test cases | execute on Unity, archive XML; count passing tests from actual result |
| P0-08 | CI and build | manual Unity workflow | valid activation, CI logs, build artifact launches |
| P1-01 | Multithreading | explicit serial/Parallel.For comparison | verify equivalent output; record repeated measurements; Unity Job System still pending |
| P1-02 | Backend | ASP.NET Core/PostgreSQL API and smoke test | build and run using Docker; verify competing updates and duplicate event |
| P1-03 | Live services | read-only config client | validate success/fallback in play mode; per-player login, telemetry client pending |
| P1-04 | Production readiness | docs, guarded local API | threat model, HTTPS/auth, schema migrations, scale, monitoring and deploy pending |
| P2 | Full RPG content | two original prototype assets generated as primitives | actual levels, item/quest editor extensions, animation and additional content pending |
Status: all entries are proposed acceptance targets until runtime evidence exists. No test, performance, or build results are invented.
