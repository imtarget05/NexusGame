# NexusGame — Sentinel Outpost

**Status: Core rules (9/9 .NET 8 checks) and ASP.NET Core 8 + PostgreSQL 16 backend (Docker Compose smoke test) VERIFIED. Unity Editor tests (11 authored) and standalone build pending Unity `6000.3.10f1` license.**

Original 3D arena prototype and production toolkit layered as a clean, non-destructive extension over the MIT-licensed [AnyRPG Core](https://github.com/AnyRPG/AnyRPGCore) repository (`6000.3.10f1`). Upstream runtime internals, `LICENSE`, `README.md`, and git history are preserved intact.

## Architecture
- **Core (`Assets/NexusGame/Core/`)**: Deterministic pure C# `Inventory`, `Health`, `Quest`, `Cooldown`, and `ThreatMath` (serial & `Parallel.For`).
- **Runtime (`Assets/NexusGame/Runtime/`)**: `ArenaController`, `KeyboardControls`, `EnemyPool`, `EncounterConfig` (`ScriptableObject`), and opt-in `LiveConfigClient`.
- **Editor (`Assets/NexusGame/Editor/`)**: Encounter Editor, original scene generator (`NexusGame > Generate Arena`), Asset Validator, benchmark, and Linux build method.
- **Backend (`Backend/`)**: ASP.NET Core 8, PostgreSQL 16, optimistic-concurrency player save (`revision` CAS), duplicate-safe telemetry (`ON CONFLICT DO NOTHING`), rate limiting (60 req/min), 16 KB body limit, and constant-time `X-Nexus-Admin-Key` auth.
- **QA (`Assets/NexusGame/Tests/`, `Tools/CoreChecks/`)**: 11 authored Unity tests (EditMode + PlayMode), 9 license-free `.NET 8` core checks, and HTTP concurrency smoke test.

## Verified Results (2026-12-25)
| Check | Result | Details |
|---|---|---|
| `.NET 8 CoreChecks` | **PASS (9/9)** | Inventory bounds/invalid ID/removal, health clamp/terminal, quest saturation, cooldown/overflow rejection, parallel parity |
| Backend + PostgreSQL 16 | **PASS** | Docker Compose healthy in 2s; `/health`, public `/api/config`, 401 unauthorized check, concurrent CAS `[200, 409]`, telemetry deduplication |
| `ThreatMath` Benchmark | **2.52x @ 2M** | 4 vCPUs, .NET 8.0.34: `N=50k` 0.75x (0.688ms vs 0.918ms), `N=500k` 0.54x (4.009ms vs 7.434ms), `N=2M` **2.52x** (58.334ms vs 23.135ms) |
| Unity EditMode / PlayMode | **PENDING** | 11 authored tests require Unity `6000.3.10f1` Editor + valid license |

## Documentation
- [Architecture](NEXUSGAME_ARCHITECTURE.md)
- [Technical Specification](NEXUSGAME_TECHNICAL_SPECIFICATION.md)
- [System Design Diagram](NEXUSGAME_SYSTEM_DESIGN_DIAGRAM.md)
- [Setup Guide](NEXUSGAME_SETUP_GUIDE.md)
- [Test Plan](NEXUSGAME_TEST_PLAN.md)
- [Test Results](NEXUSGAME_TEST_RESULTS.md)
- [Performance Report](NEXUSGAME_PERFORMANCE_REPORT.md)
- [Deployment Guide](NEXUSGAME_DEPLOYMENT_GUIDE.md)
- [Requirements Traceability Matrix](NEXUSGAME_RTM.md)
- [Acceptance Criteria](NEXUSGAME_ACCEPTANCE.md)
- [AGENTS.md](NEXUSGAME_AGENTS.md)
- [Attribution & Notice](NEXUSGAME_NOTICE.md)

## Quick Verification
```bash
# License-free .NET 8 core checks
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release

# Local live-service stack (ephemeral secrets only — never commit credentials)
cd Backend
export POSTGRES_PASSWORD="$(openssl rand -hex 24)"
export NEXUS_ADMIN_KEY="$(openssl rand -hex 32)"
docker compose -f compose.yaml up -d --build
python3 smoke_test.py
docker compose -f compose.yaml down -v
```

## Security Notice
The Unity client **never** embeds `NEXUS_ADMIN_KEY` or database credentials. Only `GET /health` and `GET /api/config` are public; player save and telemetry endpoints require `X-Nexus-Admin-Key`. Docker Compose binds exclusively to `127.0.0.1:8080`. Do not expose this demo API publicly without TLS and per-player auth/RBAC.
