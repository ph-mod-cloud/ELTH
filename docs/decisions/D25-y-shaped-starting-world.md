# D25: Y-shaped starting world (amends D18)

- Date: 2026-12-08
- Owner: shared the master environment prompt "THE THREE RACES — THE Y-SHAPED STARTING WORLD" and a generated overview image (`art/world/start_region_overview_v1.jpg` in project files), then approved recording it (verbatim): "حلو موافق".
- Status: APPROVED. Amends D18 (the shared start area is now one neutral city plus three race squares on a Y, instead of one city with three districts).

## Layout
- **Neutral Azmar City** sits at the center of a Y. It belongs to no people.
- Three roads leave the city walls, one per people:
  - **North:** Eilthar square (forest, tree architecture, waterfalls).
  - **Southwest:** Varkar square (black volcanic stone, obsidian, lava).
  - **Southeast:** Serafel square (white marble, gold, blue domes).
- Each road is about **600 m** long (about 2 minutes of walking at `MoveSpeed = 5` m/s). The landscape changes gradually from the neutral style into the people's style along the road.
- Each race square is small: it holds **only one NPC, a quest giver**. Players start there, then walk the road into the neutral city.

## Neutral city services
Weapon merchant, armor merchant, potion merchant, T1 companion card merchant (D23), quest givers, messenger station (travel between cities, D18), central plaza, Azmar monument. Ruins of ancient Azmar are scattered around the region.

## Level bands
- Roads: Level 1 to 3 monsters are passive; Level 4 to 5 monsters are aggressive (matches c843a70).
- City outskirts: Level 6 to 10.
- At Level 10 the character still moves on to its people's own city (D18 unchanged on that point).

## Not decided here
- Exact positions, terrain and spawn counts: set during zone building.
- The current slice zone `zone_start_city` (rings by level) stays as it is until the zone is rebuilt to this layout.
