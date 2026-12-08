# ELTH master prompts for Blender reference sheets

Use these two templates for every new design. Replace only the part in [square brackets]. Everything else stays word for word.

How to use:
1. Make a concept image first (any pose, effects allowed) and agree on the look.
2. Attach that approved image in Gemini, then paste the matching template below.
3. One image per character, and one image per companion stage.

## Template A: character (people + specialization, or an armor set)

```
Use the attached image as the design reference. Keep exactly the same face, hair, body proportions and design.

Orthographic character reference sheet for 3D modeling. Four views side by side at exactly the same scale and height, feet on the same line: front view, left side view, back view, and three-quarter front view. Neutral A-pose, arms 45 degrees away from the body, hands open and relaxed, legs slightly apart, looking straight ahead, neutral expression. Flat even studio lighting, no dramatic shadows, no glow, no particles, no motion. Plain flat light-grey background (#D0D0D0), no ground, no shadows on the floor, no text, no labels. High-end AAA fantasy MMORPG quality, ultra detailed, physically based materials, consistent design in every view, clear readable silhouette.

[CHARACTER: people, specialization, gender, face, hair, clothes or armor, colors, materials]

Any weapon is shown separately next to the character, laid flat in side view, not held. Capes and loose cloth hang straight down and never cover the body or the arms.
```

## Template B: companion, one stage per image

```
Use the attached image as the design reference. Draw only the stage described below, exactly as it looks in the attached image.

Orthographic creature reference sheet for 3D modeling. Four views side by side at exactly the same scale, feet on the same line: left side view, front view, back view, and top view looking straight down with the head pointing up. Neutral standing pose, all four legs straight under the body and visible in every view, head straight, mouth closed, tail straight behind. Flat even studio lighting, no dramatic shadows, no glow, no aura, no particles, no ground cracks, no motion. Plain flat light-grey background (#D0D0D0), no ground, no shadows on the floor, no text, no labels. High-end AAA fantasy MMORPG quality, ultra detailed, physically based materials, consistent design in every view.

[CREATURE: species, "stage N of 3", body, horns or fangs, armor or plates, colors, materials. Anything that glows is described in its normal color, "not glowing".]
```

## Rules behind the templates (why each line is there)
- Light-grey background, not white: white clothes, white fur and silver armor stay visible against it.
- Orthographic, same scale, feet on one line: Blender places the views as exact front, side and back guides.
- Flat light, no glow, aura, particles or cracks: effects are added in the game, not built into the model.
- Weapons apart and capes hanging down: nothing hides the body shape.
- Top view with head up and legs straight under the body: the top view was wrong on earlier sheets when legs spread out.

## Approved designs so far
- Serafel base body (starter clothes): serafel_base_sheet.jpg
- Serafel armor set 1: serafel_armor_set1_sheet.jpg
- Armored turtle: turtle_evolution_v3.jpg; sheets turtle_s1/s2/s3_sheet.jpg
- White fanged tiger: tiger_evolution_v1.jpg; sheets tiger_s1/s2/s3_sheet.jpg
- Horned bear: bear_evolution_v2.jpg; sheets bear_s1/s2/s3_sheet.jpg
