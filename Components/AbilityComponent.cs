// ============================================================
// AbilityComponent.cs
// Mengelola semua passive ability yang dimiliki entity.
// ============================================================

using System.Collections.Generic;
using RPG.Combat;

namespace Components
{
    public class AbilityComponent
    {
        private readonly List<IAbility> _abilities = new List<IAbility>();

        public AbilityComponent(CombatEntity owner, Data.AbilityData[] abilityDatas)
        {
            if (abilityDatas == null) return;

            foreach (var data in abilityDatas)
            {
                if (data != null)
                    _abilities.Add(data.CreateAbility());
            }
        }

        public void OnTurnStart(CombatEntity owner)
        {
            foreach (var ab in _abilities)
                ab.OnTurnStart(owner);
        }

        public void OnTurnEnd(CombatEntity owner)
        {
            foreach (var ab in _abilities)
                ab.OnTurnEnd(owner);
        }

        /// <summary>Semua ability memodifikasi damage masuk secara berurutan.</summary>
        public void ProcessIncomingDamage(CombatEntity owner, ref DamageData damage)
        {
            foreach (var ab in _abilities)
                ab.OnTakeDamage(owner, ref damage);
        }

        /// <summary>Semua ability memodifikasi damage keluar secara berurutan.</summary>
        public void ProcessOutgoingDamage(CombatEntity owner, ref DamageData damage)
        {
            foreach (var ab in _abilities)
                ab.OnDealDamage(owner, ref damage);
        }

        /// <summary>
        /// Kembalikan true jika salah satu ability membatalkan kematian.
        /// </summary>
        public bool OnDeath(CombatEntity owner)
        {
            foreach (var ab in _abilities)
            {
                if (ab.OnDeath(owner))
                    return true; // Kematian dibatalkan
            }
            return false;
        }

        public void AddAbility(IAbility ability) => _abilities.Add(ability);
        public void RemoveAbility(IAbility ability) => _abilities.Remove(ability);
    }
}
