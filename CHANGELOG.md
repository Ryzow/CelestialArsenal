# Update 0.4.5 - Celestial Reforging

## 1. Item Sprite Overhaul (batch 1)
Every item sprite was reviewed. Most of the existing art already followed one consistent style (dark outline, 3-tone shading, dotted highlight, gold fittings), so only the weakest sprites were redrawn, at identical sizes and paths:
- Mini-boss materials: Guardian Sunstone, Meteor Splinter, Sentinel Prism, Wraith Stardust and Shade Essence now have their own silhouettes instead of one generic gem shape each.
- Rimeguard Charm: a silver frost pendant with an ice crystal on a chain.
- Materials: Guardian Core, Husk Core, Starbound Gel and Crawler Shell.
- All 9 weapons, 11 accessories, the Stargazer's Tonic and the two buffs added in 0.4.4 already use the existing palettes.
- Armor (inventory icons and worn sheets) was not changed in this batch.

## 2. Melee/Magic Class Improvements
- Hybrid weapons no longer get a doubled base crit chance. The class inherits both melee and magic crit, and each of those carries a base bonus, so it is now cancelled once. Please compare a hybrid weapon's crit tooltip with a normal sword in game.
- Energy per hit now depends on the weapon type: heavy weapons (Aethelred Greatblade, Astralite Greatsword, Umbralite Reaper) give more, fast weapons give less, yoyos and chakrams give much less, and pickaxes give very little.
- One target can no longer give energy twice for the same kind of attack within 6 ticks, which stops piercing waves and fast yoyos from filling the bar.
- Celestial Surge cannot be triggered again while it is active, and the energy value is clamped between 0 and 100.
- The Surge duration is stored so the bar can show the remaining time.

## 3. Celestial Energy UI Redesign
- New ornate frame (80x20) with a crescent, a star, corner shards, a crystal socket and 25/50/75% charge marks.
- Fill color follows the charge: dim blue, bright blue, blue-white, violet-blue with a moving light sweep, and a pulsing radiant color at 100%.
- A central crystal has three states: dim, bright and radiant.
- At 100% the bar flashes and sparks fly from the crystal.
- During Celestial Surge the bar switches to a gold frame and gold-white fill, shows the remaining Surge time, pulses, and returns to normal when Surge ends.
- The bar fades in and out, hides while dead or when the UI is hidden, and can be turned off with the new "Celestial Energy bar" client option.

## 4. Technical Improvements
- The energy bar loads four dedicated textures once and draws with no per-frame allocations.
- Added a client option for the energy bar.

## 5. Bug Fixes
The following were found by auditing the code. They have not been tested in game yet:
- Doubled base crit chance on hybrid weapons.
- Energy farming with piercing waves and yoyos.
- Possible repeated Surge trigger.

## Also in 0.4.5: Celestial Boss Bar
A new boss health bar for every boss: Celestial Arsenal bosses, mini-bosses and the original Terraria bosses.
- Pixel-art frame with a boss icon socket on the left, a star ornament on the right, a clean transparent channel and separate Back and Fill textures. The fill is drawn by code, so it can never overflow the frame.
- Fill color follows health: full (theme color), medium (blue-white), low (violet, then crimson), critical (red, with a soft pulse). A pale trail shows recent damage.
- Smooth fill transitions, fade-in when a fight starts and fade-out when the boss dies or leaves.
- Boss name above the bar. Hover over the bar to see exact health numbers. Shield (Lunar Pillars) shows as a silver strip.
- The bar scales down on narrow screens.
- Boss themes for Stellar Golem, Ascendant, Dawnstone Guardian, Frostlight Sentinel, Nova Wraith, Starfall Archer, Umbral Shade and Duskblade Knight. Other bosses use the default celestial blue.
- Health, shield and tracked boss still come from the vanilla boss bar system, so multi-part bosses keep working.
- Client config: "Celestial boss bar" turns the new bar off, "Show boss name on the bar" hides the name.

# Update 0.4.4 - Melee/Magic Hybrid Class

The melee/magic hybrid class now has its own mechanic. Full details and the test checklist are in `HYBRID_CLASS_NOTES.md`.

## Celestial Energy and Celestial Surge
- Every melee/magic hit builds Celestial Energy (0-100). Physical swings give more than magical projectiles; critical hits give a little extra.
- At 100 energy the next hit releases a Celestial Burst and starts Celestial Surge for 6 seconds: +12% melee/magic damage, +15% attack speed, -25% mana cost.
- An energy bar above the player shows the current charge. Energy fades slowly out of combat and resets on respawn.
- Weapons can scale energy gain: heavy weapons build more, fast weapons build less.
- All 15 existing hybrid weapons now say "Hits build Celestial Energy" in their tooltips.

## New weapons (9)
- Twilight Twinblades, Moonsilver Arc Saber, Meteorbreaker Maul, Starweaver Gladius, Shardburst Cutlass (Pre-Hardmode).
- Auroracite Prism Glaive, Umbralite Eclipse Edge, Astralite Phase Saber, Celestial Surgeblade (Hardmode).

## New accessories (11)
- Pre-Hardmode: Resonance Band, Duelist's Sigil, Starwarden Gauntlet, Lunar Whetstone, Starstep Anklet, Aegis of Glimmer.
- Hardmode: Astral Conduit, Stellar Rhythm Charm, Astral Overflow Prism, Eclipse Resolve Sash, Twin Aspect Locket.
- Bonuses that overlap use the highest value instead of stacking. Resonance Band and Astral Conduit cannot be worn together.

## New consumable
- Stargazer's Tonic (Pre-Hardmode): +30% energy gain and +3% melee/magic crit for 5 minutes.

## Sprites
- All new melee/magic sprites follow the existing art style (dark outline, 3-tone cel shading, dotted highlight stripe, gold guards and pommels, material palettes from Dawnstone, Moonsilver, Celestite, Auroracite, Umbralite and Astralite).

