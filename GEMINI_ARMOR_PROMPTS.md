# Prompt Gemini: sprite armor Dawnstone / Moonsilver / Auroracite

Cara pakai: di Gemini, lampirkan gambar referensi yang disebut di tiap prompt, lalu tempel prompt-nya.
Gemini paling akurat kalau diminta MENGEDIT sprite sheet yang dilampirkan (layout frame dipertahankan), bukan membuat dari nol.
Hasilnya bisa dikirim ke saya, nanti saya rapikan ke ukuran piksel yang tepat (nearest-neighbor) dan saya pasang ke mod.

Berkas referensi (di `Content/Items/PreHardmode/Armor/`):
- Ikon inventory: `<Set>Helm/Hood.png` (28x26), `<Set>Breastplate/Mail/Cuirass.png` (30x29), `<Set>Greaves/Boots.png` (28x31)
- Sheet dipakai pemain: `*_Head.png` (40x1120), `*_Body.png` (360x224), `*_Legs.png` (40x1120)

---

## Aturan umum (sudah ada di setiap prompt)
Terraria-style pixel art, blok piksel 2x2, outline gelap selektif, cahaya dari kiri-atas, 12-16 warna,
latar transparan, tanpa anti-aliasing, tanpa teks/watermark, tidak ada perubahan posisi frame.

---

## 1. Dawnstone Set (matahari terbit, emas-peach, armor plat)

PROMPT (lampirkan: DawnstoneHelm_Head.png, DawnstoneBreastplate_Body.png, DawnstoneGreaves_Legs.png, dan 3 ikon inventory):

```
Edit the attached Terraria armor sprite sheets. Keep every frame position, canvas size, pose, and silhouette proportions EXACTLY
as in the references, and keep the background fully transparent. Restyle the armor as the "Dawnstone Set": heavy sunrise-forged
plate armor in warm pale gold, peach and rose-gold, with sandstone-coloured crystal inlays and a small glowing sun emblem on the
chest. The helmet is a full open-face helm with a crown of short sun-ray spikes on top and a golden brow band. Shoulders have
rounded sun-disc pauldrons; the greaves have layered gold plates with rose-gold knee guards and a pale cream trim. Use a
Terraria pixel-art style: 2x2 pixel blocks, 1-block dark brown selective outline, 4 tone shading per material (light from the
top-left), 12-16 colours total, no anti-aliasing, no gradients, no text. Output three files: head sheet (40x1120, 20 frames of
40x56), body sheet (360x224), legs sheet (40x1120). Then also output three inventory icons on transparent background:
helmet 28x26, breastplate 30x29, greaves 28x31, drawn as the same armor pieces seen from the front in 3/4 view.
```

## 2. Moonsilver Set (bulan perak, biru-malam, jubah berlapis plat)

PROMPT (lampirkan: MoonsilverHood_Head.png, MoonsilverCuirass_Body.png, MoonsilverGreaves_Legs.png, dan 3 ikon inventory):

```
Edit the attached Terraria armor sprite sheets. Keep every frame position, canvas size, pose, and silhouette proportions EXACTLY
as in the references, and keep the background fully transparent. Restyle the armor as the "Moonsilver Set": a lunar assassin-mage
armor made of polished silver plates over deep navy cloth. The hood is a pointed cowl with a silver crescent-moon clasp at the
brow and a faint pale-blue glow under the hood. The cuirass has a silver chest plate with an engraved crescent, a navy tabard and
small glowing pale-blue rune dots. The greaves are navy trousers with silver shin plates and crescent knee caps. Palette: silver,
steel blue, midnight navy, ice-white highlights, one accent of pale cyan glow. Terraria pixel-art style: 2x2 pixel blocks,
1-block dark navy selective outline, 4 tone shading per material (light from the top-left), 12-16 colours total, no
anti-aliasing, no gradients, no text. Output three files: head sheet (40x1120, 20 frames of 40x56), body sheet (360x224), legs
sheet (40x1120). Then also output three inventory icons on transparent background: hood 28x26, cuirass 30x29, greaves 28x31, in
front 3/4 view.
```

## 3. Auroracite Set (aurora, hijau-teal-ungu, kristal es)

PROMPT (lampirkan: AuroraciteHood_Head.png, AuroraciteMail_Body.png, AuroraciteBoots_Legs.png, dan 3 ikon inventory):

```
Edit the attached Terraria armor sprite sheets. Keep every frame position, canvas size, pose, and silhouette proportions EXACTLY
as in the references, and keep the background fully transparent. Restyle the armor as the "Auroracite Set": frost-mage armor
grown from aurora crystal. Dark forest-green and charcoal cloth, with jagged emerald, teal and violet crystal shards growing
from the shoulders, hood crest and boot cuffs, and a luminous aurora gradient (green to teal to violet) running along the trim
and the chest gem. The hood has three small crystal spikes on top and a glowing teal face opening. The mail has crystal
shoulder spikes and a glowing diamond core on the chest. The boots are dark green with crystal ankle spikes and glowing teal
soles. Terraria pixel-art style: 2x2 pixel blocks, 1-block very dark green selective outline, 4 tone shading per material
(light from the top-left), 12-16 colours total, glow shown only with lighter pixels (no blur, no anti-aliasing, no text).
Output three files: head sheet (40x1120, 20 frames of 40x56), body sheet (360x224), legs sheet (40x1120). Then also output three
inventory icons on transparent background: hood 28x26, mail 30x29, boots 28x31, in front 3/4 view.
```

---

## Tips
- Kalau Gemini mengubah ukuran, tidak masalah: kirim saja hasilnya, saya skala ulang ke ukuran persis (nearest-neighbor).
- Kalau frame bergeser, tambahkan: "Do not move, crop, or re-space any frame. Each 40x56 cell must keep the character anchor at the same pixel."
- Mintalah satu file per permintaan agar hasil lebih konsisten (head dulu, lalu body, lalu legs).
