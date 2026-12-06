# Celestial Arsenal – Stellar Golem AI update

## Perubahan utama
- Menghapus jeda cooldown/idle ant serangan: setelah satu pola selesai, boss langsung memilih pola berikutnya.
- Fase 2 lebih agresif: boss bergerak lebih cepat, kontak lebih sakit, beam lebih cepat menyapu, orb lebih rapat dan lebih banyak, serta slam menghasilkan lebih banyak spike/shockwave/shard.
- Basic rush lebih cepat dan damage-nya meningkat di fase 2.
- Walk state dipersingkat agar boss lebih cepat menutup jarak dan memulai serangan.

## Bug yang diperbaiki / dicegah
1. **False slam impact di udara** – kondisi `Math.Abs(NPC.velocity.Y) < 0.1f` dapat bernilai true di puncak lompatan. Itu bisa membuat slam meledak sebelum menyentuh tanah. Sekarang impact mensyaratkan `NPC.collideY` dan gerakan turun.
2. **Beam membaca indeks NPC tanpa validasi** – beam sekarang memvalidasi indeks boss sebelum mengakses `Main.npc`, dan dihentikan jika boss tidak aktif, sedang mati, atau kabur.
3. **Fase 2 damage tidak konsisten** – damage kontak di walk/basic attack kini mengikuti multiplier fase 2.
4. **Rantai serangan** – semua akhir serangan memakai satu pemilih serangan yang sama sehingga transisi tidak bergantung pada cooldown panjang di walk state.

## Catatan pengujian
- Source sudah diperiksa secara statis untuk keseimbangan kurung kurawal dan alur AI.
- Build/compile tModLoader belum dapat dijalankan di lingkungan ini karena `dotnet` tidak tersedia dan arsip tidak menyertakan file project `.csproj`/workspace tModLoader.
- Disarankan tes di Single Player dan Host & Play: pastikan projectile tidak terduplikasi, fase 2 tersinkron, beam berhenti saat boss despawn, dan slam hanya memunculkan efek saat benar-benar mendarat.

## File yang diubah
- `Content/NPCs/Bosses/StellarGolem.cs`
- `Content/NPCs/Bosses/StellarBeamProjectile.cs`


## Stellar Golem follow-up update
- Boss begins a 60-tick dissolve/despawn animation when no living players remain; this is not a death and grants no loot.
- Added a dedicated boss-head texture slot (`StellarGolem_BossHead`) for map/boss UI icon rendering.
- Added Meteor Rain and Phase-2 Star Nova attacks, using existing shard/orb assets.
- Target selection now explicitly filters active, living players.