## Other
- Description audit: the localization files of 0.4.2 and the older copy were identical, and the newer workshop texts already describe the modular sprites, so nothing needed to be migrated. All melee/magic tooltip numbers were checked against the code (0 mismatches).

# Big Update 0.4.2 - Hardmode Dusk

The biggest update so far. Solarite, Auroracite and Umbralite move into Hardmode, every armor set gets class helmets, five monsters become mini bosses, and the Duskblade Knight arrives as a full Hardmode boss.

## 1. Solarite, Auroracite and Umbralite are now Hardmode
Progression stages (`Common/HardmodeProgression.cs`):

| Stage | Condition | Content |
|---|---|---|
| 1 | Hardmode starts | Solarite |
| 2 | Hardmode + first mechanical boss defeated | Auroracite |
| 3 | Hardmode + all three mechanical bosses defeated | Umbralite, Duskblade Knight |

### Ores
- **Solarite Ore** now generates when Hardmode begins (no longer at world creation). Needs pickaxe power 100.
- **Auroracite Ore** generates after the first mechanical boss falls (was: Eye of Cthulhu). Needs pickaxe power 110.
- **Umbralite Ore** generates after all three mechanical bosses fall (was: Skeletron). Needs pickaxe power 150.
- Worlds that already contain veins keep them; the higher pickaxe power requirement now applies to those veins.
- New announcement text for Solarite, and updated text for Auroracite and Umbralite.

### Crafting
- Solarite Bar is smelted at a Hellforge. Auroracite Bar and Umbralite Bar are smelted at an Adamantite/Titanium Forge.
- Solarite, Auroracite and Umbralite gear is crafted at a Mythril/Orichalcum Anvil (the Starforge Anvil recipes for Auroracite stay).
- Umbralite gear no longer uses pre-Hardmode comet drops. Crawler Shell -> Soul of Fright, Husk Core -> Soul of Sight, Wisp Essence -> Soul of Night.
- Pickaxes: Solarite Pickaxe 110, Auroracite Pickaxe 140, Umbralite Pickaxe 190 (hamaxe axe/hammer power doubled).
- All Solarite, Auroracite and Umbralite items have a higher rarity (Light Red, Pink, Light Purple) and a 4x sell value.

### Monsters (Hardmode only)
- **Solarite mobs** (Ashen Hound, Solar Scarab, Star Moth, Sunbaked Slime, Sunflare Wisp) now spawn only in Hardmode (they used to stop in Hardmode). Life x6, damage x2.4, defense +14, coin value x8. Sunflare Wisp bolts deal 52 damage.
- **Aurora Sprite** and **Frostlight Acolyte** (Auroracite materials) now spawn only after the first mechanical boss: 1100 / 1300 HP, defense 24 / 26, damage 62 / 66 at the start, scaling further with world progress.

### Item stats (all gear, accessories and set bonuses scaled up)
| Item | Before | Now |
|---|---|---|
| Solarite Blade / Sunflare Staff | 19 / 19 | 49 / 49 |
| Mothwing Bow / Fangedge / Ember Tome | 14 / 13 / 11 | 36 / 34 / 29 |
| Auroracite Sabre / Longbow / Familiar Staff | 24 / 21 / 17 | 67 / 59 / 48 |
| Umbralite Reaper | 40 | 96 |
| Solarite Helmet / Breastplate / Leggings (defense) | 4 / 5 / 4 | 7 / 9 / 7 |
| Auroracite Mail / Boots (defense) | 6 / 4 | 11 / 8 |
| Umbralite Greathelm / Plate / Greaves (defense) | 8 / 9 / 6 | 13 / 14 / 10 |
| Auroracite Prism / Shield (defense) | 2 / 4 | 4 / 8 |
- Armor and accessory bonuses (damage %, crit %, mana, mana cost, attack speed, movement speed, defense) are raised by 1.5-1.8x. Tooltips are updated to the same numbers.
- Set bonuses: Solarite +18% speed / +9% damage, Sunburst hits for 42 base damage; Auroracite +5 defense and +17% damage; Umbralite +6 defense and +16% damage below half health.
- Accessories: Fang Charm heals 8 (was 3), Ember Scroll restores 10 mana per hit (was 4), Carapace Band reflects at least 24 damage (was 5).

## 2. Armor class variants (28 new helmets)
- Each of the 7 sets (Dawnstone, Solarite, Moonsilver, Starfall, Auroracite, Comet, Umbralite) now has 1 body, 1 legs and 5 helmets: **Greathelm** (melee), **Spellhat** (mage), **Visor** (ranger), **Horned Mask** (summoner) and **Armet** (melee/magic hybrid).
- The original helmet of each set fills the slot that matches its art: Dawnstone Helm and Solarite Helmet = melee, Auroracite Hood = summoner, Moonsilver / Umbralite / Starfall / Comet hoods = hybrid.
- Each class has its own silhouette and its own inventory and equipped texture, and every set has its own motif (sun rays, crescents, flames, crystals, shadow shards, stars, comet tails).
- Helmet focus: melee = defense, melee damage, crit, speed; mage = magic damage, mana, crit, mana cost; ranger = ranged damage, crit, ammo saving; summoner = summon damage, minions, sentries; hybrid = melee/magic damage, crit, mana.
- Set bonuses now follow the helmet class (`ArmorSetHelper`, `ISetHelm`): the bonus damage, speed and proc effects apply to the class you wear. Starfall stars, Umbralite Shadowflame, Comet Meteor Burst and Solarite Sunburst all work with every helmet of their set.
- Bodies and legs are class neutral now (generic crit / damage instead of melee/magic only).
- Recipes follow the set tier. Comet helmets upgrade from the matching Starfall helmet at night. The Stargazer sells all Starfall helmets.

