# Mob & Item Progression Update

## Mob spawn window
- Semua NPC di `Content/NPCs/Mobs` sekarang hanya dapat spawn setelah Stellar Golem dikalahkan.
- Spawn dihentikan setelah Moon Lord dikalahkan.
- Biome, waktu, dan kondisi spawn spesifik masing-masing mob tetap dipertahankan.

## Mob balance
- HP, defense, damage, dan value mob disesuaikan ke fase post-Golem.
- Serangan, pola AI, ukuran sprite, dan drop non-ore dipertahankan.

## Loot
- Drop item ore langsung dari seluruh mob di folder `Mobs` dihapus.
- Drop material lain, bar, equipment, dan item spesial tetap dipertahankan.

## Item folder
- `Content/Items/PreHardmode/`: item yang tetap berada di jalur pre-hardmode.
- `Content/Items/Hardmode/`: item hardmode, item Astralite/post-Golem, dan drop boss.
- File sprite PNG yang cocok ikut dipindahkan.
- Namespace C# dipertahankan agar referensi `ModContent.ItemType<T>()` dan localization tidak perlu diubah.
- Properti `Texture` pada item diarahkan ke lokasi sprite baru.

## Item balance
- Damage beberapa senjata pre-hardmode dinaikkan secara bertahap agar lebih relevan dengan progres materialnya.
- Rarity, recipe, dan tier pre-hardmode tidak diubah; item pre-hardmode tidak dipindahkan menjadi hardmode hanya karena damage dinaikkan.

## Catatan pengujian
Source sudah diaudit untuk memastikan seluruh mob mendapat gate spawn dan tidak lagi memiliki drop `*Ore`.
Build dan uji in-game tModLoader tetap perlu dijalankan di environment Terraria/tModLoader yang sesuai.
