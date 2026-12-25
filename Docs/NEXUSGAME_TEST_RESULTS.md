# NexusGame — Verified Test Results

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux, 4 vCPUs, .NET 8.0.34 (SDK 10.0.115 / 8.0.134), Docker 29.10.0, PostgreSQL 16.

## 1. .NET 8 CoreChecks (9/9 PASSED)
Command: `dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`
```text
PASS: inventory bounds
PASS: invalid id
PASS: inventory removal
PASS: health clamps
PASS: health terminal
PASS: quest saturates
PASS: cooldown
PASS: invalid cooldown
PASS: parallel equivalence
All core checks passed.
```

## 2. ASP.NET Core 8 + PostgreSQL 16 Integration Smoke Test (PASSED)
Command: `docker compose -f Backend/compose.yaml up -d --build && python3 Backend/smoke_test.py`
```text
API healthy after 2s
PASS: health, public config, authorization, concurrent revision, telemetry idempotency
```
Verified behaviors:
- `GET /health` → `200 OK`
- `GET /api/config` (unauthenticated) → `200 OK`
- `GET /api/players/{id}/save` (unauthenticated) → `401 Unauthorized`
- `PUT /api/players/{id}/save` (`expectedRevision: 0`) → `200 OK` (rev 1)
- Concurrent `PUT` with `expectedRevision: 1` (2 workers) → sorted status `[200, 409]`
- Final `GET /api/players/{id}/save` → `revision == 2`
- `POST /api/telemetry` duplicate submission → first `duplicate: false`, second `duplicate: true`

## 3. Not Yet Executed (Blocker: Unity Editor / License)
- Unity EditMode & PlayMode tests (11 authored test cases total) and Standalone Linux build require a locally installed Unity `6000.3.10f1` Editor with an activated license. These are **not** claimed as passed.
