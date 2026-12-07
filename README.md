# ELTH

Fantasy MMORPG. Design: `docs/ELTH_DESIGN.md` (English, used by coding agents) and `docs/ELTH_DESIGN.ar.md` (Arabic). Project rules: `CLAUDE.md`.

## First-time setup (Windows)

1. Open PowerShell in this folder and run: `powershell -ExecutionPolicy Bypass -File .\setup.ps1`
   It installs Git, the .NET 10 SDK, Godot 4 (.NET edition) and Docker Desktop.
2. Close and reopen PowerShell, then check the build:
   ```
   dotnet build
   dotnet test
   ```
   Both should succeed with 0 errors.

## Layout

| Folder | Contents |
|---|---|
| `shared/` | `Elth.Shared`: game rules and formulas, no engine code (net8.0 so the Godot client can use it) |
| `server/` | `Elth.Auth` (login), `Elth.Zone` (game server), `Elth.Persistence` (database) |
| `client/` | Godot project (created in backlog task 25) |
| `data/` | Game content definitions (races, classes, skills, companions, ...) |
| `tools/` | Data validator, balance audit, load-test bots |
| `infra/` | Docker Compose and database migrations |
| `docs/` | Design, debate, owner decisions |

Local database: `docker compose -f infra/docker-compose.yml up -d` (PostgreSQL + Valkey; migrations in `infra/migrations` run on first start; `down -v` resets).

Check content data: `dotnet run --project tools/Elth.DataValidator` (prints OK or every error).

Content schemas are the strict C# records in `shared/Elth.Shared/Definitions` (unknown or missing fields are rejected), instead of separate JSON Schema files: one source of truth for client, server and validator.

<<<<<<< HEAD
Done: tasks 1 to 16 (content definitions are strict C# records in `shared/Elth.Shared/Definitions/`, checked by `ContentRegistry`; example content is one fire dragon species and one volcanic zone). Companion, passive and taming rules live in `shared/Elth.Shared/Formulas/`. CI runs build, tests and the data validator on every push. Next: M1 (tasks 17 onward).
=======
Done: tasks 1 to 4, 7 to 17 (Race/Class/Skill definitions only; companion, item and zone definitions come with their tasks). Companion, passive and taming rules live in `shared/Elth.Shared/Formulas/`. CI runs build, tests and the data validator on every push. Next: tasks 5 and 6 (companion and item definitions), then M1.
>>>>>>> 10ecc34 (ELTH: local Docker stack and first migration (task 17))
