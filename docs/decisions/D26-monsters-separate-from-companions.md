# D26: World monsters are their own creatures and cannot be tamed

- Date: 2026-12-09
- Owner (Arabic, verbatim): "الوحوش اللي بالعالم ننوعها بعدين يعني مو بس اشكال المرافقين ابغى وحوش ماتتروض اساسا يعني ما بابقي الوحوش فقط تتروض"
- Status: APPROVED.

## Rule
- World monsters have their own varied designs, separate from the 22 companion species (D23). They are not copies of companion shapes.
- World monsters cannot be tamed. Only the companion species can be tamed, through their cards (D12).
- The monster roster is designed later; variety comes before the full game, not in the first slice.

## Fits the existing code
Monsters (`data/monsters/`) and tameable creatures (`TameableSpawn` in zone data, companion species in `data/companions/`) are already separate definitions, so no code change is needed.