## 3. Hardmode mini bosses (rebuilt)
Dawnstone Guardian, Frostlight Sentinel, Nova Wraith, Starfall Archer and Umbral Shade were rebuilt: new frame-by-frame sprite sheets taken from the supplied reference art, **6 new attacks each (30 in total)**, four health stages, a death sequence, new drops, and individual Boss Checklist entries. Cometbound Ravager is unchanged.

| Mini boss | Progression | Appears | HP / def / dmg |
|---|---|---|---|
| Dawnstone Guardian | Early Hardmode | Dawnstone Idol, daytime, Hardmode (was pre-Hardmode) | 7200 / 18 / 52 |
| Frostlight Sentinel | Mid Hardmode | Snow biome, after the 1st mech boss | 8200 / 28 / 70 |
| Nova Wraith | Mid Hardmode | Sky / night surface, after the 1st mech boss | 11000 / 32 / 85 |
| Starfall Archer | Mid-Late Hardmode | Night surface, after 2 mech bosses | 10500 / 30 / 80 |
| Umbral Shade | Late Hardmode | Underground / night, after all 3 mech bosses | 16000 / 38 / 100 |

- **Attacks** - Dawnstone: Solar Slam, Flare Barrage, Dawn Beam, Sunburst, Ember Rain, Guardian Charge. Frostlight: Frost Volley, Freezing Nova, Icefall, Frost Beam, Glacial Seekers, Frozen Ground. Nova Wraith: Nova Explosion, Stellar Beam, Teleport Strike, Homing Stars, Energy Burst, Stellar Field. Starfall Archer: Precision Arrow, Meteor Arrow Barrage, Explosive Arrow, Arrow Rain, Tracking Arrow, Charged Celestial Arrow. Umbral Shade: Shadow Teleport Strike, Shadow Clones, Dark Barrage, Ambush, Shadow Dash Combination, Expanding Darkness.
- **Four stages** by health (100-70 / 70-40 / 40-20 / 20-0%): each unlocks harder attacks, combos and shorter pauses. Entering a stage plays a short roar (flash, dust ring, brief invulnerability) so the player can react.
- Every attack has a telegraph (pose, ground mark, aim line, charging ring), a cooldown and a recovery window. Hits flash red, dashes leave afterimages, and each boss collapses in a short death sequence before dying.
- **Sprites**: each boss is a modular rig of separate part PNGs (Dawnstone: head, body, 2 arms, 2 legs. Frostlight: the same plus a spear. Nova Wraith: head, body, 2 arms, tail. Starfall Archer: head, body, arms, bow, cape, 2 legs. Umbral Shade: head, body, arm, blade, tail) cut from the supplied reference art and animated around joint pivots, so the pose always matches the action (raised fists, spear thrust, bow aimed at the target, dash lean, hovering). The original frame sheets are kept in each boss' Reference folder. The parts were cut automatically from AI-generated images and may need hand polish.
- **Drops** - each boss drops a material and has a weapon and an accessory: Guardian Sunstone / Dawnforged Maul / Solar Aegis Ring, Sentinel Prism / Frostlight Glaive / Rimeguard Charm, Wraith Stardust / Nova Seeker Staff / Nova Heart Core, Meteor Splinter / Starfall Longbow / Celestial Quiver, Shade Essence / Umbral Fang / Shade Cloak. Existing drops (Dawn Shard, Dawnstone Band, Auroracite Prism, Starfall Blade, Astralite gear) were kept.
- Boss Checklist: five separate entries with spawn info, ordered by progression.

## 4. New boss: Duskblade Knight (rebuilt from scratch)
- Hardmode boss, available after **all three mechanical bosses**. Summon it at night with the **Duskblade Sigil** (12 Umbralite Bar, 10 Soul of Night, 6 Soul of Fright, 6 Soul of Sight at a Mythril/Orichalcum Anvil). It no longer spawns naturally.
- The old Duskblade Knight (a mini-boss style NPC with an 8-frame sprite sheet, three phases and eight attacks) was deleted and rewritten as a standalone boss with the same architecture as the Stellar Golem and Ascendant (state machine in `ai[]`, server-authoritative attacks, `SendExtraAI`).
- **New sprites**: drawn from the supplied front/side/back reference art. The knight is a modular rig of 11 separate part images (Cape, LegL, LegR, Body, Sword, ShoulderL, ArmL, ArmR, ShoulderR, Horns, Head) animated around joint pivots, so each part moves independently. Walk cycle, crouch, leap, kneel and slump poses, glowing cracks in phase 2, dash afterimages and a broken halo behind the helmet.
- **Dramatic entrance** (about 3 seconds, the player keeps control): the sky bleeds into dusk, dust spirals inward, the knight crashes in with a flash, a roar and a shockwave, and the title DUSKBLADE KNIGHT is shown. He cannot be hurt during the intro.
- **Phase 1 - Duskblade Awakening (above 50%)**: Shadow Slash (2 lunging slashes, each throws a dark crescent), Duskblade Dash (locked telegraph line, dash, follow-up slash), Eclipse Barrage (fan, ring, fan), Voidfall Strike (ground markers, then columns of void).
- **Phase 2 - Eclipse Ascension (below 50%)**: dramatic transition (he kneels, dust implodes, burst and shockwave ring, the dusk deepens, leftover projectiles are cleared and he cannot be hurt). Faster, and adds Eclipse Rend (dash, crescent fan, bolt ring, voidfall, return dash) and Void Collapse (leap, columns collapse inward, dive and shockwave). Slash gets a 3rd fanned swing, Dash becomes a double dash, Barrage becomes a spiral plus a homing fan, Voidfall gets a second wave.
- Every attack has a telegraph, a cooldown and a recovery window. 42000 HP, defense 40 (+6 in phase 2), contact damage 88. Boss bar with its own head icon, BossChecklist entry (progression 9.5). If all players die he fades away: no loot, not counted as defeated.
- **New attack and effect sprites**: ShadowSlash, DuskbladeDash, EclipseBarrage, VoidfallStrike, PhaseTransition, EclipseAura, SlashTrail, DashTrail, ImpactEffect, ChargingEffect (all in `Content/NPCs/Bosses/DuskbladeKnight/Assets`).
- Drops: Treasure Bag (Expert/Master), Umbralite Reaper, **Duskblade Crest** (accessory: +8% damage, +6% crit, +6 defense, -10% damage taken below half health), Umbralite Bars, Souls of Night and Fright, Greater Healing Potions.
- Note: the part sprites were cut automatically from an AI-generated reference sheet, so they may want hand polish.

