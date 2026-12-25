# NexusGame — Game Systems & LiveOps Toolkit (Fork of AnyRPG Core)

> **Recruiter Quick View:** This repository forks [AnyRPG/AnyRPGCore](https://github.com/AnyRPG/AnyRPGCore) (MIT License, copyright © 2019 Michael Day). All upstream runtime internals, `LICENSE`, and Git history are preserved untouched. **Everything authored by Mai Nguyen Binh Tan lives cleanly in the overlay directories listed below.**

## NexusGame Overlay — Personal Contributions (Mai Nguyen Binh Tan)

| Area | Path | What I Built |
|---|---|---|
| **Pure C# Core** | `Assets/NexusGame/Core/` | Deterministic `Inventory`, `Health`, `Quest`, `Cooldown` (overflow/NaN-safe), and `ThreatMath` (serial + `Parallel.For`) |
| **Unity Runtime** | `Assets/NexusGame/Runtime/` | `ArenaController`, `EnemyPool`, `EncounterConfig` (`ScriptableObject`), `KeyboardControls`, opt-in `LiveConfigClient` (public config only; no embedded admin secrets) |
| **Unity Editor Tools** | `Assets/NexusGame/Editor/` | Arena scene generator, Encounter Editor, Asset Validator, benchmark & Linux build hooks |
| **Live-Services Backend** | `Backend/` | ASP.NET Core 8 + PostgreSQL 16 API: optimistic-concurrency saves (`revision` CAS), idempotent telemetry (`ON CONFLICT DO NOTHING`), 60 req/min rate limiting, 16 KB body limit, constant-time `X-Nexus-Admin-Key` auth |
| **Automated Tests & CI** | `Tools/CoreChecks/`, `Assets/NexusGame/Tests/`, `.github/workflows/` | 9 license-free `.NET 8` checks, Docker Compose smoke test, 11 authored Unity tests (EditMode + PlayMode) |
| **Documentation** | `Docs/NEXUSGAME_*.md` | Architecture, Tech Spec, Mermaid diagrams, Setup, Test Plan/Results, Performance Report, Deployment Guide, RTM, Attribution |

### Verification Status (2026-12-25)
| Check | Status | Evidence |
|---|---|---|
| `.NET 8 CoreChecks` (9 checks) | **PASS (9/9)** | [GitHub Actions](https://github.com/imtarget05/NexusGame/actions/runs/51786749659) |
| `ASP.NET Core 8 + PostgreSQL 16` Smoke Test | **PASS** | [GitHub Actions](https://github.com/imtarget05/NexusGame/actions/runs/51786749624) (healthy in 2s; `[200, 409]` CAS; `401` auth; telemetry deduplication) |
| `.NET 8` Benchmark (`ThreatMath.Score`, 4 vCPUs) | **2.52x @ 2M** | `N=50k`: 0.75x (0.688ms vs 0.918ms), `N=500k`: 0.54x (4.009ms vs 7.434ms), `N=2M`: **2.52x** (58.334ms vs 23.135ms) — *.NET 8 benchmark, not Unity Profiler* |
| Unity EditMode/PlayMode (11 tests), Profiler, Build | **PENDING** | Requires local Unity `6000.3.10f1` Editor + valid license |

- **Full NexusGame Docs:** [Docs/NEXUSGAME_README.md](Docs/NEXUSGAME_README.md) · [Architecture](Docs/NEXUSGAME_ARCHITECTURE.md) · [Test Results](Docs/NEXUSGAME_TEST_RESULTS.md) · [Performance Report](Docs/NEXUSGAME_PERFORMANCE_REPORT.md) · [RTM](Docs/NEXUSGAME_RTM.md)

---

<!-- UPSTREAM ANYRPG CORE README BELOW (UNMODIFIED) -->

# AnyRPG

## Introduction

This project contains the code for the AnyRPG Engine.

AnyRPG is a Role Playing Game engine written in C# for Unity.

It is a 100% free and open source project with the goal of enabling content creators to rapidly create unique and engaging short stories, scenarios, adventures, and even full games.

It accomplishes this by providing a platform with the most common Role Playing Game functionality out of the box so that content creators only need to provide visual assets and story content.

## Links

### Web Site

http://www.anyrpg.org/

### Documentation

Documentation hosting is provided by Gitbook at https://docs.anyrpg.org/

### Patreon

https://www.patreon.com/anyrpg

### Download Unity Packages and Example Games

http://www.anyrpg.org/downloads/

### YouTube Channel

https://www.youtube.com/channel/UC-SiqAyRXR6eijPggFhFG2g

### Discord Server

https://discord.gg/huSAuqk

### Trello

https://trello.com/w/anyrpg/

### X.com

https://x.com/AnyRPGEngine

## Setup

There are 2 ways to install AnyRPG, depending on your preference.  They are listed below.

### Github Installation
A video tutorial for installing AnyRPG Core version 1.0 (and higher) from github can be watched here: https://youtu.be/o_3pCpv4RHw

1. Install the correct Unity version to open this project.  The current project Unity version is 6000.3.10f1
2. Clone this repository into a directory on your computer
3. Open the Unity Hub and add the project.

### Unity Asset Store Package Installation
AnyRPG Core is available on the Unity Asset Store at https://assetstore.unity.com/packages/slug/234361

A video tutorial for installing AnyRPG Core version 1.0 (and higher) from the Unity Asset Store can be watched here: https://youtu.be/hAPFGAX2o-g

## Getting Started

Open the Tools menu in Unity and choose 'AnyRPG' > 'Welcome Window'

Click the 'Import TMP Essential Resources' button

From the welcome window you can easily
* Find and open the included sample games
* Launch the New Game Wizard to setup your own game
* Find and open online support resources to get in depth help and information about using AnyRPG
