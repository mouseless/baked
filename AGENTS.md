# AGENTS.md

This file stays identical across every .NET repo using this convention — it
only ever points elsewhere, the same way a build file refers out to other files
instead of holding everything itself. Read, in order:

1. [.agents/generic.md](.agents/generic.md) — working habits, docs and
   tracking. Reusable as-is across any repo.
2. [.agents/dotnet.md](.agents/dotnet.md) — C# code style and gotchas.
   Reusable as-is across any .NET repo.
3. [.agents/vue.md](.agents/vue.md) — Vue/Nuxt code style. Reusable as-is
   across any Vue repo.
4. [.agents/specific.md](.agents/specific.md) — this project's own conventions,
   structure, and status pointers.
5. `.tmp/PLAN.md` — the local copy of the current branch's pull request
   description: what's left and where to pick it up; see
   [.agents/generic.md](.agents/generic.md).

All above are read on every cold start, the same as this file itself.