## 5. New art from the supplied reference sheets
- Inventory art for the body, legs and original helmet of Dawnstone, Moonsilver, Solarite, Auroracite and Umbralite, and the five Solarite weapons (Solarite Blade, Fangedge, Sunflare Staff, Ember Tome, Mothwing Bow).
- Equipped body and legs sprites keep the vanilla frame layout and use the reference palettes, with a glow accent on the chest (and soles for Auroracite).
- 28 new helmet icons and 28 new 20-frame equipped head sheets.
- Starfall and Comet had no reference sheets, so their body and legs art is unchanged.

## 6. Previously undocumented content (now listed)
- **Solarite set**: Solarite Ore and Bar, Scarab Carapace, Hound Fang, Flare Essence, Moth Scale, Sun Gel, Radiant Alloy, Solarite Pickaxe and Hamaxe, Solarite armor, Solarite Blade, Fangedge, Sunflare Staff, Ember Tome, Mothwing Bow, Solar Emblem, Fang Charm, Ember Scroll, Carapace Band, Starmoth Wings, Sunbrew Potion, and five mobs.
- **Ores and tools**: Dawnstone, Moonsilver, Auroracite, Umbralite and Astralite Ore and Bar, with a pickaxe for each.
- **Armor**: Dawnstone, Moonsilver, Auroracite and Umbralite sets (previously only Starfall and Comet were listed).
- **Treasure Bags** for the Stellar Golem and the Ascendant, and **mob banners** for the Starbound Slime, Meteorite Crawler, Celestite Wisp and Comet Husk.
- **Localization** keys for set bonuses, boss intro messages and BossChecklist.

## 7. Technical notes
- New: `ArmorSetHelper`, `ISetHelm`, `HardmodeProgression`, `PostGolemDropCondition`, `DuskbladeSystem`, `DuskbladeBossBar`, four Duskblade projectile classes.
- `MiniBossMob` has two new hooks: `PickAttack` (phase based attack choice) and `AnnounceSpawn`.
- `DownedBossSystem.downedDuskbladeKnight` is saved and synced with the world.
- `CelestialArsenalPlayer.SetBonusClass` lets set procs follow the class of the helmet.
- This update was written without a compiler or in-game testing. Please report any build errors or balance issues.

## Earlier in 0.4.2
### Relics, head icons, early mobs and sprite pass
#### Relics (Master Mode)
- Stellar Golem Relic, Ascendant Relic and Dawnstone Guardian Relic: placeable 3x4 pedestal with a gold sculpture floating above it (same style as the ExampleMod relic). Each drops from its boss in Master Mode.
- Shared code in `Content/Tiles/Relics/BossRelicTile.cs` and `Content/Items/Relics/BossRelicItems.cs`. To add a relic for another boss: one tile class, one item class, `<Name>RelicFloat.png` (50x50), `<Name>Relic.png` (30x40), and a `MasterModeCommonDrop` in its loot.

#### Head icons
- Every mini-boss mob now has a `_Head_Boss.png` map / boss-bar icon (10 post-Golem mobs, 4 early mobs, Dawnstone Guardian).

#### Early mobs now last until the end of the game
- Dawnmote, Moonfang Prowler, Aurora Sprite and Frostlight Acolyte keep spawning after Skeletron and in Hardmode.
- Their HP, defense, damage and coin value scale with world progress (`MiniBossMob.ScaleWithProgress`): start stats at the beginning, end stats after Moon Lord, following the curve 0 / 4% / 10% / 18% / 38% / 52% / 66% / 84% / 100% at Eye, evil boss, Skeletron, Hardmode, mech boss, Plantera, Golem, Moon Lord.
  - Dawnmote 80 HP / def 4 / dmg 16 -> 1000 / 38 / 100
  - Moonfang Prowler 150 / 6 / 24 -> 1300 / 42 / 112
  - Aurora Sprite 200 / 6 / 26 -> 1250 / 40 / 105
  - Frostlight Acolyte 230 / 8 / 28 -> 1450 / 44 / 115
- Dawnstone Guardian rebalanced: 3400 HP, defense 12, contact damage 26 (was 2400 / 8 / 30).

#### Sprites redrawn with proper shading
- Starforge Anvil (vanilla-style anvil on a wooden stump), Dawn Shard, Moon Fang, Aurora Scale, Guardian Core, Auroracite Shield, Dawnstone Band, Moonsilver Pendant, Starfall Mantle, Ascendant Mantle.
- Dawnstone and Auroracite armor now keep the original Moonsilver / Starfall shading (Auroracite uses the Starfall shape in teal), staffs, bows, potions and buffs are recolors that keep their original shading.

## v0.4.0 - 2026-11-27 - Early pre-Hardmode progression
Adds the missing early game: armor, summoner and ranged gear, accessories, early mobs, a mini-boss, a night event and a crafting station. Everything here lives between world start and the defeat of Skeletron.

### New early mobs (EarlyMobs folder)
Same `MiniBossMob` framework as the post-Golem mobs, but small and active only before Skeletron is defeated and before Hardmode.

| Mob | Where / when | HP |
|---|---|---|
| Dawnmote | surface, day | 80 |
| Moonfang Prowler | caves | 150 |
| Aurora Sprite | surface, night, after Eye of Cthulhu (more common in Starfall Night) | 200 |
| Frostlight Acolyte | ice caves, after Eye of Cthulhu | 230 |

