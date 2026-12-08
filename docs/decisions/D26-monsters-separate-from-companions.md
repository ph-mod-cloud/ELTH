# D26: The world mixes tameable creatures and monsters that cannot be tamed

- Date: 2026-12-09
- Owner (Arabic, verbatim): "الوحوش اللي بالعالم ننوعها بعدين يعني مو بس اشكال المرافقين ابغى وحوش ماتتروض اساسا يعني ما بابقي الوحوش فقط تتروض"
- Owner correction (verbatim): "الوحوش تكون مكس انواع تتروض باشكال المرافقين و انواع ماتتروض"
- Status: APPROVED.

## Rule
- The world has a mix of two kinds of creatures:
  1. **Tameable creatures:** they look like the companion species (D23) and can be tamed through their cards (D12).
  2. **Monsters that cannot be tamed:** their own varied designs, separate from the companion species.
- The full monster roster and its variety are designed later.

## Fits the existing code
Monsters (`data/monsters/`) and tameable creatures (`TameableSpawn` in zone data, companion species in `data/companions/`) are already separate definitions, so no code change is needed.
