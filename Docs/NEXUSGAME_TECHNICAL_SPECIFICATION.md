# NexusGame — Technical Specification

## Functional Specifications
1. **Inventory (`NexusGame.Core.Inventory`)**: Capacity-bounded string-keyed item store. Rejects null/whitespace IDs, non-positive quantities, and additions exceeding `Capacity - Count`. Deletes key when quantity reaches zero.
2. **Health (`NexusGame.Core.Health`)**: Clamps damage to `[0, Maximum]`. Blocks healing when `!Alive` (terminal state). Guards integer overflow via `long` widening.
3. **Quest (`NexusGame.Core.Quest`)**: Monotonic counter saturating at `Goal` (`Complete => Progress >= Goal`).
4. **Cooldown (`NexusGame.Core.Cooldown`)**: Rejects `NaN`, `Infinity`, negative time/duration, active cooldowns (`now < next`), and overflowed `now + duration`.
5. **ThreatMath (`NexusGame.Core.ThreatMath`)**: Pure numeric batch scorer supporting serial loop and `Parallel.For` execution with bit-exact parity.
6. **Backend API (`Backend/NexusGame.Api/Program.cs`)**:
   - `GET /health` → `200 OK` (`SELECT 1` probe) or `503`.
   - `GET /api/config` → public JSON `{ version, telemetryEnabled }`.
   - `GET /api/players/{id}/save` → admin-key protected, returns `{ revision, payload }` or `404`.
   - `PUT /api/players/{id}/save` → admin-key protected, optimistic CAS (`expectedRevision == 0` inserts rev 1; else updates `WHERE revision = $3`), returns `409 stale_revision` on conflict.
   - `POST /api/telemetry` → admin-key protected, allow-listed `event_type`, idempotent `ON CONFLICT(id) DO NOTHING`.

## Non-Functional Requirements
- License-free core verification under .NET 8 SDK.
- Zero external NuGet packages in `CoreChecks`.
- Constant-time API key comparison (`CryptographicOperations.FixedTimeEquals` over SHA-256 hashes).
- Upstream AnyRPG Core MIT license and git history preserved.