They drop the new non-ore materials: Dawn Shard, Moon Fang, Aurora Scale.

### Dawnstone Guardian (mini-boss, 2400 HP)
Summoned with a Dawnstone Idol during the day after the Eye of Cthulhu, before Hardmode. Four attacks, Enraged below 50% HP. Drops 2-3 Guardian Cores. Boss Checklist entry at 2.6.

### Starfall Night (event)
After the Eye of Cthulhu and before Skeletron, 1 in 5 nights. Falling stars on the surface, higher spawn rate, more Starbound Slimes and early mobs, enemies may drop Fallen Stars.

### New gear
- Armor: Dawnstone set (3/4/3, daytime bonus), Auroracite set (4/6/4, ranged and summoner bonus).
- Summoner: Moonsilver Wisp Staff (11), Auroracite Familiar Staff (17).
- Ranged: Moonsilver Repeater (14), Auroracite Longbow (21).
- Accessories (no mana): Dawnstone Band, Moonsilver Pendant, Auroracite Shield.
- Consumables: Dawnlight Draught, Moonsilver Flask.
- Starforge Anvil: crafting station for the new Auroracite gear and Guardian drops (counts as an Anvil).

### Changes
- Stargazer now moves in after the Eye of Cthulhu. Starfall Blade and Lance are sold at once; the Starfall armor, Charm and Starlight Elixir unlock after the Eater of Worlds / Brain of Cthulhu.
- Celestite no longer drops from Starbound Slime or Comet Husk before the evil boss (the ore does not exist yet).
- Evil-boss tier smoothing: Celestite Scepter 28 -> 26, Celestite Yoyo 30 -> 27, Starfall Flail 30 -> 27, Comet Sword 34 -> 31.
- Fixed a duplicate `PostGolemPreMoonLord` definition in `MiniBossMob.cs` that stopped the project from compiling.

## v0.3.5 - 2026-11-26 - Mob update
Ten new mini-boss mobs (8 frames, own attack sets), 5 new ores, 30 new items, 5 new Stellar Golem attacks and a sprite pass.

### 10 new mobs ("mini bosses" for Pre-Hardmode)
Every mob has an 8-frame sheet (0-1 idle, 2-5 move, 6 wind-up, 7 attack), a telegraph before each attack, its own attack list and an Enraged state below 50% HP (faster, shorter pauses, extra projectiles, a roar). They share `MiniBossMob` and `MobBoltProjectile`.

| Mob | Where / when | Attacks |
|---|---|---|
| Dawnling | surface, day | Spark Fan, Sundive |
| Moonstalker | caves | Pounce, Moon Howl, Rending Lunge |
| Frostlight Sentinel | ice caves, after Eye of Cthulhu | Prism Lance, Shard Burst, Cross Sweep |
| Aurora Drifter | surface, night, after Eye of Cthulhu | Ribbon Rain, Aurora Blink |
| Cometbound Ravager | surface, night, after the evil boss | Triple Rush, Meteor Call, Ground Pound |
| Starfall Archer | surface, night, after the evil boss | Volley, Marked Shot, Backflip Barrage |
| Umbral Shade | caves, after Skeletron | Blink Slash, Shadow Fan, Drain Ring |
| Duskblade Knight | caves, after Skeletron | Slash Combo, Guard Stance, Dusk Slam |
| Astral Warden | caves, after Stellar Golem | Orb Cage, Shard Spiral, Starfall Columns |
| Nova Wraith | sky or surface at night, after Stellar Golem | Comet Dive, Starburst, Blink Barrage |

They drop the matching new ores and bars, Fallen Stars and, rarely, the new weapons, accessories and Stellar Core.

### Added
- **5 new ores**, each with ore, bar, placeable tiles and its own world generation:
  Dawnstone and Moonsilver (new worlds, or on first load of an old world), Auroracite (after Eye of Cthulhu),
  Umbralite (after Skeletron), Astralite (after Stellar Golem). Celestite stays at the first evil boss.
- **5 pickaxes** (power 45 / 50 / 55 / 70 / 85), **7 weapons**, **2 armor sets**, **2 accessories**, a summon minion and a buff.
- `/celestialores [name|all]` test command.

### Stellar Golem
- 5 new attacks: Spike Wave (spikes run both ways), Shard Spiral (rotating bullet spiral), Starfall Curtain (falling stars with one safe gap, phase 2), Orb Cage (closing ring of orbs with a gap, phase 2), Triple Rush (three telegraphed dashes, phase 2).
- Phase 1 pool: Slam, Beam, Meteor Rain, Spike Wave, Shard Spiral. Phase 2 uses all 10.

### Sprites redrawn
- Starfall Mantle, Ascendant Mantle, Starfall Charm, Meteor Shell Amulet, Husk Core, Starbound Gel, Crawler Shell, Wisp Essence, Starlight Elixir, Ascendant Star Core, Fragments of Eternity, Astral Verdict.
- New swords lengthened and reshaped.

### Changed
- **Celestite Pickaxe sprite redrawn** from the new 20x20 (2x) pixel-art template; all new pickaxes use the same template.
- ModPlayer gained Umbralite set and Astralite Emblem effects.

## 0.3.3 - Phase 3 (below 25% HP)
- Every attack is greatly amplified in Phase 3: Judgment 6 slashes + crystal fans + back wave, Starfall 3 strikes with ring blasts and double shards, Dominion faster volley with 4 orb spirals, Supernova 5 waves of 32 orbs with shorter charge, Eruption +3 spikes per side and 7 blasts, Barrage nearly double density, Cyclone with 6 arms and a finishing orb nova, Rift Dash 4 dashes with dense mines, Backstep 9-shard fan. An announcement plays on entering Phase 3.

