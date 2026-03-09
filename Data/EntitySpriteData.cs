// ============================================================
// EntitySpriteData.cs
// ScriptableObject yang menyimpan SEMUA sprite untuk satu entity.
// Rig animasi sama untuk semua entity — hanya data ini yang beda.
//
// CARA KERJA:
//   1 Prefab rig (EntityRig) dipakai semua karakter.
//   Setiap entity baru cukup buat asset EntitySpriteData baru
//   dan isi sprite-spritenya. Tidak perlu prefab baru.
//
// Cara buat asset baru:
//   Klik kanan > Create > RPG/Animation/EntitySpriteData
// ============================================================

using UnityEngine;

namespace Data
{
    [CreateAssetMenu(menuName = "RPG/Animation/EntitySpriteData", fileName = "NewEntitySprites")]
    public class EntitySpriteData : ScriptableObject
    {
        [Header("Identitas")]
        public string entityDisplayName;

        // ── Body Parts (untuk 2D Rigging) ──────────────────────
        // Setiap field di bawah adalah satu bone/part pada rig.
        // Nama field HARUS sama dengan nama SpriteResolver
        // di dalam prefab rig.

        [Header("Body Parts — wajib diisi")]
        public Sprite head;
        public Sprite torso;
        public Sprite armRight;
        public Sprite armLeft;
        public Sprite handRight;
        public Sprite handLeft;
        public Sprite legRight;
        public Sprite legLeft;
        public Sprite footRight;
        public Sprite footLeft;

        [Header("Body Parts — opsional (bisa null)")]
        public Sprite tail;         // Untuk monster berekor
        public Sprite wing;         // Untuk makhluk bersayap
        public Sprite weapon;       // Sprite senjata di tangan kanan
        public Sprite shield;       // Sprite tameng di tangan kiri
        public Sprite hair;         // Rambut / mahkota / topi
        public Sprite cape;         // Jubah / mantel

        [Header("Warna Tint")]
        public Color bodyTint   = Color.white;  // Tint keseluruhan body
        public Color shadowTint = new Color(0, 0, 0, 0.3f);

        [Header("Skala & Flip")]
        public Vector3 localScale  = Vector3.one;
        public bool    flipX       = false;     // Flip seluruh rig (enemy menghadap kiri)

        [Header("Offset Posisi di Battle")]
        public Vector2 battleOffset = Vector2.zero; // Posisi relatif di slot battle
    }
}
