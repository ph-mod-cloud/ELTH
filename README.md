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

Done: tasks 1 to 26 (content definitions are strict C# records in `shared/Elth.Shared/Definitions/`, checked by `ContentRegistry`; example content is one fire dragon species and one volcanic zone). Companion, passive and taming rules live in `shared/Elth.Shared/Formulas/`. CI runs build, tests and the data validator on every push. Auth service: `dotnet run --project server/Elth.Auth` (POST /register, POST /login; accounts go to PostgreSQL when `ConnectionStrings:Elth` is set, in memory otherwise; DB tests skip when the local database is not running). Zone server: `dotnet run --project server/Elth.Zone` (UDP 7777, 20 Hz; set ELTH_SIGNING_KEY to the auth key outside development). Load test: run Elth.Auth with `--Auth:RateLimitPerMinute=1000`, then `dotnet run --project tools/Elth.LoadBot -- 20 10` (bots, minutes). Next: tasks 25 and 26 (Godot client).

## Play locally (client, tasks 25 and 26)

1. `dotnet run --project server/Elth.Auth --launch-profile http` (login service on http://localhost:5004)
2. `dotnet run --project server/Elth.Zone` (zone on UDP 7777; without `ELTH_DB` every account spawns at the origin)
3. Open `client/project.godot` in Godot 4.7 .NET and press Play (or build with `dotnet build client`). Register, log in, move with WASD.
   Start a second Godot instance to see two players. Movement and prediction come from `Elth.Shared/Net/Movement.cs`.

Dev test without a keyboard: run Godot with `--path client -- --email a@dev.test --password devpassword1 --register --autologin --bot`.