## 0.3.2
- Humanoid HP 320,000+ (min 300,000), damage x1.7 (x1.25 Phase 2, x1.35 desperate), defense +44 / +10 Phase 2 / +16 desperate.
- Below 25% HP: movement speed x2 relative to Phase 2.
- Rift Dash and Astral Judgment now aim straight at the player (full 2D) and travel much further.
- End of Eternity: echo walls from the arena edges (Phase 2 / desperate), chevron + lane-edge visuals, afterimages.

## 0.3.1 - Ascendant rebalance
- Humanoid Ascendant now gets its own end-game HP pool when it transforms (config `HumanoidLife`, default 280,000; x1.15 Expert, x1.3 Master, +40% per extra player), full health, defense +26, its own Phase 2 at 50% HP and a desperate third stage below 25% HP.
- 5 new moves: Backstep (movement), Rift Dash, Crystal Eruption, Meteor Barrage, Cyclone Cleave. All reuse existing projectiles.
- New sprites: Ascendant Treasure Bag (recolor of the Stellar bag) and Ascendant Mantle (redrawn from the Starfall Mantle style).

# Celestial Arsenal Changelog

## v0.2.4 - 2026-11-23
The first boss, the Stargazer town NPC, boss drops and sprite fixes from the new templates.

### Added
- **Stellar Golem (boss, pre-Hardmode).** A modular boss: its body is split into 8 parts (head, torso, two shoulders, two forearms, two legs) that are animated by code, so it moves much more than the sprite sheet frames alone.
  - Moves: idle breathing, walking with swinging legs and arms, slam, beam charge, orb barrage, a phase change roar and a shatter animation on death. Each part has its own pose per state.
  - **Phase 2** below 50% HP: the cracked, glowing parts replace the normal ones, a cyan aura appears and the golem moves faster.
  - **Attacks:** Crystal Slam (ground shockwaves and falling crystal shards), Star Beam (a warning line, then a beam from the chest core; it sweeps in phase 2) and, in phase 2, a Star Orb barrage.
  - **Starforged Beacon** summons it, only at night. 10 Celestite Bar, 6 Wisp Essence, 6 Husk Core and 3 Fallen Star at an Anvil.
- **Boss projectiles:** Stellar Shard, Stellar Orb, Stellar Shockwave (all 4-frame animations) and Stellar Beam.
- **Boss drops:**
  - **Treasure Bag** in Expert and Master mode.
  - **Aethelred's Greatblade** (two homing shards per swing), **Stellar Core Staff** (a core orb that bursts into six stars, 14 mana, configurable) and **Stellar Chakram** (boomerang that releases stars). One of the three drops.
  - **Heart of the Golem** accessory: +5 defense, +8% damage, +4% crit, +40 mana.
  - **Stellar Core** crafting material, and the **Stellar Golem Trophy**.
- **Stargazer** town NPC. Moves into town after the first evil boss falls. Sells Starfall gear, Starlight Elixir and Fallen Stars, throws stars to defend himself and has his own dialogue.
- Config option: mana per Stellar Core Staff shot.

### Changed
- **Comet Sword Awakened now also needs 6 Stellar Core**, so the boss is part of the progression.
- **Comet Boots** now show shoes on the character and use the real boots template (34x28 icon).

### Fixed
- Banner sheet resized to the correct 18x54 per banner.

### Notes
- The boss was written without in-game testing. Its speed, damage and the length of each attack are the first things to adjust.
- The party version of the Stargazer sprite and the boss map icon are not included yet.

## v0.2.3.1.1 (patch) - 2026-11-22
Bug fixes for the new enemies, a bigger Celestite world generation, banners and a placeable Celestite Bar.
Build version: 0.2.3.3 (tModLoader only accepts four numbers in `build.txt`).

### Fixed
- **Celestite Wisp and Comet Husk had their top cut off.** The sprites were re-extracted and now show the full body, including the Husk's head and blue flame.
- **Comet Husk and Meteorite Crawler only walked to the right.** They now always turn toward and chase the nearest player. Their sprites were mirrored so they face the right way.
- **Celestite craters were too small and sometimes showed no ore.** The center of the ore layer was being placed in empty air. Craters are now larger and lined with a thick layer of ore (see below).

### Added
- **Celestite Wisp teleport attack.** One in four energy bolts is purple. If it hits you, you are teleported to an open spot 7 to 17 blocks from the Wisp. You can never be placed inside blocks, in lava, behind walls, or more than 4 blocks lower than where you were, so you are not dropped underground.
- **Floating ore rings.** Small rings of Celestite ore (radius 4 to 6) now generate in the sky.
- **Mob banners** for the Starbound Slime, Meteorite Crawler, Celestite Wisp and Comet Husk. Banners drop after enough kills, can be placed, and give a damage bonus against that enemy.
- **Celestite Bar can now be placed** as a tile, like other bars.
- **`/celestite` chat command** that generates craters, veins and sky rings at any time, so worlds that already generated ore can be tested again.

### Changed
- **Celestite generation is much bigger.** Craters have a radius of 14 to 19 blocks (was 8 to 10) and a 3 to 5 block thick ore lining, with 5 to 8 craters per world (was 3 to 5). Underground veins are larger and doubled in number (35 to 70).
- **Celestite Wisps spawn much more often.** They now spawn near any area with enough Celestite ore, not only directly on the ore tile.
- The AI note was removed from the mod description.

## v0.2.3.2 - 2026-11-21
First mobs, eight new items and a full rebuild of the armor sprites from the real templates.

### Added
- **Four new enemies**, with 12-frame animations each (idle, movement, attack and hit):
  - **Starbound Slime:** night surface slime. Drops Starbound Gel, Fallen Star, sometimes Celestite Ore.
  - **Meteorite Crawler:** appears in the Meteorite biome and rarely underground. Drops Crawler Shell and Meteorite.
  - **Celestite Wisp:** floats near Celestite ore and fires energy bolts. Drops Wisp Essence and, rarely (1 in 25), the Starling Orb.
  - **Comet Husk:** night surface, after the Eye of Cthulhu. Drops Husk Core and Celestite Ore.
