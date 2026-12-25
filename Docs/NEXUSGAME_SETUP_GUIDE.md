# NexusGame — Setup Guide

## Prerequisites
- **Git** & **GitHub CLI (`gh`)**
- **.NET 8 SDK** (for license-free `CoreChecks`)
- **Docker** with Docker Compose plugin (for backend integration)
- **Unity Hub** + **Unity `6000.3.10f1`** (for Editor compilation, Unity Test Runner, and builds)

## 1. Run License-Free .NET Core Checks
```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```

## 2. Run Backend & PostgreSQL Integration Tests
```bash
cd Backend
export POSTGRES_PASSWORD="$(openssl rand -hex 24)"
export NEXUS_ADMIN_KEY="$(openssl rand -hex 32)"
docker compose -f compose.yaml up -d --build
python3 smoke_test.py
docker compose -f compose.yaml down -v
```

## 3. Open in Unity 6000.3.10f1
1. Open the repository root in Unity Hub (`6000.3.10f1`).
2. Allow package import and resolve any upstream dependencies.
3. Run `NexusGame > Generate Arena`, then press **Play** (WASD move, Space pulse).
4. Open `Window > General > Test Runner` and execute EditMode & PlayMode suites.
