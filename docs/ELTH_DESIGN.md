# ELTH: Design and Build Plan (Maestro's Final Answer)

> **Status of this document.** This is the implementation-ready design and build plan for ELTH, produced from the operations-room debate recorded in `docs/ELTH_DEBATE.md`. It covers sections 1 to 9 of the Maestro's final answer. Section 10 (the project rules file) is saved as `CLAUDE.md` in the repository root.
>
> **How to read the tags.**
> - **[APPROVED]** means the item is one of the owner's approved decisions (ELTH design document, section 14) and must not be changed without the owner's approval.
> - **[PROPOSAL – needs owner approval]** means the item is a recommendation. It may be used for prototyping, but it is not final.
> - Every number in this document is a **starter value for balancing**, not a final value, even where the system around it is approved.
> - Every name for a race, class, companion, kingdom, zone or character is a **placeholder** and is written as `PLACEHOLDER_...` or in the form `Race A`, `Family 1`, and so on. None of them is approved.

---

## 0. Owner decisions log

### 2026-12-06: progression clarifications (all [APPROVED])

The owner approved the plan's direction and clarified the progression structure below. These items are **[APPROVED]** and override any earlier proposal in this document that conflicts with them. The owner said this progression structure is inspired by an existing game; ELTH borrows only the structural idea (tiered specializations and level-banded companion forms), never names, art, story or content (AI rule 1).

| # | Decision | Tag |
|---|---|---|
| D1 | Each race starts as a Trainee with its own Trainee skills. | [APPROVED] |
| D2 | At **Level 10 + JP 10** the player chooses **one of 3 specializations** (per race). | [APPROVED] |
| D3 | At **Level 60 + JP 50** the chosen specialization opens **2 sub-specializations**; the player chooses one. | [APPROVED] |
| D4 | At **Level 150** the player unlocks the **Sovereign specialization**: the strongest version of the same specialization (same class identity, not a new class). Character Level therefore reaches at least 150. | [APPROVED] |
| D5 | A companion keeps its **first form from Companion Level 1 to 60**. At 60 its level stops, but **companion XP keeps accumulating**. | [APPROVED] |
| D6 | When the companion's **second evolution** is unlocked, its form changes to a larger, stronger one, and its **skill tree grows** with skills that serve the companion and its role. | [APPROVED] |
| D7 | At **Companion Level 120**
| D8 | **All remaining proposals in this document are approved as the working baseline**, with the recommended option of every open decision in section 9. Names of races, classes, companions, kingdoms, zones and characters stay placeholders until the owner names them (AI rule 3). Decisions with no recommendation (monetization model beyond its hard rule, which race the vertical slice uses, team and budget) still need the owner. All numbers stay starter values for balancing. | [APPROVED] | the companion reaches its **final evolution**: largest form, the **advanced skill tree** opens, with the best skills for its category, type and orientation. | [APPROVED] |
| D9 | (2026-12-07) **Every specialization, sub-specialization and Sovereign specialization has its own active and passive skills that fit it.** Kits are in section 2.4.1. How specialization passives unlock is still waiting for the owner; section 2.4.1 uses the recommended option (one passive each at Level 10, 60 and 150). | [APPROVED] (the unlock rule is pending) |
| D10 | (2026-12-07) **Class structure follows the reference game**: one companion specialization per race (1 sub-specialization), combat specializations keep 2, roles spread across races. Details: `docs/INSPIRATION_MAP.md`, which overrides older text here. | [APPROVED] |
| D11 | (2026-12-07) **Six companion rarity tiers** (T1 to T6). | [APPROVED] |
| D12 | (2026-12-07) **Taming with species cards, a fight and a success chance**, with card merging; replaces progress-based taming. | [APPROVED] |
| D13 | (2026-12-07) **Companion fusion**: enhancement +1, Companion Level resets to 1, Evolution Stage unchanged; Companion Enhancement is a seventh stored value. | [APPROVED] |
| D14 | (2026-12-07) **JP comes from quests and monster kills**, scaled by monster rank; replaces "never generic kills". | [APPROVED] |
| D15 | (2026-12-07) **Monster ranks:** normal x1, dungeon elite "++" x5, sub-boss "**" x15, main boss x75, final boss x150, applied to HP, damage, XP and JP. | [APPROVED] |
| D16 | (2026-12-07) **Game title: صحوة ازفيل (Azfel Awakening).** ELTH stays the internal project/code name. | [APPROVED] |
| D17 | (2026-12-07) **PC game, mouse and keyboard only.** Runs on Windows PCs and handhelds; no gamepad support. | [APPROVED] |
| D18 | (2026-12-07) **Shared starting city with 3 race districts** (Level 1 to 10: training, kills, quests); at Level 10 the character moves to its race's city; a teleporter takes anyone to any city. Layout amended by D25. | [APPROVED] |
| D19 | (2026-12-08) **Rarity follows progression:** the starting city has only T1/T2 creatures; dragons are among the rarest, around Level 150, in dungeons. | [APPROVED] |
| D20 | (2026-12-08) **The three peoples: Eilthar (nature, freedom), Serafel (civilization, light), Varkar (endurance, shadows; formerly Darkar)**, descendants of the ancient Azmar; equal in power, none purely good or evil. Details in docs/decisions/D20. | [APPROVED] |
| D21 | (2026-12-08) **Death:** respawn in your city (later in a city you choose), small XP loss, all buffs removed; companions the same. | [APPROVED] |
| D22 | (2026-12-08) **Gear per people and specialization:** each people and each specialization has its own gear, marked with the people and specialization it is made for; only they can wear it. Clothing is per people and specialization, or per people and style (combat, magic, taming); anyone else is refused. Weapons are shared by all peoples; how a weapon is held (for example two swords) is unlocked per specialization by a skill. Scope details in docs/decisions/D22 are a proposal. | [APPROVED] |
| D23 | (2026-12-08) **Companions per tier:** T1 3 (cards sold by a vendor in every city), T2 7, T3 3, T4 3, T5 3, T6 3 (cards by drop only); 22 in total. The creature list is a proposal. | [APPROVED] |
| D24 | (2026-12-08) **No flight:** nothing flies in the game. Only 2 or 3 winged companions; they hover just above the ground and can be ridden. All other companions walk. | [APPROVED] |
| D25 | (2026-12-08) **Y-shaped starting world** (amends D18): neutral Azmar City at the center; three 600 m roads lead to small race squares (Eilthar north, Varkar southwest, Serafel southeast), each with one quest NPC. Roads Lv1-3 passive, Lv4-5 aggressive; outskirts Lv6-10. | [APPROVED] |
| D26 | (2026-12-09) **The world mixes two kinds of creatures:** tameable creatures that look like the companion species (tamed through cards), and monsters with their own varied designs that **cannot be tamed**. | [APPROVED] |
| D27 | (2026-12-09) **First slice scope:** Serafel only; turtle + tiger; Serafel starting square and its road only; two monster types (passive Lv1-3, aggressive Lv4-5). | [APPROVED] |
| D28 | (2026-12-14) **Riding unlocks at Companion Level 120:** a rideable companion gains its riding skill at Companion Level 120 (Stage 3). | [APPROVED] |
| D29 | (2026-12-14) **Slice starter cards:** in the first slice every character starts with 3 empty taming cards per T1 species in the bag (no vendor); the player still has to tame with them (D12). The full game keeps D23: T1 cards from main-city merchants, all others drop by rarity. | [APPROVED] |
| D30 | (2026-12-14) **Balance Audit CI mode:** the audit tool runs in report-only mode during CI; the CI step **must never fail the build**. | [APPROVED] |
| D31 | (2027-01-01) **Turtle S1 model:** `art/models/turtle_s1_v2/turtle_s1_v2.glb` (look, walk and idle) is approved. Parts of the shell or plates clipping into the body is accepted as is. | [APPROVED] |

