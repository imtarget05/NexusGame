# NexusGame — Requirements Traceability Matrix

| ID | Requirement | Implementation | Verification | Status |
|---|---|---|---|---|
| NG-01 | Fork AnyRPGCore preserving history & MIT license | `imtarget05/NexusGame` (`feature/nexusgame-toolkit`) | `gh api` fork check | Verified |
| NG-02 | Pure C# Inventory, Health, Quest, Cooldown | `Assets/NexusGame/Core/GameRules.cs` | `CoreChecks` (9/9) | Verified |
| NG-03 | Serial/parallel threat benchmark with parity | `ThreatMath.Score` | `CoreChecks` + .NET 8 bench (2.52x @ 2M) | Verified |
| NG-04 | ASP.NET Core 8 + PostgreSQL 16 backend | `Backend/NexusGame.Api/Program.cs` | Docker Compose + `smoke_test.py` | Verified |
| NG-05 | Optimistic CAS save & duplicate-safe telemetry | `player_save` / `telemetry` tables | Concurrent `[200, 409]` smoke test | Verified |
| NG-06 | No admin secrets in Unity client | `LiveConfigClient.cs` (public config only) | Static code review | Verified |
| NG-07 | Unity EditMode / PlayMode & Linux build | `Assets/NexusGame/Tests/**`, `ArenaTools.cs` | Requires Unity `6000.3.10f1` license | Pending |
