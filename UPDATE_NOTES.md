# Celestial Arsenal - update notes (0.3 Ascendant to 0.3.5)

## 0.3.0 - Stellar Golem: Ascendant
The Stellar Golem gained a second form. After its Colossal fight it transforms (Colossal -> Transforming -> Humanoid) into the **Ascendant**, a faster humanoid that has its own state machine and attacks. The Colossal form keeps all of its old attacks. The existing Daybreak enrage works in every form. The fight adds a new treasure bag, boss drops (Astral Verdict, Ascendant Sigil, Ascendant Star Core, Fragments of Eternity, Ascendant Mantle) and its own armature-drawn body parts with Phase 2 and Rage variants.

## 0.3.1 - Ascendant rebalance
- The humanoid gets its own end-game HP pool when it transforms (config `HumanoidLife`), full health on transformation, extra defense and its own Phase 2 at 50% HP plus a desperate state.
- 5 new moves: Backstep, Rift Dash, Crystal Eruption, Meteor Barrage, Cyclone Cleave. All reuse existing projectiles.
- New sprites: Ascendant Treasure Bag and Ascendant Mantle.

## 0.3.2
- HP raised to 320,000+ (never below 300,000). Damage x1.7 (x1.25 more in Phase 2, x1.35 desperate), defense +44 / +10 Phase 2 / +16 desperate.
- Below 25% HP movement speed is doubled relative to Phase 2.
- Rift Dash and Astral Judgment now aim in full 2D and travel much farther.
- End of Eternity gains echo walls from the arena edges and extra visuals.

## 0.3.3 - Phase 3 (below 25% HP)
Every attack is amplified: Judgment, Starfall, Dominion and Supernova all get more slashes, rings, orb spirals and waves.

## 0.3.5 - Mob update (this version)
**Goal:** make ordinary Pre-Hardmode mobs feel like small bosses.

### Mobs
10 new mobs, each with an 8-frame sheet and 2-3 own attacks. Common mini-boss rules (in `Content/NPCs/Mobs/MiniBossMob.cs`):
1. Cycle: Move -> Windup (telegraph) -> Perform -> Move.
2. Frames: 0-1 idle, 2-5 move, 6 wind-up pose, 7 attack pose. Sprites face LEFT.
3. Enraged below 50% HP: roar, speed x1.25, shorter pauses, extra projectiles.
4. Spawn gating follows the progression: Dawnling/Moonstalker from the start, Frostlight Sentinel and Aurora Drifter after Eye of Cthulhu, Ravager and Archer after the evil boss, Umbral Shade and Duskblade Knight after Skeletron, Astral Warden and Nova Wraith after the Stellar Golem.
5. Low spawn weights (0.08-0.22) so they feel like events, not trash.
6. Tune each mob in its `Configure()` (`Stats(width, height, life, defense, damage, value, knockback)`).
See CHANGELOG.md for the attack table.

### Mob art
Sprites were redrawn in a dark, spiky crystal style (reference image supplied by the author): dark bodies, bright crystal spikes on shoulders, back, horns and claws, and glowing cores. They are regular monster size, not boss size. Generator: Python script is not shipped; sheets are plain PNG strips.

### Progression content
- 5 new ores: Dawnstone, Moonsilver, Auroracite, Umbralite, Astralite (world generation by progress; `/celestialores`).
- 30 new items: 10 materials, 5 pickaxes, 7 weapons (incl. a summon minion), 2 armor sets, 2 accessories.
- Pickaxe chain: 45 / 50 / 55 / Celestite 60 / 70 / 85, each can mine the next ore.

### Stellar Golem
5 new attacks (Spike Wave, Shard Spiral, Starfall Curtain, Orb Cage, Triple Rush). Phase 1 uses 5 attacks, Phase 2 uses 10.

### Sprites
Pickaxes from the 20x20 (2x) template, and a redraw of Starfall and Ascendant Mantle, Starfall Charm, Meteor Shell Amulet, Husk Core, Starbound Gel, Crawler Shell, Wisp Essence, Starlight Elixir, Ascendant Star Core, Fragments of Eternity and Astral Verdict.

### Fixed in this build
- `StellarGolem.cs`: a local variable named `t` clashed with an outer scope (renamed).
- `StellarGolem.AscendantDraw.cs`: `Main.screenPos` -> `Main.screenPosition`.
- `CelestialOreWorldSystem.cs`: missing `using Terraria.GameContent.Generation;`.

### Not done / caveats
- Mob banners were not added for the new mobs.
- Nothing was compiled or play-tested by me. Expect to tune HP, damage and attack timings.


## 0.4.5 - Celestial Reforging
- Celestial Boss Bar for every boss (see BOSSBAR_NOTES.md).
- Redesigned Celestial Energy bar and hybrid class fixes (see HYBRID_CLASS_NOTES.md).
- First batch of the item sprite review: weak sprites redrawn, the rest kept. Armor is planned for the next batch.