- **Four new materials** from those enemies: Starbound Gel, Crawler Shell, Wisp Essence, Husk Core.
- **Starfall Flail** (hybrid). Hits release a homing star. Starbound Gel, Celestite Bar, Fallen Star at an Anvil.
- **Celestite Scepter** (hybrid). Fires three homing crystal shards, costs 8 mana per shot (configurable). Celestite Bar, Wisp Essence, Fallen Star.
- **Celestite Pickaxe.** Pickaxe power 60. 12 Celestite Bar and 4 Fallen Star.
- **Comet Boots** (accessory). +12% movement speed, +2 defense and a trail of comet fire that burns enemies while running fast.
- **Starfall Mantle** (accessory). +20 max mana, +3 defense. Taking damage releases a ring of eight homing stars (8 second cooldown).
- **Meteor Shell Amulet** (accessory). +4 defense. With the Comet Set, Meteor Burst is ready again after 6 seconds instead of 10, and Meteor Shell lasts 8 seconds instead of 5.
- **Starlight Elixir** (potion). +10% melee/magic damage, +4 defense and faster mana regeneration for 8 minutes. Bottled Water, Fallen Star and Celestite Ore on placed bottles.
- **Starling Orb** (pet). A glowing 4-frame star that follows you and lights your way. Crafted from Wisp Essence, or dropped by the Celestite Wisp.
- New buffs: **Starlight** and **Starling**.
- New config option: mana per Celestite Scepter shot.

### Changed
- **Starfall Charm now gives +2 defense and Comet Core +3 defense**, so the hybrid accessories no longer only help with mana.
- All new items that relate to the melee/magic class also give defense.

### Fixed
- **Armor sprites rebuilt from the real tModLoader templates.**
  - The body sheet now uses the 360x224 piece layout (it was 40x1120, which is the wrong format), and the unused `_Arms` files were removed.
  - The Starfall Hood and Comet Hood now use the real hood sheet, so they bob correctly with the head while walking.
  - The hood eyes glow gold (Starfall) or cyan (Comet).

### Known notes
- Enemy death animations and the husk hit animation from the sprite sheet are not used yet. Enemies use dust effects on death.
- Flail and enemy behavior were written without in-game testing.

## v0.2.3.1 - 2026-11-20
New ore: Celestite. Pre-Hardmode progression now continues past the Brain of Cthulhu.

### Added
- **Celestite Ore** (new tile). Needs a pickaxe power of 55 (same as Demonite and Crimtane), glows blue, shines for Spelunker, and has its own map color. It merges with dirt.
- **Celestite Bar.** 5 Celestite Ore smelted in a Furnace.
- **Star Craters and veins.** After the first evil boss (Eater of Worlds or Brain of Cthulhu) is defeated, a message appears and Celestite is generated in the world:
  - Star Craters on the surface (3 on a small world, up to 5 on a large one), with ore lining the bottom.
  - Veins in the middle of the underground (20 to 40 depending on world size).
  - Worlds where that boss is already defeated get the ore the next time the world loads.
- **Celestite Yoyo** (hybrid melee/magic). While thrown it launches a homing star at nearby enemies every 75 ticks (uses star mana). Made from 12 Celestite Bar and 8 Fallen Star at an Anvil.

### Changed
- **Comet Sword and the whole Comet Set (Hood, Cuirass, Greaves, Core) now use Celestite Bars** and must be crafted at an Anvil **at night**:
  - Comet Sword: 8 Celestite Bar, 8 Meteorite Bar, 8 Fallen Star.
  - Comet Hood: Starfall Hood, 6 Celestite Bar, 4 Meteorite Bar.
  - Comet Cuirass: Starfall Cuirass, 10 Celestite Bar, 6 Meteorite Bar.
  - Comet Greaves: Starfall Greaves, 8 Celestite Bar, 5 Meteorite Bar.
  - Comet Core: Starfall Charm, 6 Celestite Bar, 4 Meteorite Bar.
- `build.txt`: author set to Ryrenn, version 0.2.3.1.

### Fixed
- Build error in Starfall Lance (missing `using Terraria.DataStructures;`).

## v0.2.3 - 2026-11-17
Special set bonuses, a better Comet Sword and a new upgrade path for the Comet Set.

### Added
- **Starfall Set bonus (rework).** +4 defense, and every 5th melee/magic hit calls two falling stars onto the target. The set also gives off a faint star dust aura.
- **Comet Set bonus (rework).** +6 defense. Taking damage unleashes a **Meteor Burst** around you (an explosion that damages and knocks back enemies) and grants **Meteor Shell**, a new buff that gives +12 defense for 5 seconds. The burst has a 10 second cooldown, and blue sparks around you show when it is ready.
- **Comet Rain (Comet Sword and Comet Sword Awakened).** Every third swing calls a rain of comets: 3 for the Comet Sword, 5 for the Awakened form.
- **Critical hit comets.** Critical hits from the sword swing call extra comets onto the target: 1 for the Comet Sword, 2 for the Awakened form.
- **Aftershock.** The giant meteor now drops 6 smaller comets around the crater after it explodes.
- New buff: **Meteor Shell**.

### Changed
- **Comet Set and Comet Core now need the matching Starfall item as an ingredient.** Comet Hood needs Starfall Hood, Comet Cuirass needs Starfall Cuirass, Comet Greaves needs Starfall Greaves and Comet Core needs Starfall Charm. They also need Meteorite Bars and an Anvil. Fallen Stars are no longer needed for these recipes.
- Every comet now explodes in a small area on impact instead of only hitting a single target.
- The old +5% damage on the Starfall set bonus and the 5% damage reduction on the Comet set bonus were replaced by the effects above.
- Tooltips and set bonus descriptions were rewritten to explain the new effects.

