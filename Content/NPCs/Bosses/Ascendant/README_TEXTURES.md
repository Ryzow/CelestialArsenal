# Humanoid Ascendant - sprite parts

These PNGs were cut from the supplied "Modular Body Spritesheet" (background removed, sword rotated upright,
scaled to the frame sizes below). Each part has three variants:
`AscendantPart_<Name>.png` (blue-white), `_P2` (violet, Phase 2) and `_Rage` (orange-red, Daybreak enrage;
cross-faded on top of the base as enrage grows). Any missing file falls back to base art, or to procedural drawing.
Single images, not spritesheets. Replace any file with your own pixel art of the same canvas size.

| Name        | Frame (w x h) | Pivot   |
|-------------|---------------|---------|
| Head        | 34 x 30       | 17, 27  | star head, pivot = neck
| Torso       | 30 x 34       | 15, 32  | chest plate, pivot = hip
| Waist       | 17 x 11       | 8, 5    |
| ArmL / ArmR | 21 x 45 / 20 x 45 | 11,5 / 10,5 | pivot = shoulder
| ShoulderL/R | 22x21 / 24x20 | 11,10 / 12,10 | floating pauldrons
| LegL / LegR | 16 x 43 / 16 x 44 | 8, 3 | pivot = hip
| Fragment    | 11 x 20       | 5, 10   | orbiting crystal; also builds the crown when no Crown.png exists
| Core        | 30 x 30       | 15, 15  | additive pulsing chest core
| Sword       | 28 x 94       | 14, 90  | blade points UP, pivot = hilt
| Crown       | (optional) 60 x 34 | 30, 32 | not supplied
