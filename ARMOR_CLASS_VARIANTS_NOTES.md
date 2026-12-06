# Armor Class Variants Update

Every one of the 7 armor sets (Dawnstone, Solarite, Moonsilver, Starfall, Auroracite, Comet, Umbralite)
now has 1 body, 1 legs and 5 helmets: Melee (Greathelm), Mage (Spellhat), Ranger (Visor),
Summoner (Horned Mask) and Hybrid Melee/Magic (Armet). The original helmet of each set fills the slot
that best matches its reference art (Dawnstone Helm = Melee, Solarite Helmet = Melee,
Auroracite Hood = Summoner, Moonsilver/Umbralite/Starfall/Comet = Hybrid). 28 new helmets were added.

## Mechanics
- Body armor owns the set bonus (`ArmorSetHelper`, `ISetHelm`). Any of the set's 5 helmets completes the set.
- Set bonuses are re-targeted to the helmet's class (e.g. Moonsilver night bonus boosts ranged damage with the Visor).
- Starfall / Umbralite proc effects, Comet burst and Solarite sunburst follow the helmet's class (`SetBonusClass`).
- Bodies/legs are class-neutral now (generic crit/damage instead of melee/magic-only).
- Recipes copy the set's material tier. Comet helmets upgrade from the matching Starfall helmet at night.
- Stargazer sells all Starfall helmets after EoW/BoC.

## Art
- Inventory icons for Dawnstone/Moonsilver/Solarite/Auroracite/Umbralite body, legs and original helmets,
  plus the 5 Solarite weapons, come from the supplied reference sheets.
- Body/legs equip sheets keep the vanilla frame layout and are recolored to the reference palettes.
- New helmets: unique silhouette per class and per set (procedural pixel art, 20-frame head sheets).
- Starfall and Comet had no reference, so they keep their existing body/legs art.
