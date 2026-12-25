# NexusGame — System Design Diagram

```mermaid
flowchart TD
    subgraph Client["Unity 6000.3.10f1 Client"]
        A["Input (WASD / Space)"] --> B["ArenaController"]
        B --> C["EnemyPool (Reuse)"]
        B --> D["GameRules (Health, Inventory, Quest, Cooldown)"]
        E["EncounterConfig (ScriptableObject)"] --> B
        F["Editor Toolkit (Generate Arena, Validate, Benchmark)"] --> E
        G["LiveConfigClient (Disabled by Default)"] -->|"GET /api/config"| API
    end
    subgraph Server["Docker Compose Stack (127.0.0.1)"]
        API["NexusGame.Api (.NET 8)"]
        PG[("PostgreSQL 16 (player_save, telemetry)")]
        API -->|"Npgsql Parameterized SQL"| PG
    end
    CI["GitHub Actions"] -->|"dotnet run CoreChecks"| D
    CI -->|"docker compose + smoke_test.py"| API
```

## Optimistic Concurrency Save Sequence
```mermaid
sequenceDiagram
    participant C1 as Client 1
    participant C2 as Client 2
    participant API as NexusGame.Api
    participant DB as PostgreSQL 16
    C1->>API: PUT save (expectedRevision=0)
    API->>DB: INSERT revision=1
    DB-->>API: revision=1
    API-->>C1: 200 OK
    par Concurrent writes
        C1->>API: PUT save (expectedRevision=1)
        C2->>API: PUT save (expectedRevision=1)
    end
    API->>DB: UPDATE ... WHERE revision=1
    DB-->>API: C1=row(rev=2), C2=0 rows
    API-->>C1: 200 OK (revision=2)
    API-->>C2: 409 Conflict (stale_revision)
```
