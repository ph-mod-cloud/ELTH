# ELTH: Operations Room Debate Transcript

> Recorded live, word for word. No conclusions are drawn in this document. The Maestro's final answer is in `docs/ELTH_DESIGN.md`.
>
> Reference: the owner's ELTH design document (sections 1 to 16), including the APPROVED list (section 14), the NOT-approved list (section 15) and the 16 mandatory AI rules (section 16). Any name for a race, class, companion, kingdom or character spoken in this room is a placeholder and is not approved.

---

## Room members

| Seat | Name used in transcript | Role in the room |
|---|---|---|
| 1 | **Karim (The Engineer)** | Builds the core structure of the solution. |
| 2 | **Vex (The Devil's Advocate)** | Destroys assumptions and hunts loopholes. |
| 3 | **Bob (The Dumb Customer)** | Sarcastic end user. Hates complexity. Reads everything the worst possible way. |
| 4 | **Dr. Ayla Haddad (The Specialist Expert)** | Summoned after goal analysis (see below). |
| 5 | **The Maestro** | Silent. Observes only. |

---

## Part 0: Summoning the Specialist Expert

**[Recorder's note: the room analyzes the goal before the expert is summoned.]**

**Karim:** Before anyone talks, read the goal back. The owner wants the ELTH document turned into an implementation-ready design and build plan: every system specified, plus engine, server architecture, data model, repository structure, milestones and a task list a coding agent can execute. Approved decisions are frozen. Everything else is a proposal.

**Vex:** So it is two problems glued together. A game design problem with a creature-collection core, and a distributed systems problem, because "MMORPG" means a persistent, server-authoritative world. Most people who are good at one are dangerous at the other.

**Karim:** Agreed. The expert must have shipped a live MMO with a collection or pet system, must understand balance budgets and economies, and must be able to talk netcode and databases without hand-waving.

**[Recorder's note: The Specialist Expert is summoned.]**

**Dr. Ayla Haddad:** Ayla Haddad. Twenty years in online games. I was lead systems designer on a creature-collection MMO that lived for nine years, and later technical director for its server rebuild after the first architecture collapsed at forty thousand concurrent players. I also ran its economy team, which means I have personally watched a single duplication bug destroy eighteen months of balance work in one weekend. I am here to find the roots of this design and to tell you which ones will rot.

**Bob:** Great, a doctor. Is the game sick already?

**Dr. Haddad:** Every MMO design document is sick on day one. The question is whether the illness is fatal.

---

## Part 1: The Engineer presents the first draft

**Karim:** Here is draft one. I will go system by system.

1. **Races.** Three races, equal total power, as approved. Each race gets six first-specialization classes, one per functional role: Warrior, Assassin/Ranger, Mage, Support/Healer, Tamer, Tank. That is eighteen classes, and every race covers every role.
2. **Progression.** Character Level, JP, Skill Points, Skill Level, Companion Level, Companion Evolution Stage, all separate, as approved. 2 Skill Points per level to Level 60. New active skills at 20, 40, 60. First specialization at Level 10 + JP 10. JP comes from killing monsters, like XP.
3. **Companions.** Every player can have up to three companions summoned at once. Rarity tiers are Common, Rare, Epic, Legendary, Mythic. Higher rarity has higher base stats, so players have something to chase.
4. **Evolution.** Three stages per species. Evolution happens automatically at Companion Level 20 and 40.
5. **Passives.** Each evolution unlocks one passive. The 2nd evolution adds the extra slot. Passives stack without limit.
6. **Taming.** Flat success chance per attempt based on rarity, plus a Tamer bonus of +50 percent.
7. **Tech.** Unreal Engine 5 client with its built-in replication, one big server for the whole world, MongoDB, deployed on AWS.
8. **Milestones.** Build all three races, then classes, then companions, then the world, then launch.

**Bob:** I stopped reading at "eighteen classes."

**Karim:** You have to read the rest.

**Bob:** I don't have to do anything. I'm the customer.

---

## Part 2: Round one of attacks

### 2.1 Vex opens

**Vex:** I reject this draft entirely. I will give you four fatal flaws, and any one of them kills the game.

**Fatal flaw 1: Rarity equals power.** You wrote "higher rarity has higher base stats." The owner's document says, in three different places, that rare is not always better and that rarity, base power, combat role and evolution stage must never be conflated. Your draft breaks balance rule 3 and AI rule 3 at the same time. Worse, it turns the entire collection into a ladder where the bottom four rungs are trash. Players will throw away ninety percent of your creatures.

**Karim:** Players need a reason to chase rare companions.

**Vex:** Then give them a reason that is not "bigger number." That is the whole point of the owner's design.

**Fatal flaw 2: Automatic evolution at Companion Level 20 and 40.** That welds Companion Level to Evolution Stage. The owner wrote, and approved, that Companion Level is independent of Evolution Stage. If level 20 always means stage 2, they are the same value wearing two hats. AI rule 12 broken.

**Karim:** I can separate them.

**Vex:** You will have to.

**Fatal flaw 3: Three summoned companions plus a Tamer class.** If every player has three companions on the field, what does the Tamer do? Either the Tamer is pointless, or you give the Tamer more companions and a +50 percent bonus, and now the Tamer is the best class at everything, because companions are tanks, healers and damage dealers. AI rule 15 broken.

**Fatal flaw 4: Passives stack without limit.** Balance rule 6, in plain English: passives cannot make a companion limitlessly strong. You wrote "stack without limit." I don't think I need to explain this one.

**Karim:** That was careless. Fine.

### 2.2 Bob attacks

**Bob:** My turn. Let me tell you how I, a normal person, read your design. I log in. I see six numbers: Level, JP, Skill Points, Skill Level, Companion Level, Evolution Stage. I assume they're all the same thing, because why would a game have six numbers that mean "how strong am I"? I level up and nothing happens because I didn't spend my Skill Points, because I didn't know they existed. I quit.

**Karim:** The six values are approved. They must stay separate.

**Bob:** I didn't say merge them. I said I don't understand them. That's your problem, not mine. **Fatal flaw from the customer: six progression numbers with no clear "what do I do with this" will make me quit in the first hour.**

**Bob:** Second thing. "JP comes from killing monsters, like XP." So JP is XP. Why does it exist? You just invented a second XP bar and called it a different name. I'll ignore it until I hit Level 10 and the game tells me I can't pick a class, and then I'll have to go grind JP on rabbits for an hour.

**Karim:** The owner's document says how JP is earned after the first specialization is not decided.

**Bob:** Then don't decide it with the most boring option.

**Bob:** Third. Eighteen classes. I'm choosing a race. I want to pick one that looks cool. You're telling me after that I have to read six class descriptions, and each race has different ones? I'll pick the wrong one, find out at Level 30 that I hate it, and there's no respec because you didn't mention one. Goodbye.

### 2.3 Dr. Haddad breaks it down to the roots

**Dr. Haddad:** Let me go below the surface. Strip ELTH to first principles. What is this game, at its root?

It is three loops stacked on each other:

1. **The character loop:** level, specialize, spend points, gear up.
2. **The collection loop:** find, tame, store, choose.
3. **The evolution loop:** invest in one creature until it transforms into something new.

The pillars in the document map onto those loops. The fourth pillar, "build a playstyle through active and passive skills," is where the loops intersect: character skills plus companion skills plus companion passives.

Now, every MMO that died, died because one of three roots rotted. Let me predict the second-order disasters in Karim's draft.

**Disaster A: Content cost explosion.** Eighteen classes times their skills, plus companions that each need three genuinely different 3D forms with different skeletons, animations and VFX. The owner's rule 7 says evolution is not just scaling. So every species is effectively three monsters. Fifty species is one hundred and fifty unique creature models. On a small team, that is not a game. It is a ten-year art debt. **Second-order effect:** the team will quietly start reusing skeletons and recoloring, which violates rule 6 and rule 7, and the game loses its core promise.

**Disaster B: Network architecture.** One big server for the whole world, with Unreal's built-in replication. Unreal replication is designed for session-based matches with dozens of players, not persistent worlds with hundreds or thousands. **Second-order effect:** you hit a ceiling at a few hundred players, and rebuilding the server under a live game is how my previous project nearly died.

**Disaster C: Companion multiplication.** Three companions per player means every party of five has twenty entities. Every boss fight's aggro, AI, pathing and visual clutter multiplies by four. **Second-order effects:** server CPU per player quadruples, boss design becomes "survive the swarm," and PvP becomes pet-versus-pet with the player as a spectator. That breaks pillar 1 and the combat rule that characters must not make companions useless, and the inverse.

**Disaster D: Economy without a design.** The draft does not mention one. If companions can be traded, then taming stops being exploration and becomes purchasing from other players, which contradicts section 6, "part of exploration and gameplay, not direct purchase." If a real-money market forms, the most valuable companions get botted.

**Disaster E: The milestone plan is a waterfall.** "Build all three races, then classes, then companions." You will not see whether the game is fun until year three. **Second-order effect:** the fun check happens after the money is gone.

**Karim:** That's a lot of disasters.

**Dr. Haddad:** That's the cheap version. Want the expensive one?

**Karim:** No. Give me a minute to revise.

---

## Part 3: Revision 1 and the second round

**Karim:** Revision 1. I am taking the hits.

1. **Rarity.** Rarity now affects only obtainability and value: where it spawns, how hard the conditions are, how long its evolution line is in materials. Base power at equal level and stage follows a **power budget** that is the same for every species within a role. Rare species get *unusual mechanics*, not bigger totals.
2. **Evolution.** Evolution is triggered by an **evolution requirement** (materials, a bond value, a trial), not by level. Companion Level is a separate number. A minimum Companion Level can be one of the gates, but evolving never changes Companion Level and leveling never triggers evolution.
3. **Companions in combat.** One companion summoned per player. Everyone gets companions, but the Tamer's advantage is management: faster swap, extra commands, taming progress bonus, more roster slots, and companion-boosting skills, paid for by lower personal damage.
4. **Passives.** Hard caps: a fixed number of passive slots per companion, plus a global cap on how much stat bonus passives can add.
5. **JP.** JP comes from Trainee trials and class quests, not monster kills. It is a "proof of training" currency.
6. **Classes.** Still eighteen, but I'll add a respec.
7. **Tech.** I'll move to a dedicated server.

**Vex:** Better on rarity and evolution. But I want to push on the "minimum Companion Level gate." You say "independent," then you gate. The owner approved independence. Isn't a gate a back door to welding them again?

**Dr. Haddad:** It's a legitimate concern. Here's the test: are the two values *stored separately*, do they *grow from different sources*, and can a player *have any combination* within reasonable bounds? If evolution requires Companion Level 25 minimum, a level-50 companion can still be stage 1, and a stage-3 companion stays whatever level it was. That's independent values with a gate. But I'd go further: make the gate a *proposal* and offer the owner the option of no level gate at all. Let the owner decide.

**Vex:** Fine, but it goes on the open decisions list, not in the spec as fact.

**Karim:** Agreed.

**Vex:** Now the Tamer. You wrote "more roster slots and companion-boosting skills." Companion-boosting skills plus a companion that's a healer, and a companion that's a tank, plus fast swapping. The Tamer swaps to the tank companion when the boss hits, swaps to the healer companion when the party is low. **That's the Tamer being every role at once.** Rule 15 again, through the side door.

**Karim:** Then swapping has a cooldown.

**Vex:** A cooldown that the Tamer reduces. You just told me that's the Tamer's advantage.

**Dr. Haddad:** Vex is right, and this is the most dangerous design problem in the whole document. Let me name the root. **Swap speed is role-switching speed.** If companions carry roles, then whoever swaps fastest holds the most roles per minute. The fix must be structural, not numeric:

1. **Swap has a fixed shared cooldown for everyone,** and the Tamer does not reduce it. The Tamer's edge is elsewhere.
2. **A companion entering combat has a "settling" period** where it does reduced output. Swap-dancing is punished for everyone.
3. **The Tamer's companion-boost skills amplify the companion's *existing* role,** they don't add roles. A tank companion gets tankier, not healier.
4. **The Tamer's personal kit is weaker,** with a lower personal damage budget, so the Tamer plus companion has the same total budget as any class plus companion, just distributed differently.

That last one is the key principle: **every character-plus-companion pair has the same total power budget. The Tamer moves more of the budget into the companion.**

**Vex:** And the taming bonus?

**Dr. Haddad:** Taming bonus is about *acquisition*, not combat. A Tamer tames faster and can attempt some special-condition creatures earlier. That gives the class a world role, which is good: other players will want a Tamer in the party when hunting a rare spawn. But cap it. The owner said "numeric advantage without overall dominance." A Tamer should be meaningfully better at taming, roughly a quarter to a third faster, never "the only person who can tame."

**Bob:** So if I'm not a Tamer, can I still tame?

**Dr. Haddad:** Yes. Everyone can tame. The section says "find creatures in the world and attempt to tame them." It doesn't restrict taming to Tamers.

**Bob:** Then why would I be a Tamer?

**Dr. Haddad:** Because you like being the person whose creature is the star, and you like collecting. You're the commander, not the soldier.

**Bob:** That's the first thing anyone has said that I understand.

### 3.1 Bob on the six numbers

**Bob:** You still haven't fixed my problem. Six numbers.

**Karim:** I'll put them on one screen.

**Bob:** Putting six confusing things on one screen makes one confusing screen.

**Dr. Haddad:** The fix is **one verb per number**. Every progression value must answer the question "what do I *do* with this?" in a single verb, and the UI teaches each value only when it first matters:

| Value | Verb | First taught |
|---|---|---|
| Character Level | *unlocks* zones and skills | Level 2 |
| JP | *qualifies* you for a class | When the first Trainee trial appears |
| Skill Points | *spend* to upgrade skills | First level-up, with a pulsing button |
| Skill Level | *shows* how upgraded a skill is | On the skill tooltip |
| Companion Level | *grows* your companion's stats | After the first tame |
| Evolution Stage | *transforms* your companion | When the first evolution requirement is half complete |

**Bob:** So I learn one thing at a time. Fine. But if I don't spend my points, remind me. Loudly.

**Karim:** Unspent points indicator, persistent until spent. Done.

**Vex:** And the owner's rule: never merge them. Make sure the data model has six separate fields, not one "power level." I'll check.

### 3.2 Bob on eighteen classes

**Bob:** Eighteen classes.

**Karim:** Every race covering every role is the only way to keep races equal. If one race has no healer, that race is weaker in PvE.

**Vex:** True, but eighteen hand-built classes is Disaster A. And the owner said "class names and distribution" are not approved. You can't present eighteen as a plan.

**Dr. Haddad:** Let's go to the root again. Why do races need different classes? Because the document says races differ in "classes, skills and playstyle." Why must races be equal in power? Because it's approved. So we need **different classes** and **equal coverage**. Those constraints are satisfiable with a smaller structure:

- **Shared role framework:** six functional roles, each with a mechanical skeleton: resource type, threat rules, healing rules, budget.
- **Race-flavored kits:** each race implements its classes on that skeleton with its own weapons, skill themes and signature mechanics.
- **Fewer first-specialization choices:** perhaps four "families" per race at the first specialization, each branching into two advanced specializations later. That covers all six roles at advanced level, with overlaps where the race's identity wants them.

**Bob:** So I pick from four, not six. Better. Still too many?

**Dr. Haddad:** Four is a common sweet spot for a first choice. And the Trainee phase, Level 1 to 10, should let you *try* each family's basic move in trials, so you're not choosing blind.

**Vex:** Wait. If the Healer role only appears at the *advanced* specialization, then from Level 10 to whenever advanced unlocks, nobody heals. Dungeons in that range become impossible.

**Karim:** Then one first-spec family must include healing from the start.

**Dr. Haddad:** Correct. The rule is: **at every level bracket, every race can field a functional party: a tank, a healer, and damage.** That's a hard rule for the class design, and it gets validated in the data, not by hope. The exact families, names and splits stay a proposal for the owner.

**Vex:** And the advanced specialization level isn't approved either.

**Karim:** Recorded as an open decision. My recommendation will be Level 40, but it's a proposal.

### 3.3 Vex on the skill system

**Vex:** Now the approved skill rules. 2 Skill Points per level to 60. New actives every 20 levels. Old skills must stay upgradeable *and relevant*. Here's the trap: if a Level 40 skill is "stronger or more specialized" as approved, players will dump all points into the newest skill and the Level 1 skill becomes a dead button. AI rule 14 broken by the natural behavior of every player on the planet.

**Karim:** We make old skills scale with rank.

**Vex:** Scale how much? If rank 10 of an old skill is as strong as rank 1 of a new skill, why does the new skill exist? If it's weaker, why upgrade it?

**Dr. Haddad:** This is a classic, and the answer is that new skills should be *more specialized*, not just more damage per cast. The document literally says "stronger or more specialized." Lean on "specialized." Three rules:

1. **Different jobs.** Each tier-skill has a distinct job: the Level 1 skill is the cheap, fast, spammable filler; the Level 20 skill is a burst or utility tool; the Level 40 skill is a long-cooldown signature. A rotation needs all of them.
2. **Equal value per Skill Point.** A Skill Point spent on any skill should give roughly the same marginal value, within about ten percent, measured as damage, healing or mitigation per minute in its intended use. That makes old-skill investment a real choice.
3. **Rank milestones.** Some ranks add a *mechanical* upgrade, not just numbers, for example a second target at rank 5, or a slow at rank 10. Old skills keep getting new behavior.

**Vex:** And the budget? 2 per level to 60.

**Karim:** Levels 2 through 60 are 59 level-ups, so 118 points. If Level 1 also grants 2, that's 120.

**Vex:** Which is it?

**Karim:** The document doesn't say. Open decision. I'll recommend 118, two per level gained.

**Dr. Haddad:** Then make sure players *cannot max everything*. If 118 points max every skill, the choice disappears. Price ranks so a player can fully max roughly half to two-thirds of their skills by Level 60. Choices make builds, builds make playstyles, and that's pillar 4.

**Bob:** And if I spend them wrong?

**Dr. Haddad:** That's the respec question, which the owner hasn't approved. My recommendation: a free respec of Skill Points until the first specialization, and a cheap, in-game-currency respec afterwards. Never paid with real money.

**Bob:** Good, because I *will* spend them wrong.

### 3.4 Vex on JP

**Vex:** JP from "Trainee trials and class quests." Fine for the first 10. After that, JP's purpose is undecided. If you don't give it a purpose, it's a dead currency after Level 10. If you give it a purpose, you're deciding something the owner hasn't approved.

**Dr. Haddad:** Then you *propose*, clearly. The most coherent purpose: **JP measures mastery of your class**, earned through class trials, class quests, and first-time achievements, and spent on gates such as the advanced specialization and class-defining unlocks. It stays separate from Skill Points: Skill Points upgrade *how strong* a skill is; JP unlocks *what you are*. Mark it as a proposal and list two alternatives in open decisions.

**Bob:** As long as I don't have to grind rabbits.

**Karim:** No JP from generic kills. JP from trials and quests only. Proposal.

---

## Part 4: Revision 2 and the third round

**Karim:** Revision 2, technical side, because Ayla took my server apart.

- **Engine.** Moving away from Unreal. Candidates: Godot 4 with C#, or Unity 6. The real decision is the server.
- **Server.** A custom, authoritative .NET server, headless, independent of the engine, with a **shared C# library** for formulas, data definitions and network messages. The client predicts movement; the server decides everything that matters.
- **World structure.** Zone servers: each zone or group of zones is a process. Players hand off between zones at transitions. No seamless open world at first.
- **Database.** PostgreSQL for persistent state.
- **Data.** All content definitions, races, classes, skills, species, evolution stages, items, zones, in version-controlled data files, validated by schema, loaded by both server and client.

**Vex:** Why does the engine not matter? You're building a 3D MMORPG. The engine is half the game.

**Karim:** Because the server is plain .NET and doesn't depend on the engine. If the client engine turns out wrong, the server, the formulas, and the data all survive. That's the point of the shared library.

**Dr. Haddad:** That's the most important architecture decision in the plan, and it's correct. In my old project, game logic lived inside the engine's networking layer, and we couldn't move it when the engine stopped scaling. **Keep game rules in the shared library, as pure code with tests, not in engine scripts.**

**Vex:** Then which engine? Pick one.

**Karim:** Godot 4 with C# as primary. Free, no royalties, open source, and its scene files are text, which matters because coding agents will be doing much of the work.

**Vex:** Godot's 3D is weaker than Unity's, its asset marketplace is tiny, and a fantasy MMORPG lives or dies on art. Your art team, if you have one, will be fighting the engine.

**Dr. Haddad:** That's the real tradeoff. Let me structure it:

| | Godot 4 (C#) | Unity 6 |
|---|---|---|
| Cost | Free, MIT license | Paid tiers above revenue thresholds |
| Agent-friendliness | Text scenes, easy diffs | Binary-ish YAML scenes, harder diffs |
| 3D maturity | Improving, adequate for stylized | Mature |
| Asset market | Small | Huge |
| C# web export | Limited | Supported |

For a stylized fantasy MMORPG made by a small team leaning on coding agents, Godot is a defensible primary. Unity is the alternative if the owner prioritizes buying art assets. Because the server and shared library are engine-independent, the switching cost stays bounded. **Present both, recommend one, let the owner approve.**

**Vex:** Next. Zone servers. If players hand off between zones, then a party split across a zone line, or a world boss on a border, becomes a bug farm.

**Dr. Haddad:** Accept it. Zone handoff is a solved, boring problem. Seamless worlds are an expensive, unsolved problem for a small team. Design the world so zone borders are natural: mountain passes, gates, portals. Put world bosses in the middle of zones. Parties are a cross-zone concept stored in a service, not in a zone.

**Bob:** Will I see a loading screen?

**Dr. Haddad:** A short one, at gates. You've seen them in every MMO you've played.

**Bob:** I hate loading screens.

**Dr. Haddad:** You'll hate a server crash more.

### 4.1 Vex on cheating and economy

**Vex:** Anti-cheat. You said "server decides everything that matters." Define "matters."

**Dr. Haddad:** Damage, healing, drops, taming results, experience, currency, inventory, trades, evolution, and positions within tolerance. The client sends *intent*, such as "use skill 12 on target 551," never *results*. Every random roll happens on the server. Every currency change is a logged transaction with a reason code. Every item has a unique ID so duplicates are detectable.

**Vex:** And trading?

**Dr. Haddad:** That's the owner's call. PvP, economy and trading are explicitly not approved. My recommendations, as proposals: **companions are account-bound and not tradeable,** because section 6 says taming is exploration, not purchase, and a tradeable rare companion is the number one botting target. Items can be tradeable, with a player market later, not in the vertical slice.

**Vex:** And real-money purchases? The document doesn't mention monetization at all.

**Dr. Haddad:** Then it's an open decision. My hard recommendation: whatever monetization is chosen, **never sell companions, taming success, evolution materials or power.** The design's core promise collapses if you can buy what the document says must be earned through exploration.

### 4.2 Bob on taming

**Bob:** Taming. "Flat success chance per attempt." So I spend an hour finding a rare thing, I try, I get 5 percent, I fail eight times, it runs away. I uninstall.

**Karim:** We could raise the rate.

**Bob:** Then everyone has everything, and "rare" means nothing.

**Dr. Haddad:** Bob just described the core tension, and the answer is to remove *pure* randomness, not to change the number. Proposal: **taming is progress-based.** Each attempt, using the right method, bait or condition, adds *taming progress* toward 100. A good attempt adds more; a bad one adds less or angers the creature. Progress persists for that creature instance while you're engaged. Rarity changes how much progress is needed and how demanding the conditions are. The Tamer's bonus is a progress multiplier. Randomness exists, but it's bounded: there's always visible movement toward success.

**Bob:** So I can see a bar filling up. I like bars.

**Vex:** And special-condition creatures? "Tame only at night, in the rain, after defeating its guardian"?

**Dr. Haddad:** Those are *gates*, not odds. You meet the condition or you don't. Gates are where exploration and lore live, which is exactly what the document wants. Success rates and conditions stay proposals, since section 15 lists them as not approved.

---

## Part 5: The evolution and art war

**Vex:** I'm reopening Disaster A because no one solved it. Each species needs genuinely different evolution stages: body structure, size, head, limbs, wings, horns, armor, aura, movement and attack style. That's three creatures per species. How many species at launch?

**Karim:** Fifty?

**Vex:** That's a hundred and fifty creature models with rigs and animations. You don't have the budget. Nobody does.

**Karim:** Shared skeletons, then. All quadrupeds share one rig.

**Vex:** Then they all walk the same, and rule 6 says companions must not be similar. You just violated the owner's rule to save money.

**Dr. Haddad:** Both of you are right, which means the answer is in the middle and must be explicit. Root analysis: what makes a creature *recognizable*? Silhouette, movement, and signature features. What makes two creatures *look alike*? Shared silhouette and shared movement. So:

1. **Shared technical rigs are allowed internally,** for example a "winged quadruped" bone structure, *only* if each species has its own proportions, its own animation set and its own silhouette.
2. **The silhouette test:** every species at every stage must be identifiable from a black silhouette at gameplay camera distance, and no two species may pass for each other. That test is a required step in the art pipeline.
3. **The identity anchor:** each species defines two or three features that persist across all its stages, for example eye shape, crest pattern, or a glowing core, so the creature stays recognizable as the owner requires.
4. **Scope control:** launch with fewer species done properly. The vertical slice needs about six species with full evolution lines. Launch might need thirty, which is ninety stage-forms. That's still a lot, but it's a plan, not a fantasy.

**Bob:** As long as my dragon's final form isn't just "dragon but bigger."

**Dr. Haddad:** That's literally AI rule 7. The spec will enforce it with an **evolution change checklist**: each evolution must change at least four of the listed categories, including at least one gameplay change, a new active skill or new attack style, and at least one silhouette change.

**Vex:** And earlier stages? Balance rule 7: "evolutions add abilities without erasing earlier stages' value." If stage 3 is strictly better, nobody keeps a stage 1.

**Dr. Haddad:** The owner didn't say stage 1 must be *equally strong*. They said evolution must not *erase* earlier stages' value. Two proposals: first, abilities gained at earlier stages are kept, not replaced, so stage 3 includes stage 1's tools. Second, an optional **form choice** where a fully evolved companion can appear in an earlier form for cosmetic or tactical reasons, for example a smaller form for tight dungeon spaces. The second one is a proposal with real costs. It goes to open decisions.

**Vex:** And the extra passive slot at the 2nd evolution. "The 2nd evolution" means the second *evolution event*, stage 2 to stage 3? Or the second *stage*?

**Karim:** I assumed stage 3.

**Vex:** You assumed. The document doesn't say.

**Dr. Haddad:** Then it's an open decision with a recommendation. The natural reading is the second evolution event, the transition into stage 3, since stage 1 is the base form, not an evolution. Either way, the extra slot stays approved. Only the interpretation is open.

---

## Part 6: Races, PvP and the final attacks

**Vex:** Races equal in total power. How do you *prove* it? Saying it doesn't make it true.

**Dr. Haddad:** With a **power budget audit** that runs automatically. Every race's classes, at every level bracket, get scored on a fixed set of benchmark fights: a single-target dummy, a group pull, a boss pattern, a 1v1 mirror and a healing check. Totals must fall within a tolerance band, say five percent. The audit is a tool in the repository, run in continuous integration on the data files. If someone changes a skill coefficient and breaks the band, the build fails.

**Vex:** That's a simulation, not real play.

**Dr. Haddad:** Correct. It's a floor, not a ceiling. It catches the obvious mistakes automatically and leaves humans to find the subtle ones in playtests. Combined with live telemetry later, win rates by race and class, clear times by party composition, it's how real MMOs keep balance honest.

**Vex:** PvP. Companions in PvP. One player's companion is a healer, and another's is a control creature that stuns forever.

**Dr. Haddad:** Three proposals. First, **PvP scalars**: companion damage and healing are scaled separately in PvP, so balance changes in one mode don't wreck the other. Second, **diminishing returns on crowd control** in PvP. Third, the vertical slice ships with *no* PvP. PvP is not approved yet, and it's the hardest mode to balance. Build it after PvE works.

**Bob:** I'm not even going to PvP. Everyone is mean.

**Vex:** Last attack. Milestones. Karim, your revised plan?

**Karim:** Revision 3:

- **M0 Foundations:** repository, CI, data schemas, shared library with formulas and tests.
- **M1 Movement prototype:** client connects to server, multiple players move in one zone.
- **M2 Combat prototype:** one class, basic skills, one monster, server-authoritative damage.
- **M3 Companion prototype:** one companion summoned, follows, fights, levels separately.
- **M4 Taming and evolution prototype:** tame a creature, evolve it once with a visible change and a passive unlock.
- **M5 Vertical slice:** one race, two first-spec classes plus Trainee, one zone, one dungeon with a boss, six species with full evolution lines, party play.
- **M6 Alpha:** all three races at first spec, three zones, multiple dungeons, guilds, basic economy, closed test.

**Vex:** The vertical slice has one race. How do you prove three races are equal if you only build one?

**Dr. Haddad:** You don't prove it in the slice. The slice proves the *fun*: the loops work, the companion feels alive, evolution feels like a reward. The power audit tool runs from M2 onwards on whatever data exists. Equality gets proven at Alpha, when all three races exist. That's honest sequencing, and the plan should say it openly.

**Vex:** And "done" for each milestone?

**Karim:** Each milestone gets an explicit definition of done, measurable: number of concurrent test clients, tests passing, a playtest checklist.

**Bob:** And when do I get to play?

**Dr. Haddad:** At M5. Not before. Before that, the people playing are the team, and they're paid to suffer.

**Bob:** Finally, some honesty.

---

## Part 7: Closing positions

**[Recorder's note: each member states their last position. No conclusions are drawn by the recorder.]**

**Vex:** My remaining position: I accept the revisions on rarity, evolution triggers, the single summoned companion, capped passives, the Tamer budget model, progress-based taming and the engine-independent server. I will keep attacking any version of the plan that lets swap speed become role speed, that lets rarity become power, or that labels a placeholder name as final. Every unapproved item must be marked as a proposal, without exception.

**Bob:** My position: teach me one number at a time, remind me to spend my points, let me fix my mistakes, show me a bar when I'm taming, and make my dragon's final form actually different. If you do that, I'll stay. If you add a seventh number, I'm gone.

**Dr. Haddad:** My position: the design is sound at its roots if three structural rules hold. One: every character-plus-companion pair has the same total power budget, regardless of class or rarity. Two: game rules live in a tested shared library and data files, never in engine scripts. Three: scope is controlled by building a vertical slice that proves the loops before multiplying content. Every disaster I predicted traces back to breaking one of those three.

**Karim:** My position: the plan is now three times smaller in the short term and much safer in the long term. I'm ready to hand it over.

**The Maestro:** *(silent throughout; observed all exchanges)*

---

*End of transcript. The Maestro's final answer follows in `docs/ELTH_DESIGN.md`.*
