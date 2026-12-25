# Agent implementation rules
- Preserve upstream LICENSE/history and do not replace upstream assets or assemblies.
- Work only inside NexusGame extension folders, backend and explicitly named workflows until integration is reviewed.
- Prefer original content; no copyrighted game assets/music or copied proprietary UI.
- Never fabricate build, benchmark, tests or CV metrics. Record exact commands, commit and runtime.
- A passing static structure check does not mean compiled C# or playable game.
- Never commit production credentials; use local env/CI secrets.
- Stop on conflicts; inspect actual upstream Unity imports before extending AnyRPG internals.
- Next priority: generated scene test, Unity compile, tests, runtime profiling, actual package and license audit, GitHub PR.
