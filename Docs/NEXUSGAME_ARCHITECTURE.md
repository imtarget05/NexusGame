# NexusGame — Architecture

## Overview
NexusGame (**Sentinel Outpost**) is an original 3D arena RPG systems overlay and ASP.NET Core 8 live-services backend layered cleanly on top of the MIT-licensed [AnyRPG Core](https://github.com/AnyRPG/AnyRPGCore) repository (`6000.3.10f1`). Upstream runtime internals, `LICENSE`, and `README.md` are preserved untouched.

## Layer Responsibilities
| Layer | Path | Dependencies | Purpose |
|---|---|---|---|
| **Core** | `Assets/NexusGame/Core/` | Pure C# (.NET 8 compatible) | Deterministic `Inventory`, `Health`, `Quest`, `Cooldown`, and `ThreatMath` (serial & `Parallel.For`). |
| **Runtime** | `Assets/NexusGame/Runtime/` | `NexusGame.Core`, UnityEngine | `ArenaController`, `EnemyPool`, `EncounterConfig` (`ScriptableObject`), `KeyboardControls`, `LiveConfigClient`. |
| **Editor** | `Assets/NexusGame/Editor/` | `NexusGame.Runtime`, UnityEditor | Scene generator (`NexusGame > Generate Arena`), Encounter Editor, Asset Validator, benchmark & Linux build hooks. |
| **Tests** | `Assets/NexusGame/Tests/` | NUnit, Unity Test Framework | 11 authored Unity tests (EditMode + PlayMode). |
| **CoreChecks** | `Tools/CoreChecks/` | .NET 8 SDK (zero NuGet) | 9 license-free C# checks compiling `GameRules.cs` directly. |
| **Backend** | `Backend/` | ASP.NET Core 8, Npgsql, PostgreSQL 16 | Optimistic-concurrency player save (`revision` CAS), duplicate-safe telemetry (`ON CONFLICT DO NOTHING`), public config, rate limiting, `X-Nexus-Admin-Key` constant-time auth. |

## Security Boundaries
- The Unity client **never** embeds `NEXUS_ADMIN_KEY` or database credentials.
- `GET /api/config` and `GET /health` are public; player save and telemetry endpoints enforce constant-time SHA-256 comparison of `X-Nexus-Admin-Key`.
- Docker Compose binds the API port exclusively to `127.0.0.1:8080`.
- `Kestrel` enforces a 16 KB max request body size and a 60 req/min fixed-window rate limiter.

## System Design Diagram
```mermaid
flowchart LR
    subgraph Unity["Unity 6000.3.10f1 Client (Overlay)"]
        UI["KeyboardControls / HUD"]
        RT["ArenaController & EnemyPool"]
        SO["EncounterConfig (ScriptableObject)"]
        CORE["NexusGame.Core (Pure C#)"]
        CFG["LiveConfigClient (opt-in)"]
    end
    subgraph Backend["ASP.NET Core 8 Live Services (Docker)"]
        API["NexusGame.Api (RateLimit + Auth)"]
        DB[("PostgreSQL 16")]
    end
    UI --> RT
    SO --> RT
    RT --> CORE
    CFG -->|"GET /api/config (public)"| API
    API -->|"CAS Save / Idempotent Telemetry"| DB
```
