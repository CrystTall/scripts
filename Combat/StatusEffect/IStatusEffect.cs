// ============================================================
// IStatusEffect.cs
// Interface untuk semua status effect (buff/debuff).
// ============================================================

namespace RPG.Combat
{
    public interface IStatusEffect
    {
        string EffectId   { get; }
        StatusEffectCategory Category { get; }

        EffectStackType StackType { get; }
        bool   IsExpired  { get; }

        /// <summary>Dipanggil saat effect pertama kali diterapkan.</summary>
        void OnApply(CombatEntity owner);

        /// <summary>Dipanggil setiap awal giliran entity.</summary>
        void OnTurnStart(CombatEntity owner);

        /// <summary>Dipanggil setiap akhir giliran entity.</summary>
        void OnTurnEnd(CombatEntity owner);

        /// <summary>Memodifikasi damage masuk.</summary>
        void OnTakeDamage(CombatEntity owner, ref DamageData damage);

        /// <summary>Dipanggil saat effect dihapus (habis / di-dispel).</summary>
        void OnRemove(CombatEntity owner);
    }
}