## v0.2.2 - 2026-11-16
Pre-Hardmode armor tier, balance pass and armor animation fix.

### Added
- **Comet Set** (Comet Hood, Comet Cuirass, Comet Greaves) made from Meteorite Bars. Defense 5 / 7 / 5.
  - Hood: +6% melee/magic damage, +40 max mana.
  - Cuirass: +5% melee/magic critical strike chance.
  - Greaves: +7% movement speed.
  - **Set bonus:** +6 defense and 5% less damage taken.
- **Comet Core** accessory: +7% melee/magic damage, +4% critical strike chance, +40 max mana.
- Support link added to the mod page and description.

### Changed (balance)
- **Mana costs raised** because the old values did not cost enough for a magic weapon. Defaults are now 5 mana per star (was 2), 12 per comet (was 6) and 100 for the giant meteor (was 60). Existing config files keep their saved values, so reset the config to see the new defaults.
- **Starfall Set bonus** now gives +4 defense (plus the existing +5% damage) instead of reducing mana cost, so the new mana costs stay meaningful.

### Fixed
- Armor sprites now follow the real player animation frames. The Greaves use the exact walking and jumping shapes of the tModLoader leg template, and the Hood and Cuirass now bob with the body while walking.

## v0.2.1 - 2026-11-15
Early game update: the first weapons, armor set and accessory for the melee/magic hybrid class.

### Added
- **Starfall Blade** (pre-boss sword). Each swing releases a homing star. Animated 4-frame sprite.
- **Starfall Lance** (pre-boss spear). Thrusts forward and launches a homing star from the tip. Animated 4-frame sprite.
- **Starfall Star** projectile with a 4-frame animation, gentle homing and a star dust trail.
- **Starfall Set** (Hood, Cuirass, Greaves). Defense 4 / 5 / 3.
  - Hood: +4% melee/magic damage, +20 max mana.
  - Cuirass: +4% melee/magic critical strike chance.
  - Greaves: +5% movement speed.
  - **Set bonus:** -15% mana cost (also applies to comets and stars) and +5% melee/magic damage.
- **Starfall Charm** accessory: +6% melee/magic damage, +3% critical strike chance, +20 max mana.
- Server config: **Mana per star** (default 2, 0 = free).
- All new items are crafted at an Anvil from Gold or Platinum Bars and Fallen Stars.

### Notes
- The armor sprites worn on the body are a first pass. The Greaves now have an approximate walking and jumping animation, but the Hood and Cuirass use a single pose for every frame (no sleeves, no walking bob), so small misalignments are possible. They will be improved in a later update.

## v0.2 - 2026-11-15

### Added
- **Mana cost.** Comets from left click now use mana (default 6 per comet; Comet Sword Awakened fires 2 comets per swing). The giant meteor uses 60 mana by default, paid when the meteor is released.
  - Mana reduction (Mana Flower, armor bonuses, etc.) is respected.
  - Using the sword no longer drinks mana potions automatically.
  - Mana regeneration is delayed after use, like other magic weapons.
  - Without enough mana you can still swing the sword, only the comets do not fall.
- **Giant meteor cooldown.** After a giant meteor is released there is an 8 second cooldown, shown in the HUD as the **Comet Recharge** buff with a countdown. A sound and sparkle play when it is ready. The buff cannot be cancelled with a right click.
- **Server config** (Settings > Mod Configuration > Celestial Arsenal): mana per comet, mana per giant meteor, and cooldown seconds. Set a value to 0 to make it free.
- **Client config** (Celestial Arsenal (Client)): turn **screen shake** on or off, and a **screen shake intensity** slider from 0 to 1. This only affects your own game.
- Tooltips now show the mana cost and cooldown, using the numbers from the config.
- Config options now have readable names and descriptions.

### Changed
- **Screen shake** now runs through one shared system instead of separate code in each projectile, so every shake follows the client config.
  - The giant meteor explosion, the charge release and small comet impacts all scale with the intensity slider.
  - Shake strength still fades with distance from the explosion.
  - No shake is created at all when the toggle is off or the intensity is 0, and never on a dedicated server.
- Comet Sword Awakened cannot start charging while on cooldown or when mana is lower than the meteor cost.
- If your mana runs out during a charge, the meteor fizzles instead of firing.

### Fixed
- Compile error ("CelestialArsenal does not contain a definition for Content") caused by the mod class having the same name as the mod namespace.

## v0.1 - Initial release
- **Comet Sword**: pre-Hardmode melee/magic hybrid sword that calls a comet from the sky with each swing.
- **Comet Sword Awakened**: Hardmode upgrade (Comet Sword + 12 Soul of Light + 2 Unicorn Horn at a Mythril or Orichalcum Anvil). Fires 2 comets, and holding right click charges a giant meteor.
- Hybrid melee/magic damage class that benefits from both melee and magic bonuses.
- Glowmask on both swords, animated comet projectile, and charge particle effects.
- Screen shake on explosions.

### Stellar Golem – Daybreak Enrage
- Stellar Golem remains active after sunrise instead of despawning.
- Daybreak Enrage progressively increases damage, defense, movement/projectile speed, and attack frequency throughout the day.
- Enrage state is synchronized in multiplayer and remains independent of the Phase 2 flag, preserving Phase 2 behavior.

## 0.3.2
- Stellar Golem sprite: legs no longer detach from the body while walking (hip overlap added, smaller swing, foot lift).
- Stellar Golem and Stellar Golem: Ascendant are now two separate bosses (own Boss Checklist entries, boss bar, drops, defeated flags).
- New item: Ascendant Sigil (needs the Stellar Golem defeated). The Ascendant rises from the husk of a Colossal body.
- Ascendant: new walk cycle, flight cycle with crystal wings; it flies whenever its target flies (wings, rocket boots, flying mounts).
- Config: option to disable the first-encounter survival event of the Ascendant.
