# Melee/Magic Hybrid Class — Updates 0.4.4 and 0.4.5

Class yang sudah ada (`MeleeMagicDamageClass`) TIDAK diganti; hanya diperluas.

## Celestial Energy (Common/Hybrid/HybridPlayer.cs)
- Hit senjata hybrid mengisi Energy 0–100: ayunan fisik +7, proyektil sihir +3, kritis +2.
- Energy penuh -> hit berikutnya melepas Celestial Burst (ledakan, damage = damage hit) + buff Celestial Surge 6 dtk
  (+12% damage hybrid, +15% attack speed, -25% mana cost).
- Energy turun perlahan 4 dtk setelah hit terakhir. Tidak terisi saat Surge aktif. Reset saat respawn.
- Bar Energy ditampilkan di atas kepala pemain lokal (Common/Hybrid/HybridUISystem.cs).
- Energy hanya disimpan di client pemilik (tidak perlu sync); proyektil & buff disinkronkan oleh Terraria.

## Senjata (9)
| Senjata | Tier | Mekanik |
|---|---|---|
| Twilight Twinblades | Pre-HM awal | Ayunan bergantian fisik / sihir (5 mana, Hybrid Wave) |
| Moonsilver Arc Saber | Pre-HM awal | Hit memantulkan gema bulan ke musuh terdekat lain |
| Meteorbreaker Maul | Pre-HM (meteorit) | Berat, energi x2, kritis meledakkan meteor kecil |
| Starweaver Gladius | Pre-HM (Celestite) | Combo 3 ayunan, penutup melepas 3 Hybrid Wave (6 mana), energi x0.75 |
| Shardburst Cutlass | Pre-HM (Celestite) | Hit ke-3 memecah kristal jadi ledakan |
| Auroracite Prism Glaive | HM (Auroracite) | Jumlah Hybrid Wave naik sesuai hit beruntun (maks 3) |
| Umbralite Eclipse Edge | HM (Umbralite) | Klik kanan Phase Dash (20 energi), energi x1.2 |
| Astralite Phase Saber | HM (Astralite) | Klik kanan Starlance (12 mana); 30 energi menambah gelombang besar |
| Celestial Surgeblade | HM (Astralite) | Saat Surge, tiap ayunan melepas 3 bintang pengejar, energi x1.3 |

## Aksesori (11)
Resonance Band (energi +25%, dmg +4%), Duelist's Sigil (crit +4%, bonus energi saat bergantian fisik/sihir),
Starwarden Gauntlet (defense +5 saat musuh dekat, pukulan fisik pulihkan 4 mana), Lunar Whetstone (Burst +50%),
Starstep Anklet (kecepatan lari setelah hit), Aegis of Glimmer (defense bersyarat energi/Surge),
Astral Conduit (energi +40%, Surge +3 dtk, decay lambat), Stellar Rhythm Charm (Rhythm hingga 5 stack x 3% dmg),
Astral Overflow Prism (energi >= 40 setelah Surge), Eclipse Resolve Sash (bonus saat boss hidup),
Twin Aspect Locket (-20% mana kemampuan hybrid, +40 mana maks).

Konsumabel: Stargazer's Tonic (+30% energi, +3% crit hybrid).

## Aturan anti-stacking
- Bonus Energy gain memakai nilai terbesar (kecuali bonus kondisional boss dari Eclipse Resolve Sash).
- Resonance Band dan Astral Conduit tidak bisa dipakai bersamaan.

## Catatan teknis
- Energy hanya disimpan di client pemilik (tidak perlu sync); proyektil dan buff disinkronkan oleh Terraria.
- Proyektil melee-style (flail, yoyo) dihitung sebagai hit "sihir" untuk pengisian energi.
- Phase Dash mengatur velocity pemain lokal selama 14 tick (posisi disinkronkan normal oleh Terraria).

## Checklist uji
1. Build tanpa error; semua item muncul dan bisa di-craft.
2. Energy bar terisi, Surge aktif, buff hilang setelah 6 dtk.
3. Phase Dash tidak membuat pemain tersangkut di blok; tidak ada fall damage setelah dash.
4. Prism Glaive: gelombang bertambah saat hit beruntun, kembali ke 1 setelah 2 dtk.
5. Surgeblade hanya menembak saat Surge.
6. Tooltip semua item sesuai perilaku; multiplayer: Surge dan ledakan terlihat pemain lain.


## 0.4.5 - audit and changes
### Damage class
`MeleeMagicDamageClass` inherits Generic, Melee and Magic fully. This is the intended identity (melee and magic bonuses both apply, other classes do not).
tModLoader does not recurse through inheritance, so each class's modifiers are applied once and there is no double-dipping of damage.
Crit is the exception: Melee and Magic each add a base +4% in `SetDefaultStats`. The hybrid class now subtracts 4 in its own `SetDefaultStats` so its base crit equals that of a normal weapon.
VERIFY IN GAME: a hybrid weapon should show the same crit as a vanilla sword with the same `Item.crit`.

### Celestial Energy
- Per-weapon multipliers: `IHybridWeapon` for new weapons, `HybridEnergyTable` for old ones (Aethelred 1.5, Astralite Greatsword 1.4, Umbralite Reaper 1.2, Comet Sword Phase 2 1.1, Starfall Blade 0.9, Auroracite Sabre 0.85, Stellar Chakram 0.6, Celestite Yoyo 0.5, pickaxes and hamaxes 0.4).
- Anti-exploit: the same target gives energy at most once per 6 ticks for each attack kind (physical / magical), plus the existing 3-tick global cooldown.
- Surge cannot re-trigger while active. Energy is clamped to 0-100. The Surge length is stored for the UI.
- Critical hits still add +2 energy, applied once per hit.
- Energy is local to the owner client. Burst projectiles and the Surge buff are synchronized by Terraria.

### UI (Common/Hybrid/Assets/UI)
| File | Size | Use |
|---|---|---|
| CelestialEnergyFrame.png | 80x20 | Normal frame; channel x10-69, y6-13 |
| CelestialSurgeFrame.png | 80x20 | Gold frame drawn over the normal one during Surge |
| CelestialEnergyFill.png | 60x8 | Neutral fill, tinted by code |
| CelestialEnergyCrystal.png | 12x36 | Three 12x12 states: dim, bright, radiant |
Stages: 0-24% dim blue, 25-49% bright blue, 50-74% blue-white, 75-99% violet-blue with a light sweep, 100% pulsing radiant and a flash.
Surge: the fill shows the remaining Surge time in gold-white. A numeric readout was left out because it was not readable at this size.

### Not tested in game
Crit tooltip parity, energy balance after the multipliers, bar position at different zoom levels, multiplayer rendering.