**How this document reads D5 to D7.** Each companion has three forms. Stage 1 (first form) covers Companion Level 1 to 60. Stage 2 (the owner's "second evolution", the second form) starts at Companion Level 60 and covers levels up to 120. Stage 3 (the "final evolution") starts at Companion Level 120. Companion Level and Evolution Stage stay two separately stored values; the stage sets the companion's level cap, which is the link the owner chose. In older text below, "1st evolution" means the evolution into Stage 2 and "2nd evolution" means the evolution into Stage 3. Details these decisions left open were approved with D8, using the recommended options in section 9.

---

## Table of contents

1. Recommendations summary
2. Game systems specification
3. Companion template (fully filled example)
4. Technical recommendations
5. Data model
6. Repository structure
7. Roadmap
8. Task backlog (first 30 tasks)
9. Open decisions

---

## 1. Recommendations summary

The ten recommendations with the highest impact on whether ELTH succeeds, ranked from most to least impactful.

| # | Recommendation | Tag | One-line reason |
|---|---|---|---|
| 1 | **Equal Pair Power Budget.** Every character-plus-companion pair has the same total power budget, whatever the race, class or companion rarity. The Tamer moves more of its budget into the companion; it does not get more budget. | [APPROVED] | One structural rule enforces equal races, a non-dominant Tamer, and "rare is not always best" at the same time. |
| 2 | **Game rules live in a tested shared library and in schema-validated data files, never in engine scripts.** | [APPROVED] | Keeps formulas testable, lets the client engine be replaced without losing the game, and lets coding agents work safely. |
| 3 | **Build a vertical slice first** (one race, Trainee plus two first-spec classes, one zone, one dungeon, six companion species with full evolution lines) before multiplying content. | [APPROVED] | Proves the three core loops are fun before money and time go into content volume. |
| 4 | **Rarity controls obtainability and mechanical uniqueness, never raw stat totals.** | [APPROVED] | Directly implements balance rule 3 and the "never conflate rarity, power, role and stage" rule. |
| 5 | **One summoned companion per player in combat, a fixed shared swap cooldown for everyone, and a 3-second "settling" period after each swap.** | [APPROVED] | Stops swap speed from becoming role-switching speed, which is the main route to a Tamer that is best at everything. |
| 6 | **Companion forms are level-banded (owner decision):** Stage 1 for Companion Level 1 to 60, Stage 2 from 60, final Stage 3 at 120. Level stops at each stage cap while XP keeps accumulating; the player unlocks each evolution by meeting its requirement. | Level bands and XP banking [APPROVED]; extra requirement (materials + trial) [APPROVED] | Gives each form a long, visible life and makes every evolution a milestone. |
| 7 | **Evolution change checklist:** each evolution must change at least four visual or gameplay categories, including at least one silhouette change and at least one gameplay change. | [APPROVED] | Makes "evolution is not just bigger numbers or a recolor" testable during art and design review. |
| 8 | **Progress-based taming** with visible progress, bounded randomness and condition gates, instead of a flat success chance. | [APPROVED] | Keeps rare creatures rare without the frustration of pure luck, and keeps taming inside exploration. |
| 9 | **Equal value per Skill Point across skill tiers**, and rank prices set so a player can fully max only about two-thirds of their skills by Level 60. | [APPROVED] | Keeps old skills relevant to upgrade (AI rule 14) and turns Skill Points into real build choices. |
| 10 | **Godot 4 (C#) client plus an engine-independent, authoritative .NET zone server, PostgreSQL, and an automated balance audit in CI.** | [APPROVED] | A free, text-friendly engine for an agent-assisted team, a server architecture that can grow past a few hundred players, and balance that is checked on every change. |

---

## 2. Game systems specification

### 2.0 Global rules that apply to every system

| Rule | Tag | Reason |
|---|---|---|
| ELTH is a standalone, original Fantasy MMORPG. | [APPROVED] | Owner's identity decision. |
| Six progression values are stored and shown separately and are never merged: **Character Level, JP, Skill Points, Skill Level, Companion Level, Companion Evolution Stage.** | [APPROVED] | Owner's progression rule. |
| **One verb per progression value,** each taught when it first matters (see 2.3.1). | [APPROVED] | Keeps six separate values understandable to a new player. |
| **No new player-facing progression value may be added** without owner approval. Passive upgrade ranks are presented as part of the skill-rank family on tooltips, not as a new headline value. | [APPROVED] | The debate's customer test: a seventh headline number drives players away. |
| **Pair Power Budget (PPB):** at a given level bracket and gear tier, every character-plus-companion pair scores within ±5% on the benchmark suite (see 2.14). | [APPROVED] | The structural enforcement of balance rules 1, 2, 3 and 15. |
| All placeholder names are written `PLACEHOLDER_...` or as letters and numbers (Race A, Family 1). | [APPROVED] (AI rule 3) | No final names without the owner. |

### 2.1 Races

**Approved base**

| Item | Tag |
|---|---|
| Three races, equal in total power; no race has an overall advantage. | [APPROVED] |
| Races differ in visual identity, classes, skills and playstyle. | [APPROVED] (design document, section 2) |
| Every character starts as a Trainee of the chosen race. | [APPROVED] |
| Each race has a starting character, initial and advanced classes, unique skills, fitting gear, its own architecture, lore, cities and zones. | Design requirement from section 2; specific content is [APPROVED] |

**Proposed structure**

| Proposal | Tag | Reason |
|---|---|---|
| Races are referred to as **Race A, Race B, Race C** until the owner approves names and lore. | [APPROVED] | Avoids inventing final names. |
| Each race has an equal **base stat total** (starter value: 50 points across five primary stats), distributed differently. Equal totals are necessary but not sufficient; the balance audit is the real proof. | [APPROVED] | Gives each race a physical identity without a raw advantage. |
| **Coverage rule:** at every level bracket, every race can field a functional party (a tank, a healer and damage). | [APPROVED] | A race that lacks a healer in some bracket is weaker in PvE, which breaks race equality. |
| Each race has one **racial trait**, situational rather than numeric (for example, a movement or utility ability), with an equal budget across races. | [APPROVED] | Adds identity without a constant stat advantage that would show up in every fight. |

**Starter base stats (proposal, illustrative distribution only)**

| Race | Power | Agility | Intellect | Vitality | Spirit | Total | Design direction (not lore) |
|---|---|---|---|---|---|---|---|
| Race A | 12 | 9 | 8 | 12 | 9 | 50 | Sturdy, martial |
| Race B | 8 | 10 | 13 | 9 | 10 | 50 | Arcane, precise |
| Race C | 10 | 13 | 8 | 9 | 10 | 50 | Agile, wild |

[APPROVED] Reason: gives three distinct physical identities with identical totals, ready for the audit.

### 2.2 Classes and specializations

**Approved base**

| Item | Tag |
|---|---|
| Every character starts as Trainee. | [APPROVED] |
| First specialization unlocks at **Level 10 + JP 10**. | [APPROVED] |
| The Tamer class specializes in taming. | [APPROVED] |
| Supported functional roles: Warrior, Assassin/Ranger, Mage, Support/Healer, Tamer, Tank. These are roles, not a final class list. | Owner's design document (section 3) |
| Every class is useful; none is best in every situation. | Owner's balance philosophy |

**Proposed class structure**

| Proposal | Tag | Reason |
|---|---|---|
| **Shared role framework plus race-flavored kits.** Each functional role has a mechanical skeleton (resource type, threat rules, healing rules, budget). Each race builds its own classes on that skeleton, with its own weapons, skill themes and one signature mechanic per class. | [APPROVED] | Gives races genuinely different classes while keeping balance work and content cost under control. |
| **3 specializations per race at Level 10 + JP 10; each opens 2 sub-specializations at Level 60 + JP 50; Sovereign specialization at Level 150.** That gives each race 3 specializations, 6 sub-specializations and 6 Sovereign versions. | [APPROVED] (owner decision D2 to D4) | Owner's structure; 6 sub-specializations per race map exactly onto the 6 functional roles. |
| At least one specialization per race must include **healing from Level 10**, and at least one must include **tanking from Level 10**. | [APPROVED] | Satisfies the coverage rule before sub-specializations exist at Level 60. |
| **Sovereign specialization (Level 150)** is the strongest version of the chosen sub-specialization: upgraded versions of its signature skills, one Sovereign capstone skill, and a stronger class mechanic. It never adds a new role. Extra requirement beyond Level 150 (for example a JP amount or a Sovereign trial) is open. | Level 150 [APPROVED]; contents and extra requirement [APPROVED] | "Strongest version of the same specialization" without breaking role identity (AI rule 16). |
| **Trainee trials:** between Level 1 and 10, the Trainee completes a short trial for each of the 3 specializations, using a sample of its signature skill. Trials grant JP. | [APPROVED] | The player tries each family before choosing, and earns the JP needed to choose. |

**Proposed specialization template per race (role coverage, names are placeholders)**

| Specialization (placeholder) | Role from Level 10 | Sub-specialization 1 (L60 + JP 50) | Sub-specialization 2 (L60 + JP 50) | Weapon direction | Companion relationship |
|---|---|---|---|---|---|
| Spec 1: Frontline | Tank / melee damage hybrid | Tank | Warrior | Heavy one-hander plus shield, or two-hander | Companion supports or takes secondary threat |
| Spec 2: Arcane | Ranged magic plus light healing | Mage | Support/Healer | Staff or focus | Companion protects the caster |
| Spec 3: Hunter | Agile damage with a companion focus (light taming bonus) | Assassin/Ranger (dual blades or crossbow, speed, combos) | Tamer (full taming and companion management) | Dual blades, crossbow, or whip/focus for the Tamer | Companion sets up combos; for the Tamer, the companion is the star |


[APPROVED] Reason: 3 specializations × 2 sub-specializations = 6, one per functional role (Tank, Warrior, Mage, Support/Healer, Assassin/Ranger, Tamer), so every race covers all six roles. Each race builds these with its own kits, so races differ in playstyle while sharing balance infrastructure. A race may move one sub-specialization to a different specialization to strengthen its identity, as long as the coverage rule holds. Alternative for the owner: make the Tamer its own specialization at Level 10 (then Assassin/Ranger must move under Frontline); see section 9.

**Tamer rules (the most dangerous class, per the debate)**

| Rule | Tag | Reason |
|---|---|---|
| The Tamer specializes in taming and companion management. | [APPROVED] | Owner decision. |
| Tamer budget split (from the Tamer sub-specialization; the Hunter specialization before Level 60 uses 60/40): **character 50% / companion 50%** of the Pair Power Budget, versus **character 70% / companion 30%** for other classes. Total budget is equal. | [APPROVED] | Strength in management, not personal damage, without total dominance. |
| Tamer companion-boost skills **amplify the companion's existing role only**. They never grant a role the species does not have. | [APPROVED] | Stops the Tamer from covering every role through one companion. |
| The Tamer does **not** reduce the shared swap cooldown. | [APPROVED] | Swap speed equals role-switching speed. |
| Tamer advantages: taming progress ×1.3, +10 roster storage slots, one extra loadout slot (4 instead of 3), may attempt to tame creatures up to 5 levels above their own level, and has command skills (focus target, hold position, unleash). | [APPROVED] | A clear numeric and practical edge in taming and management. |
| Everyone can tame; the Tamer is better at it, never the only one able to do it. | [APPROVED] | Taming is part of exploration for every player. |

### 2.3 Progression

#### 2.3.1 The six separate values

| Value | Stored on | Verb (what the player does with it) | Source | Taught when | Tag |
|---|---|---|---|---|---|
| Character Level | Character | **Unlocks** zones, skills and content | Character XP | Level 2 | Value [APPROVED]; teaching flow [APPROVED] |
| JP | Character | **Qualifies** you for a class | Trainee trials, class quests, class trials, first-time class achievements; never generic kills | When the first Trainee trial appears | Value [APPROVED]; sources [APPROVED] |
| Skill Points | Character | **Spend** to raise skill levels | 2 per level up to Level 60 | First level-up, with a persistent "unspent points" indicator | [APPROVED] (2 per level to 60) |
| Skill Level | Each character skill and each companion skill | **Shows** how upgraded a skill is | Spending Skill Points (character skills) | First skill tooltip | Value [APPROVED]; display [APPROVED] |
| Companion Level | Each companion | **Grows** the companion's stats | Companion XP from combat while summoned, and from feeding items | After the first tame | [APPROVED] (independent value) |
| Evolution Stage | Each companion | **Transforms** the companion | Meeting an evolution requirement | When the first evolution requirement is half complete | [APPROVED] (independent value) |

#### 2.3.2 Character Level and XP

| Item | Starter value | Tag | Reason |
|---|---|---|---|
| Level cap | **At least 150** (Sovereign specialization at Level 150, owner decision D4); exact cap open | Minimum [APPROVED]; exact cap [APPROVED] | Recommended: 150 at launch, so Sovereign is the endgame goal. |
| XP to next level | `XPtoNext(L) = floor(80 × L^1.9 + 120)` | [APPROVED] | Smooth curve; gives roughly 200 XP at L1, about 6,500 at L10, about 51,000 at L30 and about 185,000 at L59. |
| Target play time | L10 ≈ 2 h, L20 ≈ 8 h, L40 ≈ 45 h, L60 ≈ 150 h; L150 pace to be set when content past 60 is planned | [APPROVED] | Pace check for content planning; adjust the curve to hit these. |
| Per level | Stats rise, skills unlock per the unlock schedule, Skill Points granted, new zones and content open by level requirement. | [APPROVED] | Owner's per-level rules. |

#### 2.3.3 JP

| Item | Starter value | Tag | Reason |
|---|---|---|---|
| JP sources | Trainee trials (3 JP each for the 3 specializations, plus a final trial), class quests, class trials, first-time class achievements | [APPROVED] | JP is "proof of training," clearly different from XP, and has no rabbit grinding. |
| JP 10 reachable by about Level 9 to 10 through the normal Trainee path | Pace target | [APPROVED] | The approved Level 10 + JP 10 gate is reached naturally, not by grinding. |
| JP after first specialization | Earned through class quests and trials; spent on class gates (sub-specialization needs JP 50 at Level 60 [APPROVED]; any Sovereign JP requirement is open) and class-defining unlocks | [APPROVED] | Gives JP a lasting purpose while staying separate from Skill Points. JP use after first spec is listed as an open decision. |

#### 2.3.4 Skill Points and Skill Levels

| Item | Starter value | Tag | Reason |
|---|---|---|---|
| Skill Points per level | **2 per level up to Level 60** | [APPROVED] | Owner decision. |
| Total by Level 60 | **118** if granted for each level gained from 2 to 60; 120 if Level 1 also grants 2 | [APPROVED] (interpretation) | The document does not say whether Level 1 grants points. Recommended: 118. |
| Old skill levels can be upgraded | Yes, always | [APPROVED] | Owner decision. |
| Skill Level range | Rank 1 to 10 | [APPROVED] | Enough room for milestones without making ranks meaningless. |
| Rank cost | Rank 1 free on unlock; ranks 2 to 5 cost 1 SP each; ranks 6 to 10 cost 2 SP each (14 SP to max one skill) | [APPROVED] | With about 12 character active skills by Level 60, maxing all would need about 168 SP; 118 SP maxes about two-thirds, so choices matter. |
| Rank caps by level | Ranks 1 to 3: any level; 4 to 6: Level 20+; 7 to 8: Level 40+; 9 to 10: Level 55+ (rank caps past Level 60 are set with the sub-specialization skill points, see decision 39) | [APPROVED] | Stops early over-investment and spreads decisions across the game. |
| Rank scaling | `RankMult = 1 + 0.08 × (rank − 1)` (rank 10 = 1.72×) | [APPROVED] | Meaningful growth per rank without making rank 10 absurd. |
| Rank milestones | Ranks 5 and 10 add a mechanical upgrade (for example, a second target, a slow, a shorter cooldown, a cleanse) | [APPROVED] | Old skills gain new behavior, not only numbers, so they stay relevant. |
| Equal value per SP | The marginal value of one SP on any skill, in its intended use, stays within ±10% across skills of all tiers | [APPROVED] | Implements AI rule 14 numerically; checked by the balance audit. |
| Respec | Free Skill Point reset before the first specialization; afterwards a reset costs in-game gold (rising, then decaying over time). Never purchasable with real money. | [APPROVED] | Players will make mistakes; a lock-in with no exit drives them away. Respec is listed as not approved. |

#### 2.3.5 Skill unlock schedule (character)

| Level | Unlock | Tag |
|---|---|---|
| 1 | Two Trainee active skills (race-flavored) | [APPROVED] |
| 6 | One Trainee active skill | [APPROVED] |
| 10 | First specialization: three class active skills | Gate [APPROVED]; skill count [APPROVED] |
| 20 | **New active skill tier** (two skills: one burst or utility, one defensive or role tool) | Cadence [APPROVED]; contents [APPROVED] |
| 40 | **New active skill tier** (two skills, including the specialization's long-cooldown signature) | Cadence [APPROVED]; contents [APPROVED] |
| 60 | **New active skill tier** + **sub-specialization** (Level 60 + JP 50): sub-specialization skills | Cadence and gate [APPROVED]; contents [APPROVED] |
| 80, 100, 120, 140 | **New active skill tier** every 20 levels (sub-specialization skills) | Cadence [APPROVED]; contents [APPROVED] |
| 150 | **Sovereign specialization**: Sovereign capstone and upgraded signature skills | Level 150 [APPROVED]; contents [APPROVED] |

Rule: each tier skill has a **different job** in the rotation (filler, burst/utility, signature, capstone), so a complete rotation needs skills from every tier. [APPROVED] Reason: "stronger or more specialized" is delivered as specialization, keeping old skills in use.

### 2.4 Skills

| Item | Tag |
|---|---|
| Active and passive skills both exist. | [APPROVED] |
| Active categories: physical attacks, magic attacks, defense, healing, buffs, debuffs, crowd control, companion skills. | Owner's design document |
| New active skills every 20 levels for the skill's owner (character or companion); stronger or more specialized, never cosmetic copies. | [APPROVED] |
| Old skills stay upgradeable and relevant. | [APPROVED] |
| Passives start locked and unlock through companion evolutions; they are upgradeable; an extra passive slot is tied to the 2nd evolution; each companion has its own passive path, not a shared tree. | [APPROVED] |

**Active skill data shape (proposal)**

Every active skill defines: `id`, `ownerType` (Character or Companion), `ownerRef` (class or species), `tier` (0 Trainee, 1 first spec, 20, 40, 60), `job` (filler, burst, utility, defensive, signature, capstone), `targeting`, `range`, `castTime`, `cooldown`, `resourceCost`, `basePower`, `scalingStat`, `element`, `effects[]`, `rankMilestones{5, 10}`, `pvpScalar`. [APPROVED] Reason: one shape for character and companion skills keeps tooling and balancing uniform.

#### 2.4.1 Specialization kits (Race A example)

> **Superseded by D10 (2026-12-07):** the class tree now follows `docs/INSPIRATION_MAP.md` section 4, and the kits for all three races live in `data/classes`, `data/skills` and `data/passives`. The passive rules and the cadence below still apply; the Race A kit tables are kept for history.

> Owner request (2026-12-07): every specialization gets its own active and passive skills that fit it. **Everything in this subsection is [PROPOSAL – needs owner approval]**; all names are placeholders. The unlock rule for specialization passives is owner decision D9 (pending; the recommended option is used here).

**Character passive rules**

| Item | Starter value | Tag |
|---|---|---|
| Unlock | One passive with the specialization (Level 10), one with the sub-specialization (Level 60), one with the Sovereign specialization (Level 150). Earlier passives are kept. | [PROPOSAL – needs owner approval] (D9) |
| Ranks | 1 to 5. Rank 1 is free on unlock; ranks 2 to 5 cost 1 Skill Point each (the same Skill Points as active skills; no new progression value). | [PROPOSAL – needs owner approval] |
| Caps | A stat passive adds at most +15% at rank 5; proc passives have an internal cooldown of at least 8 s; all passives together respect the global +25% cap per stat. | [PROPOSAL – needs owner approval] (same caps as companion passives) |
| Identity | Each passive changes how the class plays (a mechanic), not only a number. | [PROPOSAL – needs owner approval] (AI rule 7 spirit) |

**Active skill cadence used below:** specialization skills at Level 10 (×3), 20 (×2) and 40 (×2, including the signature); sub-specialization skills at Level 60 (×2), 80, 100, 120 and 140 (×1 each); Sovereign at Level 150: one capstone plus an upgraded signature. Each skill has a different job in the rotation.

**Spec 1: Frontline (Tank / melee hybrid; Race A is sturdy and martial)**

| Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|
| 10 | PLACEHOLDER_SKILL_Shield_Bash | filler | Strike that builds threat and a short slow. |
| 10 | PLACEHOLDER_SKILL_Brace | defensive | 4 s damage reduction; perfect timing reflects part of the hit. |
| 10 | PLACEHOLDER_SKILL_Charge | utility | Dash to a target and briefly stun it. |
| 20 | PLACEHOLDER_SKILL_Cleave | burst | Wide arc that hits up to 4 enemies. |
| 20 | PLACEHOLDER_SKILL_War_Cry | utility | Taunts nearby enemies and buffs the party's defense. |
| 40 | PLACEHOLDER_SKILL_Iron_Bulwark | signature | Plants the shield: a frontal wall that blocks projectiles for allies. |
| 40 | PLACEHOLDER_SKILL_Rally | defensive | Converts recent damage taken into a heal over time. |
| Passive (L10) | PLACEHOLDER_PASSIVE_Unbroken | | Each hit taken adds a Resolve stack (max 5, +2% defense each); Resolve fades out of combat. |

| Sub-specialization | Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|---|
| **Tank** | 60 | PLACEHOLDER_SKILL_Fortress_Stance | defensive | Stance: much higher threat and armor, slower movement. |
| | 60 | PLACEHOLDER_SKILL_Chain_Pull | utility | Pulls one enemy to you. |
| | 80 | PLACEHOLDER_SKILL_Guardian_Link | utility | Redirects 30% of an ally's damage to you. |
| | 100 | PLACEHOLDER_SKILL_Earthbreaker | burst | Ground slam that knocks down nearby enemies. |
| | 120 | PLACEHOLDER_SKILL_Last_Stand | defensive | Cannot drop below 1 HP for 5 s. |
| | 140 | PLACEHOLDER_SKILL_Aegis_Dome | signature | Dome that halves damage for allies inside. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Bastion | | Blocking an attack lowers Brace's cooldown by 1 s. |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Immortal_Wall + upgraded Iron Bulwark; passive PLACEHOLDER_PASSIVE_Unyielding (Resolve stacks also add threat) | capstone | Immortal Wall: the whole party ignores the next lethal hit. |
| **Warrior** | 60 | PLACEHOLDER_SKILL_Rending_Strike | filler | Bleed that stacks 3 times. |
| | 60 | PLACEHOLDER_SKILL_Berserk | burst | 8 s of faster attacks; lower defense. |
| | 80 | PLACEHOLDER_SKILL_Whirlwind | burst | Spinning attack while moving. |
| | 100 | PLACEHOLDER_SKILL_Execute | burst | Big hit on targets under 30% HP. |
| | 120 | PLACEHOLDER_SKILL_Battle_Leap | utility | Leap to a location and stun on landing. |
| | 140 | PLACEHOLDER_SKILL_Titan_Blade | signature | Charged two-handed blow that breaks armor. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Bloodlust | | Each kill refreshes Berserk's duration by 2 s. |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Warlord_Fury + upgraded Titan Blade; passive PLACEHOLDER_PASSIVE_Relentless (bleeds heal you for 2% of damage) | capstone | Warlord Fury: chain of five strikes across nearby enemies. |

**Spec 2: Arcane (ranged magic plus light healing)**

| Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|
| 10 | PLACEHOLDER_SKILL_Arcane_Bolt | filler | Ranged bolt; builds Charge. |
| 10 | PLACEHOLDER_SKILL_Mend | defensive | Small heal on an ally. |
| 10 | PLACEHOLDER_SKILL_Blink | utility | Short teleport. |
| 20 | PLACEHOLDER_SKILL_Arcane_Burst | burst | Spends Charge for a big hit. |
| 20 | PLACEHOLDER_SKILL_Ward | defensive | Absorb shield on an ally. |
| 40 | PLACEHOLDER_SKILL_Star_Rift | signature | Rift that pulls enemies and damages them over time. |
| 40 | PLACEHOLDER_SKILL_Silence | utility | Interrupts and silences a caster. |
| Passive (L10) | PLACEHOLDER_PASSIVE_Resonance | | Every third spell costs no resource. |

| Sub-specialization | Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|---|
| **Mage** | 60 | PLACEHOLDER_SKILL_Flame_Lance | filler | Fire line that pierces enemies. |
| | 60 | PLACEHOLDER_SKILL_Frost_Nova | utility | Freezes nearby enemies for 2 s. |
| | 80 | PLACEHOLDER_SKILL_Meteor | burst | Delayed large area hit. |
| | 100 | PLACEHOLDER_SKILL_Mana_Shield | defensive | Damage taken is paid from the resource. |
| | 120 | PLACEHOLDER_SKILL_Chain_Lightning | burst | Jumps between 5 enemies. |
| | 140 | PLACEHOLDER_SKILL_Cataclysm | signature | Huge channelled area spell. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Elemental_Flow | | Alternating elements gives +3% damage per rank (cap +15%). |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Arcane_Singularity + upgraded Star Rift; passive PLACEHOLDER_PASSIVE_Overflow (crits refund resource) | capstone | Singularity: collapses all nearby enemies into one point. |
| **Support/Healer** | 60 | PLACEHOLDER_SKILL_Renew | filler | Heal over time. |
| | 60 | PLACEHOLDER_SKILL_Purify | utility | Removes one debuff. |
| | 80 | PLACEHOLDER_SKILL_Circle_of_Light | burst | Area heal. |
| | 100 | PLACEHOLDER_SKILL_Haste_Hymn | utility | Party attack and cast speed buff. |
| | 120 | PLACEHOLDER_SKILL_Guardian_Spirit | defensive | Saves an ally from death once. |
| | 140 | PLACEHOLDER_SKILL_Sanctuary | signature | Zone that heals and cleanses each second. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Echo_of_Grace | | Overhealing becomes a small shield. |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Rebirth + upgraded Sanctuary; passive PLACEHOLDER_PASSIVE_Lightbearer (heals also cleanse) | capstone | Rebirth: revives fallen allies in an area. |

**Spec 3: Hunter (agile damage with a companion focus)**

| Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|
| 10 | PLACEHOLDER_SKILL_Quick_Shot | filler | Fast attack; marks the target. |
| 10 | PLACEHOLDER_SKILL_Evasive_Roll | defensive | Roll that dodges one attack. |
| 10 | PLACEHOLDER_SKILL_Command_Strike | utility | Companion strikes the marked target. |
| 20 | PLACEHOLDER_SKILL_Twin_Fang | burst | You and the companion hit together for bonus damage. |
| 20 | PLACEHOLDER_SKILL_Snare_Trap | utility | Trap that roots an enemy. |
| 40 | PLACEHOLDER_SKILL_Pack_Hunt | signature | For 8 s, your hits on a marked target trigger companion attacks. |
| 40 | PLACEHOLDER_SKILL_Smoke_Veil | defensive | Drops threat and grants brief stealth. |
| Passive (L10) | PLACEHOLDER_PASSIVE_Bond | | When you and your companion hit the same target within 2 s, both gain +3% damage per rank (cap +15%). |

| Sub-specialization | Level | Skill (placeholder) | Job | What it does |
|---|---|---|---|---|
| **Assassin/Ranger** | 60 | PLACEHOLDER_SKILL_Backstab | burst | Big hit from behind or stealth. |
| | 60 | PLACEHOLDER_SKILL_Poison_Blade | filler | Stacking poison. |
| | 80 | PLACEHOLDER_SKILL_Shadow_Step | utility | Teleport behind a target. |
| | 100 | PLACEHOLDER_SKILL_Volley | burst | Rain of bolts on an area. |
| | 120 | PLACEHOLDER_SKILL_Vanish | defensive | Full stealth and threat reset. |
| | 140 | PLACEHOLDER_SKILL_Death_Mark | signature | Marks a target; it takes more damage and the mark explodes. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Opportunist | | Crits against slowed or rooted targets reset Evasive Roll. |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Thousand_Cuts + upgraded Death Mark; passive PLACEHOLDER_PASSIVE_Ghost (first hit from stealth always crits) | capstone | Thousand Cuts: flurry that hits every marked enemy. |
| **Tamer** | 60 | PLACEHOLDER_SKILL_Focus_Target | utility | Companion focuses a target (command skill). |
| | 60 | PLACEHOLDER_SKILL_Hold_Position | utility | Companion holds a spot (command skill). |
| | 80 | PLACEHOLDER_SKILL_Unleash | burst | Companion uses its strongest skill now (command skill). |
| | 100 | PLACEHOLDER_SKILL_Soothing_Bond | defensive | Heals the companion and shares damage with it. |
| | 120 | PLACEHOLDER_SKILL_Primal_Roar | utility | Amplifies the companion's existing role for 10 s (never adds a role). |
| | 140 | PLACEHOLDER_SKILL_Twin_Souls | signature | You and the companion swap positions and share buffs. |
| | Passive (L60) | PLACEHOLDER_PASSIVE_Beast_Master | | The Tamer's approved advantages (taming ×1.3, +10 roster, 4 loadout slots, tame up to 5 levels above). |
| | Sovereign (L150) | PLACEHOLDER_SKILL_Apex_Command + upgraded Twin Souls; passive PLACEHOLDER_PASSIVE_Kinship (companion crits shorten your command cooldowns) | capstone | Apex Command: the companion's role skill is empowered for 15 s. Respects the 50/50 budget and never lowers the shared swap cooldown. |

Reason: each specialization and sub-specialization has its own rotation, its own mechanic and a passive that changes how it plays, so no two feel the same (AI rules 6, 13 and 16 applied to classes). Race B and Race C get their own kits on the same cadence and role skeleton, with different themes and mechanics.

**Passive philosophy by companion nature (owner's examples, not a final list)**

| Nature | Passive direction |
|---|---|
| Dragon-like | Power, elemental damage |
| Phoenix-like | Energy, recovery |
| Golem-like | Defense, endurance |
| Shadow-like | Speed, evasion |

**Passive rules**

| Rule | Starter value | Tag | Reason |
|---|---|---|---|
| Each species has its own **passive pool of three passives** (A, B, C). | 3 per species | [APPROVED] | Its own path, not a shared tree. |
| Stage 1 (first form, Companion Level 1 to 60): passive slot 1 exists but is **locked**. | | Passives start locked [APPROVED]; slot detail [APPROVED] | Matches "passives start locked." |
| Evolution into Stage 2 (the owner's "second evolution", at Companion Level 60): unlocks passive A in slot 1 **and the extra slot 2**, with a choice of passive B or C. | | Extra slot at the 2nd evolution [APPROVED]; reading "2nd evolution" as Stage 2 follows the owner's 2026-12-06 wording, confirm in section 9 | The extra slot arrives with the first big transformation and becomes a playstyle choice. |
| Final evolution into Stage 3 (Companion Level 120): the **advanced skill tree** opens; passive rank cap rises from 5 to 8 (still under the global cap) and the B/C choice can be swapped at a rest point. | | Advanced skill tree at 120 [APPROVED]; passive details [APPROVED] | The final form adds depth without new slots, protecting balance rule 6. |
| Passive upgrade ranks | Ranks 1 to 5, upgraded with species-specific materials | [APPROVED] | Implements "upgradeable" without consuming character Skill Points. |
| Cap per stat passive | Max +15% at rank 5 | [APPROVED] | Balance rule 6. |
| Global passive cap | All passives combined add at most +25% to any single stat | [APPROVED] | Balance rule 6: no limitless strength. |
| Proc passives | Every special-effect passive has an internal cooldown (starter: 8 s minimum) | [APPROVED] | Prevents proc stacking from becoming unlimited. |

### 2.5 Companions

**Approved base**

| Item | Tag |
|---|---|
| All companions are mythical or fantasy creatures, never ordinary animals. | [APPROVED] |
| Companions have visual and combat evolution stages. | [APPROVED] |
| Each companion has 15 identity fields: name, rarity tier, type, base form, size, combat role, stats, active skills, passive skills, evolution stages, look of each stage, skills unlocked, combat style, strengths, weaknesses. | Owner's design document |
| Rarity, base power, combat role and evolution stage are never conflated. Rare is not always better. Every companion has a distinct tactical use. | Owner's balance philosophy |
| Companion roles: Tank, Damage Dealer, Support, Healer, Control, Hybrid. Each creature has one defined combat identity, not all roles. | Owner's design document |

**Categories (owner's examples, not final):** Dragons, Phoenixes, Golems, Spirit Beasts, Shadow Creatures, Elemental Beasts, Ancient Beasts, Cursed Creatures, Mythical Guardians.

**Rarity (proposal)**

| Tier ID | Suggested display name | What rarity controls | What rarity does NOT control | Tag |
|---|---|---|---|---|
| T1 | PLACEHOLDER (suggested "Common") | Widely spawning; simple conditions; short material chain; 1 unique mechanic | Base power, role, evolution count | [APPROVED] |
| T2 | PLACEHOLDER (suggested "Uncommon") | Regional; light conditions | Same as above | [APPROVED] |
| T3 | PLACEHOLDER (suggested "Rare") | Specific zones or times; moderate conditions; 2 unique mechanics | Same as above | [APPROVED] |
| T4 | PLACEHOLDER (suggested "Epic") | Special conditions (weather, events, guardians); long material chain | Same as above | [APPROVED] |
| T5 | PLACEHOLDER (suggested "Mythic") | Unique world events, forbidden zones, story gates; 3 unique mechanics, usually more situational | Same as above | [APPROVED] |

Rule: **at equal Companion Level and Evolution Stage, every species within a role has the same stat budget** (±5%). Rarer species get more unusual, more situational mechanics, not bigger totals. Common species are reliable and simple; rare species are powerful in their niche and weaker outside it. [APPROVED] Reason: rarity stays desirable (prestige, uniqueness, collection) without making 90% of the roster obsolete.

**Role stat templates at Companion Level 1, Stage 1 (starter values, proposal)**

Budget: 100 points per species at Level 1, Stage 1, distributed by role. Growth per Companion Level: +6% of the Level 1 value, compounding additively.

| Role | HP | Attack/Magic | Defense | Resistance | Speed | Total | Notes |
|---|---|---|---|---|---|---|---|
| Tank | 35 | 10 | 25 | 20 | 10 | 100 | Taunt, threat bonus |
| Damage Dealer | 18 | 40 | 12 | 12 | 18 | 100 | |
| Support | 22 | 18 | 18 | 22 | 20 | 100 | Buff and debuff kits |
| Healer | 24 | 20 | 16 | 24 | 16 | 100 | Healing uses Attack/Magic as power |
| Control | 20 | 22 | 16 | 18 | 24 | 100 | CC durations, slows |
| Hybrid | 24 | 26 | 18 | 16 | 16 | 100 | Two half-strength role tools |

[APPROVED] Reason: role determines distribution; the identical total enforces the budget.

**Companion Level**

| Item | Starter value | Tag |
|---|---|---|
| Companion Level is independent of Character Level and Evolution Stage. | | [APPROVED] |
| Companion Level caps by stage | Stage 1: 1 to 60; Stage 2: 60 to 120; Stage 3: from 120, final cap open (recommended 150, to match the Sovereign level) | Bands [APPROVED]; final cap [APPROVED] |
| XP at a stage cap | Level stops at the cap but companion XP keeps accumulating | [APPROVED] |
| What banked XP does | On evolution, banked XP is applied at once, up to the new stage's cap; any excess stays banked | [APPROVED] |
| Companion XP sources | Combat while summoned (100% share); feeding items; benched companions in the loadout gain 25% | [APPROVED] |
| Companion XP curve | Same formula as characters, × 0.6 | [APPROVED] |
| A companion's level may exceed its owner's level by at most 5 | | [APPROVED] |
| New companion active skills | Every 20 Companion Levels (20, 40, 60, 80, 100, 120, 140), plus the Stage 2 skill tree and the Stage 3 advanced skill tree | Cadence [APPROVED] (every 20 levels for the skill's owner); trees [APPROVED]; details [APPROVED] |

**Companion slots and summoning**

| Item | Starter value | Tag | Reason |
|---|---|---|---|
| Summoned in combat | **1 per player** (all classes, including Tamer) | [APPROVED] | Keeps the character central, keeps server and boss design manageable. |
| Loadout (quick-select) | 3 (Tamer: 4) | [APPROVED] | Tactical choice without swap spam. |
| Roster storage | 20 (Tamer: 30); expandable through gameplay | [APPROVED] | Room to collect; Tamer advantage in management. |
| Swap cooldown | 30 s, shared, not reducible by any class | [APPROVED] | Prevents role-switching abuse. |
| Settling period | First 3 s after entering combat, 50% output | [APPROVED] | Punishes swap-dancing for everyone. |
| Companion defeat | Companion is knocked out, returns after 60 s or at a rest point; no permanent loss | [APPROVED] | Avoids punishing players for experimenting. |

### 2.6 Evolution

| Item | Tag |
|---|---|
| Evolution is a real transformation: body structure, size, head, limbs, wings, horns, natural armor, colors, aura, VFX, movement, attack style and stats can change. | [APPROVED] (companions have visual + combat evolution stages); details from owner's document |
| The creature stays recognizable. Each species has its own evolution line; lines must not look alike. | Owner's design document |
| Evolutions add abilities without erasing earlier stages' value. | Owner's balance philosophy |

**Evolution rules (proposal)**

| Rule | Starter value | Tag | Reason |
|---|---|---|---|
| Standard line length | 3 stages (base form plus two evolutions) | [APPROVED] | Enough transformation, manageable art cost. |
| Trigger | Player-initiated when the companion has reached the stage's level (60 for Stage 2, 120 for Stage 3) and meets the rest of the **evolution requirement**: species materials + an evolution trial (a short species-specific challenge) | Level points [APPROVED]; materials and trial [APPROVED] | Owner's level bands plus an exploration goal for each evolution. |
| Level requirement | Stage 2: Companion Level 60; Stage 3: Companion Level 120 | [APPROVED] | Owner decision D5 to D7. |
| Evolution does not change Companion Level | | [APPROVED] (implements [APPROVED] independence) | Values stay separate. |
| Abilities are kept | Skills and passives from earlier stages are kept and remain upgradeable | [APPROVED] | Balance rule 7. |
| Stat change on evolution | +15% to the stat budget at each evolution, plus a role-flavored redistribution (for example, a Tank gains more Defense) | [APPROVED] | Stats change, but the main reward is new form and abilities. |
| Gameplay change per evolution | At least one new active skill or a new attack style, plus passive unlocks | [APPROVED] | Evolution is not just numbers. |
| Companion skill tree | Stage 2 opens the companion's skill tree (skills that serve its role); Stage 3 opens the advanced skill tree (the best skills for its category, type and orientation). Each species has its own tree; no shared tree. Starter: tree points come from Companion Level, 1 per level from 60 on | Trees [APPROVED]; point source and sizes [APPROVED] | Owner decision D6 and D7; matches "each companion has its own path." |

**Evolution change checklist (each evolution must pass)** [APPROVED]

1. Changes **at least four** of: body structure, size, head, limbs, wings, horns, natural armor, colors, aura, VFX, movement, attack style.
2. Includes **at least one silhouette change** (structure, limbs, wings, horns or size class).
3. Includes **at least one gameplay change** (new active skill, new attack style, or a passive unlock).
4. Keeps **two or three identity anchors** defined for the species (for example, eye shape, crest pattern, a glowing core) so the creature stays recognizable.
5. Passes the **silhouette test**: identifiable as a black silhouette at gameplay camera distance, and not confusable with any other species at any stage.

Reason: turns approved principles into a review step that art and design can fail or pass.

**Art production rule** [APPROVED]: shared technical rigs (for example, a "winged quadruped" skeleton) are allowed internally only if each species has its own proportions, its own animation set and passes the silhouette test. Reason: controls cost without making companions look alike (AI rule 6).

**Optional form choice** [APPROVED]: a fully evolved companion may appear in an earlier form for cosmetic or space reasons, without losing abilities. Reason: preserves earlier stages' value; it has real art and UI cost, so it is an open decision.

### 2.7 Taming

| Item | Tag |
|---|---|
| Creatures are found in the world and tamed; categories include tameable, rare, special-condition, level-gated and requirement-gated; players build a collection. | Owner's design document |
| Taming is part of exploration and gameplay, not direct purchase. | Owner's design document |
| The Tamer class gets a numeric taming and management advantage without overall dominance. | [APPROVED] (Tamer specializes in taming) |
| Success rates, requirements and formulas | Not decided; everything below is [APPROVED] |

**Progress-based taming (proposal)**

1. **Engage.** Some species require weakening (target below 50% HP); others require a non-combat ritual or a condition (time, weather, item, guardian defeated, quest stage).
2. **Attempt.** Each attempt uses a taming method (bait, ritual item, song, offering) and adds **taming progress** toward the species' requirement.
3. **Agitation.** Each attempt also adds agitation; a disliked method adds much more. At 100 agitation the creature flees or turns hostile.
4. **Success.** When progress reaches the requirement, the creature is tamed. Progress is visible as a bar.

**Starter formula**

```
progressPerAttempt = baseProgress(method)
                   × methodMatch          // 1.5 preferred, 1.0 neutral, 0.5 disliked
                   × levelFactor          // clamp(1 − 0.05 × (creatureLevel − playerLevel), 0.25, 1.2)
                   × tamerMult            // 1.3 for Tamer, 1.0 for others
                   × conditionMod         // 1.0 normally, up to 1.25 under a bonus condition
                   × random(0.85, 1.15)   // bounded randomness

agitationPerAttempt = 8 (preferred) | 12 (neutral) | 25 (disliked)
```

| Rarity tier | Progress required | Base progress, standard bait | Expected attempts, Tamer, preferred method | Expected attempts, non-Tamer, preferred method |
|---|---|---|---|---|
| T1 | 100 | 20 | 3 | 4 |
| T2 | 150 | 20 | 4 | 5 |
| T3 | 220 | 20 | 6 | 8 |
| T4 | 300 | 20 (rare bait 30) | 8 (rare bait 6) | 10 (rare bait 7) |
| T5 | 400 | rare bait 30 | 7 | 9 |

[APPROVED] Reason: always visible progress, rarity measured in effort and knowledge rather than luck, and the Tamer is about 30% faster but never the only one able to succeed. Level-gated creatures require player level ≥ creature level (Tamer: ≥ creature level − 5).

**Rules against abuse** [APPROVED]: all taming rolls happen on the server; progress belongs to one player per creature instance (with party sharing of the engagement, not the result); special-condition creatures respawn on timers with spawn locations varied to reduce camping by bots; every taming outcome is logged.

### 2.8 Combat

| Item | Tag |
|---|---|
| Character and companion fight together, each with a clear role. Covers solo, group, monsters, bosses, companion combat and PvP. | Owner's design document |
| Companions must not make class choice irrelevant; characters must not make companions useless. | Owner's design document |

**Combat model (proposal)**

| Item | Starter value | Tag | Reason |
|---|---|---|---|
| Targeting | Hybrid tab-target with free movement (soft lock plus click-target) | [APPROVED] | Readable in groups, tolerant of latency, easier to make server-authoritative than pure action combat. |
| Server tick | 20 Hz | [APPROVED] | Adequate for tab-target combat; affordable on CPU. |
| Global cooldown | 1.0 s | [APPROVED] | |
| Companion control | Stances (Aggressive, Defensive, Assist, Passive) + up to 2 companion skills on the hotbar + Tamer command skills | [APPROVED] | The player controls the companion's role without micromanaging. |
| Resources | Role-specific (for example, rage-like for Frontline, energy for Agile, mana for Arcane, command points for Tamer) | [APPROVED] | Adds class identity; names are placeholders. |

**Starter formulas** [APPROVED]

```
damage = basePower × scalingStat × RankMult
       × mitigation × critMult × elementMod × modeScalar

RankMult    = 1 + 0.08 × (skillLevel − 1)
mitigation  = K / (K + max(0, DEF − penetration)),  K = 50 + 10 × attackerLevel
critMult    = 1.5 on crit (crit chance capped at 50%)
elementMod  = 1.25 strong, 1.0 neutral, 0.8 weak
modeScalar  = 1.0 PvE; PvP: character 0.6, companion 0.5

healing     = basePower × scalingStat × RankMult × critMult × modeScalar
threat      = damage × 1.0; healing × 0.5 (split across enemies in combat);
              tank skills × 3.0
```

Reason: simple, tunable, and each term maps to one design lever; the separate PvP scalars let PvP be tuned without wrecking PvE.

**Primary stats and derived stats** [APPROVED]

| Primary | Main derived effect |
|---|---|
| Power | Physical attack |
| Agility | Crit chance, haste, evasion |
| Intellect | Magic attack |
| Vitality | HP, defense |
| Spirit | Resistance, resource regeneration, healing received |

Per-level HP growth (starter): Tank-role +18/level, melee damage +13, ranged and caster +10, Tamer +12. Base HP at Level 1: 100.

### 2.9 Equipment

| Item | Tag |
|---|---|
| Weapons, armor, helmets, gloves, boots, accessories, special pieces; class-dependent; affects stats. | Owner's design document |
| Rarity, upgrading, crafting and enhancement | Not decided; everything below is [APPROVED] |

| Proposal | Starter value | Reason |
|---|---|---|
| Slots | Main weapon, off-hand (class-dependent), helmet, chest armor, gloves, boots, 2 accessories, 1 special piece | Covers the listed categories. |
| Item rarity | 5 tiers, separate from companion rarity tiers (placeholder names) | Separate scales avoid confusing items with companions. |
| Item level | Items have a required Character Level and an item level for stat budget | Standard and easy to balance. |
| Enhancement | +0 to +10; 100% success to +5, then 80/70/60/50/40%; failure consumes materials but **never destroys or downgrades** | A gold and material sink without rage-quit moments. |
| Crafting | Introduced after the vertical slice: gathering from zones, recipes from exploration | Keeps exploration central and the slice small. |
| Class restriction | Weapon types by class family; armor weight by role | Supports "class-dependent." |

### 2.10 World, story and zones

| Item | Tag |
|---|---|
| World, story, zones, bosses and group content exist. | [APPROVED] |
| Three main race regions, plus cities, villages, forests, deserts, mountains, ice, volcanic, ruins, magical and dangerous zones, dungeons and boss spawns. | Owner's design document |
| Story names, kingdoms, bosses and lore | Not approved; all below is [APPROVED] |

**World structure (proposal)**

| Band | Levels | Content | Reason |
|---|---|---|---|
| Race starter regions (one per race) | 1 to 20 | Trainee path, first specialization, first tames, first dungeon | Each race has its own identity from the first minute. |
| Shared middle regions | 20 to 60 | Races meet; mixed biomes; first group content; sub-specialization trials at 60 | Group play across races. |
| High regions | 60 to 120 | Dangerous and magical zones, ruins, world bosses; Stage 2 companion content | Long-term goals. |
| Forbidden zones | 120 to 150 | Story secrets, T5 creatures, final evolutions, Sovereign trials, endgame bosses | Secrets revealed gradually, as the owner wants. |

**Zone template (every zone must define)** [APPROVED]: visual identity, level range, monster list, tameable species list (with conditions), quests, resources, challenges, secrets, connections (gates and portals at natural borders), and at least one lore fragment. Reason: implements the owner's per-zone requirements as a data checklist.

**Story delivery** [APPROVED]: lore fragments tied to ancient creatures, magic sources and forbidden zones; companion species entries in a collection codex reveal world history as species are tamed and evolved. Reason: ties the collection pillar to the gradual reveal of the story.

### 2.11 Dungeons and bosses

| Proposal | Starter value | Tag | Reason |
|---|---|---|---|
| Dungeon structure | 3 to 4 sections; normal and elite monsters; 1 to 2 mini-bosses; 1 main boss | Structure from owner's document; counts [APPROVED] | |
| Duration | 20 to 30 minutes | [APPROVED] | Fits a session. |
| Party size | 5 players (each with 1 companion) | [APPROVED] | Tank, healer, 2 damage, 1 flex (often Tamer). |
| Boss design | Unique design, readable telegraphs, 2 to 3 phases, at least one mechanic that each role must handle | Design from owner's document; specifics [APPROVED] | Every class is useful in groups. |
| Companion interaction | At least one mechanic per boss that companions handle (for example, a companion taunt window, an add that only companions can intercept) | [APPROVED] | Companions are never just extra damage. |
| Rewards | Gear, evolution materials, passive upgrade materials, and dungeon-only taming opportunities | [APPROVED] | Worthwhile rewards across all pillars. |
| World bosses | 20 to 40 players, scaling HP, open-world spawns in zone centers (not at zone borders) | [APPROVED] | Zone borders are server handoff points. |

### 2.12 Group content

| Proposal | Starter value | Tag | Reason |
|---|---|---|---|
| Party | Up to 5, cross-zone (stored in a service, not in a zone) | [APPROVED] | Parties survive zone transitions. |
| Guild | Up to 100 members; guild chat; guild roster; guild objectives after alpha | [APPROVED] | |
| Role complementarity | Tank protects, healer sustains, damage deals damage, Tamer adds tactical options | Owner's design document | |
| Events | Seasonal and world events that spawn special-condition creatures | [APPROVED] | Connects events to collection goals. |

### 2.13 Economy and PvP

Economy, trading and PvP are explicitly **not approved**. Everything here is [APPROVED].

| Proposal | Starter value | Reason |
|---|---|---|
| Currency | One soft currency ("gold", placeholder) at the slice; a second, bound currency for dungeon rewards after alpha | Keep the economy simple until it is measured. |
| Faucets | Monster drops, quests, selling to vendors | Standard. |
| Sinks | Repairs, enhancement fees, respec, taming bait, evolution trial fees, market tax (5%) | Every faucet needs a sink. |
| Target ratio | Gold created ÷ gold destroyed between 1.0 and 1.1 per week, measured by telemetry | Controls inflation. |
| Companions | **Account-bound; not tradeable** | Taming is exploration, not purchase; tradeable rare companions are the top botting target. |
| Items | Tradeable unless bound; player market after alpha | |
| Transactions | Every currency and item change is a ledger entry with a reason code; every item instance has a unique ID | Detects duplication and fraud. |
| Monetization | Undecided. Hard rule recommended: never sell companions, taming success, evolution materials or power | Protects the core promise. |
| PvP timing | Not in the vertical slice; first PvP after alpha | Hardest mode to balance; PvE first. |
| PvP modes (later) | Duels, 3v3 arena with normalized gear, opt-in open-world flagging | Controlled environments first. |
| PvP rules | PvP scalars (see 2.8), diminishing returns on crowd control (100% → 50% → 25% → immune for 15 s) | Companions and CC stay fair in PvP. |

### 2.14 Balance rules and the balance audit

| Rule | Tag |
|---|---|
| 1. No race better than all others. | Owner's balance philosophy |
| 2. No class dominates every role. | Owner's balance philosophy |
| 3. Rare is not always best. | Owner's balance philosophy |
| 4. Companions have strengths and weaknesses. | Owner's balance philosophy |
| 5. Every class is useful in groups. | Owner's balance philosophy |
| 6. Passives cannot make a companion limitlessly strong. | Owner's balance philosophy |
| 7. Evolutions add abilities without erasing earlier stages' value. | Owner's balance philosophy |
| 8. PvE and PvP balanced as much as possible. | Owner's balance philosophy |

**Automated balance audit (proposal)** [APPROVED]

A tool (`tools/Elth.BalanceAudit`) runs on every change to `data/` in CI. It simulates each race × class × representative companion pair at level brackets 10, 20, 40 and 60 against five benchmarks:

| Benchmark | Measures |
|---|---|
| Single-target dummy (3 min) | Sustained damage |
| Group pull (5 targets) | Area damage and survivability |
| Boss pattern (scripted) | Damage under mechanics, mitigation |
| Healing check | Healing throughput and efficiency |
| 1v1 mirror (PvP scalars) | PvP viability |

Failure conditions: any race's role-weighted score outside ±5% of the mean for its bracket; any companion species outside ±5% of its role budget; any skill's marginal value per SP outside ±10%; any passive stacking above the global cap. Reason: turns the balance philosophy into a build check; human playtests and later telemetry handle what simulation cannot.

---

## 3. Companion template (fully filled example)

> **All names below are placeholders and are not approved.** The species is an illustration of the template, not a final companion.

| # | Identity field | Value |
|---|---|---|
| 1 | **Name** | `PLACEHOLDER_DRAGON_01` (working label only: "Ember Wyrm line"). Stage names: `PLACEHOLDER_DRAGON_01_S1`, `_S2`, `_S3`. |
| 2 | **Rarity tier** | T3 (suggested display name "Rare", placeholder). Spawns only in volcanic zones during an ash-storm weather condition. |
| 3 | **Type** | Dragon (category). Element: Fire. |
| 4 | **Base form** | A small, wingless, lizard-like drakeling that walks on four legs, with a glowing ember core visible through cracks in its chest, short blunt horns and a long whip tail. |
| 5 | **Size** | Stage 1: small (about knee height to a human character). Stage 2: medium (about shoulder height). Stage 3: large (about twice character height; does not block camera, uses a compact combat footprint). |
| 6 | **Combat role** | Damage Dealer (area damage over time). One role only; it does not tank or heal. |
| 7 | **Stats** (Companion Level 1, Stage 1; budget 100) | HP 18, Attack/Magic 40, Defense 12, Resistance 12, Speed 18. Growth +6% of Level 1 values per Companion Level. +15% budget at each evolution, redistributed toward Attack/Magic and Resistance. |
| 8 | **Active skills** | (a) *PLACEHOLDER_SKILL_Ember_Spit*, Stage 1: ranged fire bolt that leaves a burning patch for 4 s. (b) *PLACEHOLDER_SKILL_Tail_Lash*, Stage 1: short cone that knocks enemies back slightly. (c) Companion Level 20: *PLACEHOLDER_SKILL_Heat_Haze*, a brief self-evasion buff that rewards repositioning. (d) Companion Level 40: *PLACEHOLDER_SKILL_Molten_Pool*, a large burning area that grows when enemies stand in it. |
| 9 | **Passive skills** (species pool) | A: *Kindled Core*, fire damage +3% per passive rank (cap +15%). B: *Spreading Flame*, burns spread to one nearby enemy (internal cooldown 8 s). C: *Ashen Hide*, fire resistance +4% per rank and 5% reduced damage from burning sources. |
| 10 | **Evolution stages** | Stage 1 (base) → Stage 2 (1st evolution: species materials "volcanic shards" ×10, evolution trial "survive the lava vent", Companion Level 60) → Stage 3 (2nd evolution: "heart of the caldera" ×1 plus shards ×30, trial "defeat the ember guardian with your companion dealing at least 40% of damage", Companion Level 120). |
| 11 | **Look of each stage** | **Stage 1:** wingless drakeling, four legs, ember core in chest cracks, blunt horns, matte charcoal scales with orange seams. **Stage 2:** grows membranous wings (glides, does not yet fly), horns sweep back into a crest, shoulder plates of cooled-lava armor, the core now glows through the throat, stance becomes semi-upright. **Stage 3:** large winged dragon with a fully flying idle and an aerial strafing attack; crest becomes a crown of molten spikes; armor plates crack and glow in a rhythm matching its heartbeat; heat-shimmer aura and falling ash VFX. Identity anchors across all stages: the ember core, the orange seam pattern and the whip tail. |
| 12 | **Skills unlocked** | Stage 2 (Companion Level 60): new active *PLACEHOLDER_SKILL_Wing_Gust* (pushes enemies out of its burning patches into a line) passive A in slot 1, the extra slot 2 (choose B or C), and its skill tree. Stage 3 (Companion Level 120): new active *PLACEHOLDER_SKILL_Firestorm_Dive* (aerial strafing run, its signature) and its advanced skill tree. All earlier skills are kept and stay upgradeable. |
| 13 | **Combat style** | Zone denial through burning ground. Stage 1 fights from short range on foot; Stage 2 adds wing-assisted repositioning; Stage 3 attacks from the air with strafing runs. Rewards owners who pull enemies into its fire patches. |
| 14 | **Strengths** | Excellent against groups that stand still; strong sustained area damage; good synergy with Frontline tanks that hold enemies in one place; Stage 3 aerial attacks ignore some ground hazards. |
| 15 | **Weaknesses** | Low HP and Defense; weak against fire-resistant and fast-moving enemies; burns are delayed damage, so it is poor at finishing a target quickly; its damage depends on enemies staying in place, so it struggles against kiting enemies and in PvP. |

**Evolution change checklist for this example:** Stage 1 → 2 changes body structure (wings), head (crest), natural armor, movement (glide), and adds a new skill: passes. Stage 2 → 3 changes size, movement (flight), attack style (aerial), aura and VFX, and adds a signature skill: passes.

---

## 4. Technical recommendations

> Versions were checked in December 2026. Godot 4.7 is the current stable branch with 4.8 in beta; LiteNetLib 2.1.4 is the current NuGet release. Confirm versions again at project start.

### 4.1 Engine (client)

| | Primary: **Godot 4.x stable (.NET / C# build)** | Alternative: **Unity 6 (LTS)** |
|---|---|---|
| Tag | [APPROVED] | [APPROVED] |
| One-line reason | Free and open source (MIT), no royalties, text-based scene files that coding agents can read and diff, C# shares code with the server. | The most mature 3D toolset and the largest asset marketplace, which matters if art will be bought rather than made. |
| Strengths | No license risk; lightweight; fast iteration; easy for agents | 3D rendering maturity; huge asset store; many MMO-adjacent tutorials and middleware |
| Weaknesses | Smaller 3D asset ecosystem; fewer high-end 3D features; C# web export is limited (desktop first) | License and pricing changes are a business risk; scene files are harder for agents to diff; heavier editor |
| Switching cost | Bounded, because all game rules live in `shared/` and `server/`, not in the engine | Same |

### 4.2 Server and networking architecture

| | Primary: **Custom authoritative .NET zone servers + LiteNetLib (UDP)** | Alternative: **Nakama (accounts, social, chat, matchmaking) + custom realtime zone server** |
|---|---|---|
| Tag | [APPROVED] | [APPROVED] |
| One-line reason | Full control, shares the C# library with the client, cheap to run, and the right shape for a persistent world. | Saves building accounts, friends, chat and groups, while keeping combat in our own server. |
| Strengths | One language end to end; deterministic shared formulas; fine-grained control of tick and interest management | Mature open-source meta-services; faster to a working login and social layer |
| Weaknesses | More to build (auth, chat, presence); needs discipline in architecture | Another runtime (Go, with Lua or TypeScript modules) to operate; two sources of truth to keep consistent |

**Primary architecture (proposal)**

```
                ┌──────────────┐
  Client ──HTTPS──▶  Auth service │  (ASP.NET Core minimal API, issues JWT)
     │          └──────┬───────┘
     │                 │ PostgreSQL (accounts, characters)
     │ UDP (LiteNetLib, JWT handshake)
     ▼
┌──────────────────┐   ┌──────────────────┐
│ Zone server A    │   │ Zone server B    │  (headless .NET, one process per zone or zone group,
│ 20 Hz tick       │   │ 20 Hz tick       │   authoritative simulation, interest management)
└────────┬─────────┘   └────────┬─────────┘
         │   Redis/Valkey (presence, party, cross-zone chat pub/sub, handoff tickets)
         └───────────────┬──────┘
                         ▼
                   PostgreSQL (persistent state, write-behind from zones, ledger)
```

Rules: the client sends **intent** only (move input, "use skill X on target Y", "attempt tame with method Z"); the server computes all results. Zone handoff uses a signed ticket through Redis; the destination zone loads the character from PostgreSQL. Parties and chat live outside zones. Interest management sends each client only entities within its area of interest. Target for the slice: 100 concurrent players per zone process.

### 4.3 Database

| | Primary: **PostgreSQL (current major) + Redis/Valkey for ephemeral state** | Alternative: **MongoDB + Redis/Valkey** |
|---|---|---|
| Tag | [APPROVED] | [APPROVED] |
| One-line reason | Transactions and relational integrity are essential for inventory, trades and the currency ledger; JSONB covers flexible fields. | A flexible document model maps naturally to characters with nested data. |
| Strengths | ACID transactions; strong constraints prevent duplication bugs; mature tooling; easy local setup | Fast schema iteration; natural nested documents |
| Weaknesses | Schema migrations needed; must design write-behind carefully | Multi-document transactions are weaker in practice; duplication bugs are easier to create; economy auditing is harder |

Static content (races, classes, skills, species, items, zones) does **not** live in the database; it lives in versioned data files in `data/` and is loaded at startup. [APPROVED] Reason: content is reviewed like code and identical on client and server.

### 4.4 Hosting

| | Primary: **Hetzner (cloud VMs for dev and alpha, dedicated servers later) with Docker Compose** | Alternative: **AWS (EC2 + RDS for PostgreSQL + ElastiCache)** |
|---|---|---|
| Tag | [APPROVED] | [APPROVED] |
| One-line reason | Very low cost per CPU for long-running game processes, simple operations for a small team. | Managed services and global regions with less operational work, at higher cost. |
| Strengths | Cheap; predictable pricing; enough for prototype to alpha | Managed database backups and failover; many regions; autoscaling |
| Weaknesses | Fewer regions; more self-managed operations (backups, monitoring) | Expensive for always-on game servers; egress costs; more complex billing |

### 4.5 Anti-cheat basics

| | Primary: **Server authority + validation + audit (built in from M1)** | Alternative (add-on at alpha+): **A commercial client-side anti-cheat such as Easy Anti-Cheat** |
|---|---|---|
| Tag | [APPROVED] | [APPROVED] |
| One-line reason | Most MMO cheats (speed, damage, item duplication) are defeated by never trusting the client. | Adds detection of memory editing and injected bots that server checks cannot see. |
| Contents | Intent-only protocol; server-side randomness; movement speed and teleport checks with tolerance; cooldown and range validation; per-message rate limits; unique item IDs; currency ledger with reason codes; anomaly reports (gold per hour, tames per hour) | Client integrity checks; kernel or user-mode protection; ban tooling |
| Weaknesses | Cannot see client-side automation (bots that play legitimately) | Integration effort; must verify engine support (especially for Godot); not a replacement for server authority |

---

## 5. Data model

> Tag for the whole section: [APPROVED]. Reason: it implements the approved separation of the six progression values directly in storage, and separates static content definitions from dynamic player state.

### 5.1 Static content definitions (data files in `data/`, schema-validated, loaded by client and server)

| Entity | Key fields | Relationships |
|---|---|---|
| **RarityTier** | `id` (T1–T5), `displayNamePlaceholder`, `spawnWeight`, `conditionComplexity`, `uniqueMechanicSlots`, `tamingProgressRequired` | Referenced by CompanionSpecies |
| **Race** | `id`, `namePlaceholder`, `baseStats{power, agility, intellect, vitality, spirit}`, `racialTraitSkillId`, `startingZoneId`, `trainingClassId` | Has many Class; has one starting Zone |
| **Class** | `id`, `raceId`, `namePlaceholder`, `tier` (Trainee, Specialization, SubSpecialization, Sovereign), `parentClassId`, `role[]`, `unlock{level, jp}`, `weaponTypes[]`, `armorWeight`, `resourceType`, `budgetSplit{character, companion}`, `isTamer` | Belongs to Race; self-reference for specialization tree; has many Skill |
| **Skill** | `id`, `ownerType` (Character, Companion), `ownerRef` (classId or speciesId), `tier`, `job`, `unlock{characterLevel? , companionLevel? , evolutionStage?}`, `targeting`, `range`, `castTime`, `cooldown`, `resourceCost`, `basePower`, `scalingStat`, `element`, `effects[]`, `maxSkillLevel`, `pvpScalar` | Belongs to Class or CompanionSpecies; has many SkillLevel |
| **SkillLevel** | `skillId`, `skillLevel` (1–10), `spCost`, `requiredCharacterLevel`, `rankMult`, `milestoneEffect?` | Belongs to Skill |
| **CompanionSpecies** | `id`, `namePlaceholder`, `category`, `element`, `rarityTierId`, `combatRole`, `baseStats` (budget 100), `growthPerLevel`, `identityAnchors[]`, `tamingRules{conditions[], preferredMethods[], dislikedMethods[], minPlayerLevel}`, `strengths[]`, `weaknesses[]`, `combatStyle` | Has many EvolutionStage, Skill, Passive, PassiveSlot; references RarityTier |
| **EvolutionStage** | `speciesId`, `stageIndex` (1–3), `levelMin`, `levelCap`, `skillTreeId?`, `size`, `visualRef` (model, rig, VFX), `lookDescription`, `statModifier`, `requirement{materials[], trialId, minCompanionLevel?}`, `skillsUnlocked[]`, `passivesUnlocked[]`, `slotsUnlocked[]`, `changeChecklist{categories[], silhouetteChange, gameplayChange}` | Belongs to CompanionSpecies |
| **Passive** | `id`, `speciesId`, `poolKey` (A, B, C), `effect`, `statCapPerRank`, `maxRank` (5), `internalCooldown?`, `upgradeMaterials[]` | Belongs to CompanionSpecies |
| **PassiveSlot** | `speciesId`, `slotIndex` (1, 2), `unlockedAtStage`, `allowedPassives[]` | Belongs to CompanionSpecies |
| **Item** | `id`, `namePlaceholder`, `slot`, `itemRarity`, `itemLevel`, `requiredLevel`, `classRestrictions[]`, `stats{}`, `bindRule`, `stackSize`, `enhanceable` | Referenced by ItemInstance |
| **Zone** | `id`, `namePlaceholder`, `regionRaceId?`, `levelRange`, `biome`, `visualIdentity`, `monsterSpawns[]`, `tameableSpawns[]`, `questIds[]`, `resources[]`, `secrets[]`, `connections[]` | Has many MonsterSpawn, TameableSpawn, Quest; may have Dungeon |
| **Monster** | `id`, `level`, `rank` (normal, elite, miniboss, boss), `stats`, `skills[]`, `lootTableId` | Referenced by spawns and Dungeon |
| **TameableSpawn** | `zoneId`, `speciesId`, `levelRange`, `conditions[]`, `respawnSeconds`, `spawnPoints[]` | Belongs to Zone; references CompanionSpecies |
| **Dungeon** | `id`, `zoneId`, `levelRange`, `partySize`, `sections[]`, `bossIds[]`, `rewardTableId` | Belongs to Zone |
| **Boss** | `id`, `phases[]`, `mechanics[]`, `roleChecks[]`, `companionMechanic`, `lootTableId` | Belongs to Dungeon or World |
| **Quest** | `id`, `zoneId`, `type` (story, class, trial, side), `rewards{xp, jp, gold, items}` | JP is granted here, never from generic kills |

### 5.2 Dynamic player state (PostgreSQL)

| Table | Key columns | Notes |
|---|---|---|
| `account` | `id`, `email_hash`, `created_at`, `status` | Auth service owns it |
| `character` | `id`, `account_id`, `name`, `race_id`, `class_id`, **`character_level`**, `character_xp`, **`jp`**, **`unspent_skill_points`**, `zone_id`, `position`, `gold`, `created_at` | Three of the six progression values live here, as separate columns |
| `character_skill` | `character_id`, `skill_id`, **`skill_level`** | Skill Level per skill, separate |
| `companion` | `id`, `account_id`, `owner_character_id`, `species_id`, `nickname`, **`companion_level`**, `companion_xp`, `banked_xp`, **`evolution_stage`**, `state` (roster, loadout, summoned), `tamed_at`, `tamed_zone_id` | Companion Level and Evolution Stage are separate columns; no column derives one from the other |
| `companion_skill` | `companion_id`, `skill_id`, `skill_level` | Companion skill levels |
| `companion_passive_slot` | `companion_id`, `slot_index`, `passive_id?`, `passive_rank`, `unlocked` | Slot 2 unlock is checked against `evolution_stage` |
| `item_instance` | `uid` (UUID), `item_id`, `owner_character_id`, `location` (bag, equipped, bank, mail), `slot_index`, `enhancement`, `bound`, `created_reason`, `created_at` | Unique ID detects duplication |
| `currency_ledger` | `id`, `character_id`, `delta`, `balance_after`, `reason_code`, `ref_id`, `created_at` | Every gold change |
| `taming_log` | `id`, `character_id`, `species_id`, `spawn_id`, `attempts`, `result`, `created_at` | Audit and tuning |
| `guild`, `guild_member` | `guild_id`, `name`, `leader_id`; `guild_id`, `character_id`, `rank` | |
| `quest_progress` | `character_id`, `quest_id`, `state`, `progress_json` | |
| `audit_event` | `id`, `type`, `actor_id`, `payload_json`, `created_at` | Security and anomaly review |

Ephemeral (Redis/Valkey): sessions, presence, party membership, zone handoff tickets, chat pub/sub.

### 5.3 Relationship overview

```
Race 1──* Class 1──* Skill 1──* SkillLevel
Class *──1 Class (parent specialization)
CompanionSpecies 1──* EvolutionStage
CompanionSpecies 1──* Passive
CompanionSpecies 1──* PassiveSlot
CompanionSpecies 1──* Skill (ownerType = Companion)
CompanionSpecies *──1 RarityTier
Zone 1──* TameableSpawn *──1 CompanionSpecies
Zone 1──* Dungeon 1──* Boss

Account 1──* Character 1──* CharacterSkill
Account 1──* Companion (owned by one Character at a time) 1──* CompanionPassiveSlot
Character 1──* ItemInstance, CurrencyLedger, TamingLog, QuestProgress
```

---

## 6. Repository structure

[APPROVED] Reason: a single monorepo keeps client, server, shared rules and data in step, and lets CI validate data and balance on every change.

```
elth/
├── CLAUDE.md                     # Project rules for coding sessions (section 10)
├── README.md
├── docs/
│   ├── ELTH_DESIGN.md            # This document
│   ├── ELTH_DEBATE.md            # Debate transcript
│   ├── decisions/                # One file per owner decision (ADR style): 0001-engine.md, ...
│   └── art/                      # Evolution checklists, silhouette sheets, style guides
├── shared/
│   ├── Elth.Shared/              # C# class library, no engine references
│   │   ├── Definitions/          # C# types mirroring data schemas
│   │   ├── Formulas/             # XP, damage, mitigation, taming, rank cost, etc.
│   │   ├── Rules/                # Progression, evolution, passive slot rules
│   │   └── Net/                  # Message definitions and serialization
│   └── Elth.Shared.Tests/
├── server/
│   ├── Elth.Auth/                # HTTP auth service (ASP.NET Core)
│   ├── Elth.Zone/                # Headless authoritative zone server
│   │   ├── Simulation/           # Tick loop, entities, combat, AI, taming
│   │   ├── Networking/           # LiteNetLib transport, interest management
│   │   └── Persistence/          # Write-behind to PostgreSQL
│   ├── Elth.Persistence/         # Repositories, migrations runner
│   └── Elth.Server.Tests/
├── client/
│   ├── project.godot
│   ├── scenes/                   # World, UI, characters, companions
│   ├── scripts/                  # Presentation only: input, rendering, UI, prediction
│   ├── assets/                   # Models, textures, animations, audio, VFX
│   └── addons/
├── data/
│   ├── schemas/                  # JSON Schema for every definition type
│   ├── races/
│   ├── classes/
│   ├── skills/
│   ├── companions/
│   │   ├── species/
│   │   ├── evolution/
│   │   └── passives/
│   ├── items/
│   ├── zones/
│   ├── monsters/
│   ├── dungeons/
│   ├── quests/
│   └── balance/                  # Global constants: caps, curves, scalars
├── tools/
│   ├── Elth.DataValidator/       # Validates data/ against schemas and cross-references
│   ├── Elth.BalanceAudit/        # Simulation benchmarks and budget checks
│   └── Elth.LoadBot/             # Headless bot clients for load testing
├── infra/
│   ├── docker-compose.yml        # PostgreSQL, Redis/Valkey, auth, zone
│   ├── migrations/               # SQL migrations
│   └── deploy/
└── .github/workflows/
    └── ci.yml                    # build, test, validate data, balance audit
```

---

## 7. Roadmap

All milestones are [APPROVED]. Reason: each milestone proves one risk before the next one adds content.

| Milestone | Goal | Done when |
|---|---|---|
| **M0 Foundations** | Repository, CI, data schemas, shared library skeleton | The monorepo builds in CI; `data/` is validated against schemas in CI; `Elth.Shared` contains the XP, rank cost and damage formulas with unit tests passing; `docs/decisions/` exists. |
| **M1 Movement prototype** | Client connects to server; players move together in one zone | 20 headless bot clients and 2 real clients move in one zone at 20 Hz with no desync visible over 10 minutes; login through the auth service with JWT; characters persist position across restarts; server rejects speed-hack input in a test. |
| **M2 Combat prototype** | Server-authoritative combat with Trainee skills | One Trainee kit (3 skills) works against one monster type; all damage is computed on the server; Skill Points are granted on level-up and spent on skill levels; the six progression values exist as separate fields; first balance audit run in CI. |
| **M3 Companion prototype** | One companion summoned, follows, fights and levels separately | One species at Stage 1 is summoned, uses stances and 2 skills, gains Companion XP independently of Character XP; swap cooldown and settling period work; server tests confirm Companion Level and Evolution Stage are independent. |
| **M4 Taming and evolution prototype** | Tame a creature; evolve it with a visible transformation and a passive unlock | Progress-based taming works with a visible bar, agitation and flee; one species evolves from Stage 1 to Stage 2 via the evolution requirement, with a new model passing the change checklist, a new skill, and passive A unlocked in slot 1. |
| **M5 Vertical slice** | Prove the game is fun | One race (Race A), Trainee plus two of the three specializations, first specialization at Level 10 + JP 10, one zone (levels 1 to 15), one dungeon with a 2-phase boss for a party of 5, six species with full 3-stage lines across at least four roles, Stage 3 extra passive slot working, party play, 100 concurrent bots in the zone; external playtest with at least 10 players completing a survey. |
| **M6 Alpha** | All races, broader content, closed test | All three races with all three specializations each (Levels 1 to 60); three starter zones plus one shared zone; three dungeons; at least 15 species; guilds; basic economy with ledger and sinks; balance audit passing across races at brackets 10 and 20; closed alpha with 200 concurrent players across 2 zone servers. |

---

## 8. Task backlog (first 30 tasks)

Every task is small and ordered so a coding agent can execute it alone. All tasks are [APPROVED] as a plan; none of them writes final names. Each task ends with tests passing and a commit.

| # | Task | Output | Done when |
|---|---|---|---|
| 1 | Create the monorepo skeleton exactly as in section 6, with empty folders kept by `.gitkeep` files, a root `README.md`, and `.gitignore` for .NET and Godot. | Folder tree | Tree matches section 6. |
| 2 | Create `Elth.sln` with the projects `Elth.Shared`, `Elth.Shared.Tests`, `Elth.Auth`, `Elth.Zone`, `Elth.Persistence`, `Elth.Server.Tests`, `Elth.DataValidator`, `Elth.BalanceAudit`, `Elth.LoadBot`. Target the .NET version supported by the chosen Godot release for `Elth.Shared`, and the current .NET LTS for server and tools. | Solution | `dotnet build` succeeds. |
| 3 | Add a CI workflow that restores, builds and runs all tests on push and pull request. | `.github/workflows/ci.yml` | CI green on an empty test. |
| 4 | Write JSON Schemas for `RarityTier`, `Race`, `Class`, `Skill`, `SkillLevel` in `data/schemas/`. | Schemas | Schemas validate an example file each. |
| 5 | Write JSON Schemas for `CompanionSpecies`, `EvolutionStage`, `Passive`, `PassiveSlot`, including the evolution change checklist fields. | Schemas | Schema rejects a stage that lacks `silhouetteChange` or `gameplayChange`. |
| 6 | Write JSON Schemas for `Item`, `Zone`, `Monster`, `TameableSpawn`, `Dungeon`, `Boss`, `Quest`, and `data/balance/constants.json`. | Schemas | Each validates one example. |
| 7 | Build `Elth.DataValidator`: validates every file in `data/` against its schema and checks cross-references (every `raceId`, `skillId`, `speciesId` exists). Add it to CI. | Tool + CI step | CI fails on a broken reference in a test fixture. |
| 8 | Add placeholder data: Race A, one Trainee class, three Trainee skills with skill levels 1 to 10, using only `PLACEHOLDER_` names. | Data files | Validator passes. |
| 9 | Implement C# definition types in `Elth.Shared/Definitions` and a loader that reads `data/` into an immutable registry. | Code + tests | Loader test loads the placeholder data. |
| 10 | Implement `Formulas.XpToNext(level)` and the level-up function, granting **2 Skill Points per level up to Level 60** and none after Level 60 (pending the cap decision). | Code + tests | Tests assert 118 total SP from Level 1 to 60 and the approved per-level rule. |
| 11 | Implement skill rank rules: cost per rank, rank caps by Character Level, `RankMult`. | Code + tests | Tests cover costs, caps and the 14 SP max cost. |
| 12 | Implement the first specialization gate: Level ≥ 10 **and** JP ≥ 10. | Code + tests | Tests prove that either requirement alone fails. |
| 13 | Implement the damage, mitigation, crit, element and mode-scalar formulas. | Code + tests | Table-driven tests match hand-calculated values. |
| 14 | Implement the companion rules: Companion Level growth with stage caps (60 and 120) and banked XP at the cap, evolution requirement check, evolution that never changes Companion Level, and leveling that never changes Evolution Stage. | Code + tests | Property tests prove the two values never change each other. |
| 15 | Implement passive slot rules: slot 1 (passive A) and the extra slot 2 (choice of B or C) unlock with Stage 2; Stage 3 raises the passive rank cap; per-passive and global caps; passive ranks 1 to 5. | Code + tests | Tests cover locked slots, the extra slot and the caps. |
| 16 | Implement the taming formula (progress, agitation, Tamer multiplier, level factor) with an injectable random source. | Code + tests | Seeded tests reproduce the expected attempt table in section 2.7 within ±1 attempt. |
| 17 | Create `infra/docker-compose.yml` with PostgreSQL and Redis/Valkey, and the first SQL migration for `account`, `character`, `character_skill`. The six progression values must be separate columns. | Infra + migration | `docker compose up` works; migration applies. |
| 18 | Add migrations for `companion`, `companion_skill`, `companion_passive_slot`, `item_instance`, `currency_ledger`, `taming_log`, `audit_event`. | Migrations | Migrations apply cleanly from scratch. |
| 19 | Implement `Elth.Auth`: register and login endpoints, password hashing, JWT issue, rate limiting. | Service + tests | Integration test registers, logs in and validates a token. |
| 20 | Implement `Elth.Persistence` repositories for `character` and `character_skill`, with transactional save. | Code + tests | Round-trip tests against the Docker database. |
| 21 | Define the network protocol in `Elth.Shared/Net`: handshake, move input, entity snapshot, skill intent, result events. Client messages carry intent only. | Code + tests | Serialization round-trip tests pass. |
| 22 | Implement the `Elth.Zone` tick loop at 20 Hz with LiteNetLib, JWT handshake and player spawn from the database. | Server | One client connects and receives snapshots. |
| 23 | Implement server-side movement validation (max speed, teleport detection) and interest management by grid cells. | Code + tests | A test client sending speed-hack input is corrected and logged. |
| 24 | Implement `Elth.LoadBot`: headless clients that log in, move randomly and report latency. | Tool | 20 bots run for 10 minutes against one zone. |
| 25 | Create the Godot project in `client/` with the .NET build, referencing `Elth.Shared`. Add a login screen that calls the auth service. | Client | Login succeeds against the local stack. |
| 26 | Client: connect to the zone, render the local player and other players as capsules, client-side prediction and reconciliation for movement. | Client | Two clients see each other move smoothly. **M1 done.** |
| 27 | Server: implement skill intent handling (cooldown, range, resource checks) using the shared formulas; one monster type with simple AI and server-side damage. | Server + tests | A scripted test kills the monster with server-computed damage. |
| 28 | Server: grant Character XP on kills, level up, grant Skill Points; handle "spend Skill Point" intent with validation. | Server + tests | Tests confirm SP are granted and spent correctly and persisted. |
| 29 | Client: hotbar for three Trainee skills, target selection, HP bars, floating damage numbers from server events, and a persistent "unspent Skill Points" indicator. | Client | A player levels up and spends a point in the UI. |
| 30 | Build the first version of `Elth.BalanceAudit`: single-target dummy benchmark for the Trainee kit at Level 10, writing a report and failing CI when a skill's marginal value per SP is outside ±10%. | Tool + CI step | CI runs the audit and produces a report. **M2 done** once the six separate progression fields are confirmed in code review. |

After task 30, the next backlog block covers M3: companion summoning, stances, companion XP, swap cooldown and settling period, followed by M4 taming and evolution.

---

## 9. Open decisions

Every item below needs the owner's approval. Each has a recommended option.

| # | Decision | Options | Recommended | Reason |
|---|---|---|---|---|
| 1 | Race names and lore | Owner writes / Team proposes three directions for review | Team proposes three lore directions using the stat directions in 2.1, owner names them | Identity drives art, zones and classes. |
| 2 | Class names and distribution per race | **3 specializations, each with 2 sub-specializations (decided)**; open: names, and whether the Tamer is a sub-specialization under Hunter or its own specialization | Tamer as a sub-specialization under Hunter | Keeps 3 × 2 = 6 roles per race. |
| 3 | Level cap | Decided: at least 150 (D4). Open: exact cap | **150 at launch** | Sovereign is the endgame goal; higher caps later. |
| 4 | Does Level 1 grant Skill Points? | **No (118 total)** / Yes (120 total) | No | "2 per level" most naturally means per level gained. |
| 5 | Skill Points after Level 60 (if the cap rises later) | **None; another system** / Continue 2 per level | None, keeping the approved rule intact | The approved rule ends at Level 60. |
| 6 | How JP is earned and used after the first specialization | **Class quests and trials; JP 50 needed at Level 60 for the sub-specialization (decided); also spent on class unlocks** / JP stops after first spec / JP from all activity | Class quests and trials | Gives JP lasting purpose without becoming a second XP. |
| 7 | Specialization stages | Decided: specialization at 10, sub-specialization at 60 + JP 50, Sovereign at 150 (D2 to D4). Open: Sovereign extra requirement | **Level 150 + a Sovereign trial, no extra JP** | A trial makes Sovereign feel earned without another currency gate. |
| 8 | Skill Point respec | **Free before first spec, gold cost after** / Never / Always free | Free before first spec, gold cost after | Allows mistakes without trivializing choices. |
| 9 | Companion rarity names and order | **Five tiers (T1 to T5)** / Four tiers / Three tiers | Five tiers, names chosen by owner | Room for gradation of obtainability. |
| 10 | Final companion list and categories | Owner approves species one by one | Approve 6 for the vertical slice first | Keeps art scope controlled. |
| 11 | Companion Level cap | Decided: 60 (Stage 1), 120 (Stage 2) (D5 to D7). Open: final cap in Stage 3 | **150** | Matches the Sovereign level. |
| 12 | Evolution requirements | Decided: Companion Level 60 and 120. Open: anything more | **Plus materials and a species trial** | Each evolution becomes an exploration goal. |
| 13 | What banked XP does on evolution | **Applied at once up to the new cap** / Converted into another reward | Applied at once | Simple and matches "XP keeps accumulating". |
| 14 | Meaning of "2nd evolution" for the extra passive slot | **Evolution into Stage 2 (Level 60)** / Evolution into Stage 3 (Level 120) | Stage 2 | Follows the owner's 2026-12-06 wording ("second evolution" = the second form). Confirm. |
| 15 | Number of evolution stages per species | **3 standard** / Variable per species (2 to 4) | 3 standard | Predictable art budget; exceptions later. |
| 16 | Optional "form choice" (show an earlier form) | Yes / **Not at launch** | Not at launch | Valuable but costly; revisit after alpha. |
| 17 | Taming conditions and success formula | **Progress-based (2.7)** / Flat chance | Progress-based | Rare without frustration. |
| 18 | Number of companion slots | **Roster 20 (Tamer 30), loadout 3 (Tamer 4)** / Other | As recommended | Collection room plus Tamer management edge. |
| 19 | Companions summoned in battle | **1 for everyone** / 2 for the Tamer sub-specialization / More | 1 for everyone | Prevents Tamer dominance and swarm combat. |
| 20 | Tamer budget split | **50/50 vs 70/30 for others** / Other | 50/50 | Strength in management, equal total. |
| 21 | Are companions tradeable? | **No, account-bound** / Tradeable | Account-bound | Taming is exploration, not purchase. |
| 22 | Gear rarity, enhancement and crafting | **As in 2.9** / Other | As in 2.9 | Sink without item destruction. |
| 23 | PvP scope and timing | **After alpha: duels, 3v3, opt-in open world** / At launch, full open-world PvP | After alpha | PvE first; PvP is hardest to balance. |
| 24 | Economy and trading | **One soft currency at slice; market after alpha** / Full market early | As recommended | Measure before expanding. |
| 25 | Monetization model | Buy-to-play / Subscription / Free-to-play cosmetics only / Other | Owner decides; **hard rule: never sell companions, taming, evolution materials or power** | Protects the core promise. |
| 26 | Story, kingdoms and bosses | Owner writes / Team proposes | Team proposes outlines for owner approval | |
| 27 | Rewards and events | **Events spawn special-condition creatures** / Other | As recommended | Links events to collection. |
| 28 | Combat targeting model | **Hybrid tab-target** / Full action combat | Hybrid tab-target | Group readability and server authority. |
| 29 | Party size | 4 / **5** / 6 | 5 | Tank, healer, 2 damage, 1 flex. |
| 30 | Engine | **Godot 4 (C#)** / Unity 6 | Godot 4 (C#) | Free, agent-friendly, shares C# with server. |
| 31 | Server architecture | **Custom .NET zone servers + LiteNetLib** / Nakama + custom zone | Custom .NET | Full control, one language. |
| 32 | Database | **PostgreSQL + Redis/Valkey** / MongoDB + Redis/Valkey | PostgreSQL | Transactions protect the economy. |
| 33 | Hosting | **Hetzner + Docker Compose** / AWS | Hetzner | Low cost for prototype to alpha. |
| 34 | Client-side anti-cheat | **Add at alpha+ after engine support check** / Never | Add at alpha+ | Server authority first. |
| 35 | Target platforms | **PC (Windows) first** / PC + Mac/Linux / Mobile | PC (Windows) first | The owner's device is Windows; Godot desktop export is mature. |
| 36 | Art style direction (stylized vs realistic) | **Stylized fantasy** / Realistic | Stylized fantasy | Cheaper per evolution stage; ages better; fits Godot. |
| 37 | Vertical slice race | **Race A** / Any | Owner chooses which race goes first | Only labels exist until names are approved. |
| 38 | Team and budget (people, art sourcing) | Unknown | Owner to provide | Determines scope of M5 and M6. |
| 39 | Skill Points after Level 60 | Approved rule gives none past 60. Options: **sub-specialization and Sovereign skills use their own points (JP or tree points)** / Skill Points continue | Own points | Keeps the approved 2-per-level-to-60 rule intact while Levels 60 to 150 still give growth. |
| 40 | Companion skill tree points | **1 per Companion Level from 60** / From materials | 1 per level | Simple, uses the level the companion already has. |
| 41 | Approve the remaining proposals as the working baseline | Approve all as baseline / **Approve one by one** | Owner choice | The owner said the plan is approved; tags change only on an explicit decision. |

---

*End of Maestro's final answer (sections 1 to 9). Section 10 is saved as `CLAUDE.md`.*
