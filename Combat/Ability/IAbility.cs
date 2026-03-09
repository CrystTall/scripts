// ============================================================
// IAbility.cs
// Interface untuk semua passive ability yang dimiliki entity.
// ============================================================

using Combat.Core;
using Combat.Damage;

namespace Combat.Ability
{
    public interface IAbility
    {
        /// <summary>Dipanggil saat giliran entity dimulai.</summary>
        void OnTurnStart(CombatEntity owner);

        /// <summary>Dipanggil saat entity menerima damage (bisa modifikasi nilai).</summary>
        void OnTakeDamage(CombatEntity owner, ref DamageData damage);

        /// <summary>Dipanggil saat entity mengeluarkan damage (bisa modifikasi nilai).</summary>
        void OnDealDamage(CombatEntity owner, ref DamageData damage);

        /// <summary>Dipanggil tepat sebelum entity mati (bisa mencegah kematian).</summary>
        /// <returns>True jika kematian dibatalkan (misal: Revive).</returns>
        bool OnDeath(CombatEntity owner);

        /// <summary>Dipanggil saat giliran entity berakhir.</summary>
        void OnTurnEnd(CombatEntity owner);
    }
}
