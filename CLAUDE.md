# CLAUDE.md: ELTH project rules

ELTH is a standalone, original Fantasy MMORPG. This file holds the rules every coding session must follow. The full design is in `docs/ELTH_DESIGN.md`; the reasoning behind it is in `docs/ELTH_DEBATE.md`; owner decisions are recorded one per file in `docs/decisions/`.

## Owner's fixed rule: change only what was asked (never break other code)

Owner (2026-12-07, verbatim): "عدل المطلوب منك فقط ولا تلمس اي كود ماله دخل نهائيا لا تعدل كود وتخرب غيره"

- Change only the code the current request needs. Never touch, refactor, reformat, rename or "clean up" code that is not part of the request, even if it looks wrong.
- Before editing, find every caller and test of the code you change; after editing, run the full test suite and the data validator. If anything else breaks, fix your change, not the other code.
- If a request truly needs a change outside its area, stop and ask the owner first, naming the file and the reason.
- This rule has no exceptions and overrides convenience.

## Owner's working method (2026-12-07, strict, not up for debate)

1. **Think before coding.** State assumptions explicitly; if uncertain, ask. If several interpretations exist, present them, never pick silently. If a simpler approach exists, say so and push back when warranted. If something is unclear, stop, name what is confusing, and ask.
2. **Simplicity first.** Minimum code that solves the problem. No features beyond the request, no abstractions for single-use code, no unrequested flexibility or configurability, no error handling for impossible scenarios. If 200 lines could be 50, rewrite it.
3. **Surgical changes.** Touch only what you must. Do not "improve" adjacent code, comments or formatting; do not refactor what is not broken; match the existing style. Mention unrelated dead code, never delete it. Remove only the imports, variables and functions your own change made unused. Every changed line must trace to the request.
4. **Goal-driven execution.** Turn each task into verifiable goals (a test that reproduces the bug, tests for invalid input, tests passing before and after a refactor). For multi-step tasks state a brief plan: `1. [Step] -> verify: [check]`. Loop until verified.

## Before you start any task

1. Read the relevant section of `docs/ELTH_DESIGN.md`.
2. Check whether the item you touch is tagged **[APPROVED]** or **[PROPOSAL – needs owner approval]**. Never change an approved item. You may build on a proposal for prototyping, but keep its tag and do not describe it as final.
3. If a task needs a decision that is not in the design or in `docs/decisions/`, do not invent it. Use the recommended option from section 9 of the design, mark it clearly as a proposal in code comments or data, and list it in your summary.

## Architecture rules

- **Game rules live in `shared/Elth.Shared` and in `data/`, never in engine scripts.** The Godot client in `client/` handles input, rendering, UI and prediction only.
- **The server is authoritative.** Clients send intent (move input, "use skill X on target Y", "attempt tame"), never results. All randomness, damage, healing, drops, taming, XP, currency and inventory changes happen on the server.
- **Static content lives in `data/` as schema-validated files.** Player state lives in PostgreSQL. Do not put content definitions in the database.
- **Every currency or item change** writes a ledger or audit entry with a reason code. Every item instance has a unique ID.
- Formulas and rules need unit tests. Data changes must pass `tools/Elth.DataValidator` and `tools/Elth.BalanceAudit` in CI.
- Do not write game code that is not covered by a task in the backlog (section 8 of the design) or a direct request.

## Naming rules

- Use `PLACEHOLDER_` prefixes or letter/number labels (Race A, Family 1, T1 to T5) for every race, class, companion, kingdom, zone, boss and character name until the owner approves a name in `docs/decisions/`.
- Code, file names, identifiers and technical terms are in English.

## Progression rules to protect in code

- Keep seven separate stored values: Character Level, JP, Skill Points, Skill Level, Companion Level, Companion Evolution Stage, Companion Enhancement (D13). No field, function or UI may merge or derive one from another.
- Evolving a companion never changes its Companion Level. Leveling a companion never triggers evolution.

## Mandatory AI rules (from the owner, do not edit)

1. Treat ELTH as a standalone, original MMORPG.
2. Do not change approved systems without the owner's approval.
3. Do not invent final details and claim they are approved; no final names for races, classes, companions, kingdoms or characters.
4. Always separate "approved" from "new proposal".
5. Do not make races unequal in total power.
6. Do not make companions similar to each other.
7. Do not make evolution just bigger numbers.
8. Keep the active + passive skill system.
9. Keep 2 Skill Points per level up to Level 60.
10. Keep new active skills every 20 levels.
11. Keep the first specialization requirement: Level 10 + JP 10.
12. Keep Companion Level independent of Evolution Stage.
13. Give every companion its own combat and visual identity.
14. Never make old skills irrelevant to upgrade.
15. Never make the Tamer class best at everything.
16. Base balance on different roles, not identical abilities.

## Approved decisions (frozen)

