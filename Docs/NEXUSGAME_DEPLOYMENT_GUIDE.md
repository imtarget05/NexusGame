# NexusGame — Deployment Guide

## Backend Local Deployment (Docker Compose)
1. Generate strong ephemeral secrets (never commit `.env`):
   ```bash
   export POSTGRES_PASSWORD="$(openssl rand -hex 24)"
   export NEXUS_ADMIN_KEY="$(openssl rand -hex 32)"
   ```
2. Build and start:
   ```bash
   docker compose -f Backend/compose.yaml up -d --build
   ```
3. Verify health and smoke test:
   ```bash
   curl -fsS http://127.0.0.1:8080/health
   python3 Backend/smoke_test.py
   ```
4. Tear down cleanly:
   ```bash
   docker compose -f Backend/compose.yaml down -v
   ```

## Security Notice
This backend is a **local/demo reference service** using a shared `X-Nexus-Admin-Key`. Do **not** expose it directly to the public internet without adding TLS termination, per-player authentication (e.g., JWT/OIDC), RBAC, secrets management, and observability.

## Unity CI/CD
- `nexus-core-checks.yml` runs on GitHub Actions with **zero Unity license required**.
- `nexusgame-backend.yml` runs Docker Compose + PostgreSQL 16 + `smoke_test.py` on GitHub Actions.
- `nexusgame-unity.yml` uses `workflow_dispatch` and requires valid GameCI Unity activation secrets configured by the repository owner.
