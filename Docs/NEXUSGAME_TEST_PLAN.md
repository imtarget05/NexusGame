# NexusGame — Test Plan

| Suite | Environment | Cases | Status |
|---|---|---:|---|
| CoreChecks (Pure C#) | .NET 8 SDK (Linux) | 9 | Executed & Passed |
| Backend Integration | Docker Compose + PostgreSQL 16 + Python | 7 assertions | Executed & Passed |
| Unity EditMode | Unity `6000.3.10f1` Test Runner | Authored | Pending Unity License |
| Unity PlayMode | Unity `6000.3.10f1` Test Runner | Authored | Pending Unity License |
| Standalone Linux Build | Unity `6000.3.10f1` | 1 build | Pending Unity License |

## Verification Scope
- Inventory bounds, invalid ID rejection, exact removal.
- Health clamping and terminal death state.
- Quest saturation at goal.
- Cooldown validation (including `NaN`/`Infinity` overflow rejection).
- Serial vs parallel `ThreatMath.Score` exact parity.
- Backend health, public config, 401 unauthorized rejection, concurrent optimistic CAS (`[200, 409]`), and duplicate telemetry idempotency.
