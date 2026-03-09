// ============================================================
// DamageData.cs
// Struktur data yang dibawa saat serangan terjadi.
// Dimodifikasi oleh pipeline sebelum HP dikurangi.
// ============================================================

namespace Combat.Damage
{

    public struct DamageData
    {
        public int      amount;
        public DamageType type;
        public bool     isCritical;
        public bool     isBlocked;    // Jika true, damage tidak diterapkan
        public CombatEntity source;   // Siapa yang menyerang

        public DamageData(int amount, DamageType type = DamageType.Physical, CombatEntity source = null)
        {
            this.amount     = amount;
            this.type       = type;
            this.source     = source;
            isCritical      = false;
        }
    }
}
