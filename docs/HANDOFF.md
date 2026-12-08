# Azfel Awakening handoff: where the project stands (2026-12-09)

Read this first if you are a new person or a new Claude session joining the project.
Owner: Mod. Game title: **صحوة ازفيل (Azfel Awakening)**. Internal code name: **Azfel Awakening**.

## 1. What the game is

- Original fantasy MMORPG for Windows PC and handhelds, mouse and keyboard only (D17).
- Three equal peoples descended from ancient Azmar (D20): **Serafel** (`race_a`, light and civilization, white/gold/sky blue), **Eilthar** (`race_b`, nature and freedom, emerald/brown/gold), **Varkar** (`race_c`, endurance and shadows, black/crimson/purple). Lore sets story and look only; abilities come later; all peoples stay equal.
- Progression: Trainee, then at Level 10 + JP 10 one of 3 specializations, at Level 60 + JP 50 one of 2 sub-specializations, at Level 150 the Sovereign specialization. 2 Skill Points per level up to Level 60. Active + passive skills.
- Companions: mythical creatures, 6 rarity tiers T1 to T6, 22 in total (D23), 3 evolution stages (Stage 1 to Level 60, Stage 3 at Level 120). Taming = card + fight + chance (D12). Fusion = Companion Enhancement (D13). No flight ever; 2 or 3 winged companions hover low and can be ridden (D24).
- Server-authoritative: clients send intent only.
- Starting world (D25): neutral Azmar City at the center of a Y; three 600 m roads to small race squares (Eilthar north, Varkar southwest, Serafel southeast) with one quest NPC each.

## 2. Where everything is

| What | Where |
|---|---|
| Code (source of truth) | Private GitHub repo `ph-mod-cloud/ELTH`, branch `main`. Ask Mod to add you as a collaborator. |
| Rules for every session | `CLAUDE.md` (read it fully, it is strict) |
| Full design | `docs/ELTH_DESIGN.md` (Arabic: `docs/ELTH_DESIGN.ar.md`) |
| System adopted from the reference game | `docs/INSPIRATION_MAP.md` (approved, overrides older design text) |
| Owner decisions D9 to D25 | `docs/decisions/` (one file each) |
| Approved art reference sheets | `art/reference/` |
| Image prompts, concept art, Raiju sheets, world overview | Claude project files `elth/art/` (not all in the repo yet) |
| Owner's main PC | "ModA", repo at `C:\Users\AG\Desktop\my project`, has Docker PostgreSQL + Valkey, Godot 4.7.2 .NET. `play.bat` on the Desktop starts everything. |
| Owner's handheld | "mod", repo at `C:\MyProject`, no database. |

## 3. Owner rules (strict, never break)

1. **Change only what was asked.** Owner, verbatim: "عدل المطلوب منك فقط ولا تلمس اي كود ماله دخل نهائيا لا تعدل كود وتخرب غيره". No refactors, no cleanups, no renames outside the request. Run all tests and the data validator after every change.
2. **Think before coding, simplicity first, surgical changes, goal-driven** (see `CLAUDE.md`).
3. **Approved items are frozen.** Anything new is tagged `[PROPOSAL – needs owner approval]`. Never invent final names; use `PLACEHOLDER_` until Mod approves a name.
4. **3D models are exact copies of their reference sheets** (`art/reference/`). No additions, no "fixes". Glows and auras are Godot effects.
5. **Companions must look majestic**: thick rich fur, powerful builds, never thin or bare. No two companions share a body type. Mythical creatures from legends with resonant names.
6. Image prompts follow `elth/art/PROMPT_STYLE_GUIDE.md` (titled sections, meters, exact counts, color control, a "No" list, a closing identity line).
7. Talk to Mod in Arabic; files, code and identifiers in English.
8. Git: always `git pull --rebase` before pushing; one task per commit; record every new owner decision in `docs/decisions/` and its tag in the design.

## 4. What is done

**Code (all on `main`, CI green, about 86 tests):**
- M0 foundations: monorepo, CI, strict C# content records + `ContentRegistry`, `Elth.DataValidator`, formulas (XP, Skill Points, skill ranks, specialization gate, damage, companions, passives, taming, gear, monster ranks).
- M1 movement: `Elth.Auth` (register/login, JWT, PostgreSQL), `Elth.Zone` (20 Hz UDP, LiteNetLib, movement validation, interest grid), `Elth.LoadBot`, Godot client with login and prediction. 20 bots x 10 min clean.
- M2 combat (most of it): server skills, monster AI, XP/JP/level-up, Skill Point spending, combat UI (click target, double-click auto-attack, keys 1 to 3, Tab cycles targets), passive vs aggressive monsters, melee 3 m default.
- Content: 3 races, 42 classes, skills and passives for `race_a`, monster ranks.
- Vertical slice steps: step 1 death and respawn (D21), step 2a starting zone `zone_start_city` with Level 1 to 5 monsters.

**Art:**
- Serafel base body + first armor set sheets.
- T1 companions turtle, tiger, bear: concept + 3 Blender sheets each (in `art/reference/`).
- Raiju (T2): concepts + 3 approved Blender sheets (project files `elth/art/raiju_s1/s2/s3_sheet.jpg`, not yet in the repo).
- Starting world overview image + split prompts (`elth/art/prompts/START_WORLD_PROMPTS.md`).

## 5. What is left

**Waiting on Mod's answers:**
- T2 to T6 companion list (proposal: T2 Qilin, Kitsune, Basilisk, Shisa, Mushussu or White Elephant, Raiju, Yeti; T3 Bull of Heaven, Karkadann, Ammit; T4 Griffin, Golden Ram, Orion's Scorpion; T5 Dragon, Phoenix, Behemoth; T6 Fenrir, Sleipnir, Hydra).
- "Armor plates only on the turtle" rule; size rule; which gear style maps to which specialization (D22).
- Messenger (teleporter) timing: recommended to wait until a second city exists.

**Unfinished code tasks:**
- Task 30 `Elth.BalanceAudit`: written on the handheld (commit 4777b50) but never pushed; `main` still has a stub. Push it, then add a CI step in **report-only** mode (must not fail the build; Mod decided).
- Slice step 3 = backlog task 31: taming (turtle card, card vendor, 60 s fight, server roll, `taming_log`).
- Slice step 4: companion summon and fights (M3).
- Rebuild the starting zone to the D25 Y layout (needs a top-down map in meters first).
- Backlog 32 to 40 in `docs/INSPIRATION_MAP.md` section 6, then M4 to M6 in the design roadmap.

**Unfinished art tasks:**
- Model the approved sheets in Blender (on ModA), export glTF, import into Godot.
- Put the Raiju sheets into `art/reference/`.
- Starting world: concept images from the split prompts, then a top-down map, a grey-box in Godot, a modular kit in Blender, assembly in Godot.

## 6. First steps for a new helper

1. Get access to `ph-mod-cloud/ELTH` from Mod. Clone it.
2. Install with `setup.ps1` (Windows), then `dotnet build` and `dotnet test` (both must pass).
3. Open Claude Code in the repo folder. Its first message should be:
   > Read CLAUDE.md, docs/HANDOFF.md and docs/ELTH_DESIGN.md. Follow every rule in CLAUDE.md strictly. Do not change anything approved. Tell me in Arabic what you understood, then wait for my task.
4. Pick one task from section 5 that Mod assigns. One task, one commit, tests green, `git pull --rebase`, push.
5. Never take a decision for Mod. If something is not decided, write it as a proposal and ask Mod.
6. Coordinate with Mod so two people never work on the same task or file at the same time.
