# Celestial Boss Bar - 0.4.5

## Cara kerja
- `Content/UI/CelestialGlobalBossBar.cs` adalah `GlobalBossBar`. tML memanggil `PreDraw` untuk SETIAP bar yang digambar
  lewat sistem boss bar (vanilla + mod). Mengembalikan `false` menggantikan gambar bawaan.
- HP, shield, ikon dan pemilihan boss tetap dari vanilla/tML (EoW, Twins, Moon Lord, Pilar, dll. tetap benar).
- `CelestialBossBarRenderer` menggambar: Back -> jejak damage -> Fill (tint menurut HP) -> Frame -> Glow (aksen tema) -> ikon -> nama -> angka (saat hover).
- `CelestialBossBarSystem` menggambar fade-out saat bar vanilla berhenti (boss mati/menghilang).
- Bar lama per-boss (`StellarGolemBossBar`, `AscendantBossBar`, `DuskbladeBossBar`) tetap ada; sekarang hanya menyuplai ikon.

## Tekstur (Content/UI/BossBar/)
| File | Ukuran | Isi |
|---|---|---|
| CelestialBossBarFrame.png | 512x64 | Frame; channel x56-455, y22-41 transparan |
| CelestialBossBarFill.png | 400x20 | Fill netral (abu-putih) yang di-tint oleh kode |
| CelestialBossBarBack.png | 400x20 | Latar channel kosong |
| CelestialBossBarGlow.png | 512x64 | Topeng permata/kristal; ditambahkan aditif dengan warna aksen boss |
Tidak ada tekstur "critical" (sesuai permintaan); HP kritis ditangani warna fill + denyut.

## Batasan
- Vanilla hanya melacak satu boss sekaligus, jadi hanya satu bar yang tampil (bar lama pun begitu).
- Bar vanilla yang tidak lewat `DrawFancyBar` (jika ada) tetap tampil bawaan.
- Belum diuji di game: periksa posisi ikon di soket, skala di resolusi kecil, dan boss multi-bagian.