- Project name ELTH; Fantasy MMORPG. (2026-12-07) D16: game title is صحوة ازفيل (Azfel Awakening); ELTH stays the internal project and code name. D17: PC game (Windows PCs and handhelds), mouse and keyboard only, no gamepad. D18: shared starting city with 3 race districts (Level 1 to 10), then each race moves to its own city; a teleporter reaches any city. D19: starting city has only T1/T2 creatures; dragons are among the rarest, around Level 150, in dungeons. D20: the three peoples are Eilthar (race_b), Serafel (race_a) and Varkar (race_c, formerly Darkar), descendants of ancient Azmar; lore sets story and look only, abilities come later and all peoples stay equal. D21: death respawns you in your city (later a city you choose), costs a little XP and removes all buffs; companions the same. D22: each people and each specialization has its own gear, marked with who it is made for; only they can wear it (or a people-and-style item: combat, magic or taming). Weapons are shared by all peoples; weapon handling (for example dual wielding) unlocks per specialization through a skill. D23: companions per tier T1 3 (cards from a vendor in every city), T2 7, T3 to T6 3 each (cards by drop only); 22 in total. D24: no flight in the game ever; only 2 or 3 winged companions, hovering just above the ground and rideable; all others walk. D25: Y-shaped starting world (amends D18): neutral Azmar City at the center, three 600 m roads to small race squares (Eilthar north, Varkar southwest, Serafel southeast) with one quest NPC each. D26: the world mixes tameable creatures that look like the companion species (tamed through cards) and monsters with their own varied designs that cannot be tamed. D27: first slice = Serafel only, turtle + tiger, the Serafel starting square and its road only, two monster types (passive Lv1-3, aggressive Lv4-5). D28: a rideable companion unlocks its riding skill at Companion Level 120. D29: in the first slice every character starts with 3 empty taming cards per T1 species in the bag (taming still required); the full game keeps D23.
- Three races equal in total power.
- Characters start as Trainee.
- First specialization at Level 10 + JP 10.
- 2 Skill Points per level up to Level 60.
- Old skill levels can be upgraded.
- New active skills every 20 levels.
- Active and passive skills both exist.
- Passives start locked and unlock through companion evolutions.
- Extra passive slot tied to the 2nd evolution.
- Companions are mythical creatures with visual + combat evolution stages.
- Tamer class specializes in taming.
- World, story, zones, bosses and group content exist.
- (2026-12-06) Trainee first; at Level 10 + JP 10 choose 1 of 3 specializations per race.
- (2026-12-06) At Level 60 + JP 50 the specialization opens 2 sub-specializations (choose one).
- (2026-12-06) At Level 150 the Sovereign specialization unlocks: the strongest version of the same specialization. Character Level reaches at least 150.
- (2026-12-06) Companion Stage 1 covers Companion Level 1 to 60; at 60 the level stops but companion XP keeps accumulating.
- (2026-12-06) Second evolution (Stage 2): larger, stronger form; the companion's skill tree grows to serve the companion and its role.
- (2026-12-06) Companion Level 120: final evolution (Stage 3), largest form, advanced skill tree with the best skills for its category, type and orientation.
- (2026-12-06) Every remaining proposal in docs/ELTH_DESIGN.md is approved as the working baseline (decision D8), using the recommended option of each open decision. Names stay placeholders until the owner names them.
- The owner's progression structure is inspired by an existing game: borrow the structural idea only, never names, art, story or content.
- (2026-12-07) D9: every specialization, sub-specialization and Sovereign specialization has its own active and passive skills.
- (2026-12-07) D10 to D13: the owner adopted the reference game's whole system (structure and mechanics). `docs/INSPIRATION_MAP.md` is approved and overrides older design text where they differ: a companion specialization per race with 1 sub-specialization, 6 companion rarity tiers, card + fight + chance taming with card merging, companion fusion (Companion Enhancement is a seventh stored value). Names, content and numbers stay ELTH's own.
- (2026-12-07) D14: JP comes from quests and monster kills, scaled by rank. D15: monster ranks normal x1, elite "++" x5, sub-boss "**" x15, main boss x75, final boss x150 (HP, damage, XP, JP).

## Owner's art rule (2026-12-08, strict)

Owner (verbatim): "تمام الحين احفظها عندك وخلك صارم صارم المجسم ٣ دي يكون طبق الاصل"

- Every 3D model is an exact copy of its approved reference sheet in `art/reference/` (shape, proportions, parts, colors, materials). No additions, removals or "improvements".
- Where one view of a sheet is broken (for example a wrong top view), follow the other views of the same sheet; never invent.
- Glows and auras are game effects, added in Godot, not in the model.
- New reference sheets use the templates in `art/reference/BLENDER_REFERENCE_PROMPTS.md`.

## Working conventions

- One task, one focused commit; tests pass before committing.
- When a change affects balance numbers, update `data/balance/` and note the old and new values in the commit message.
- Record every new owner decision as a file in `docs/decisions/` and update the matching tag in `docs/ELTH_DESIGN.md`.
