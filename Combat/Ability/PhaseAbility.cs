// ============================================================
// PhaseAbility.cs
// Passive ability boss: saat HP turun ke 50%, Attack 2x lipat.
// ============================================================

using UnityEngine;
using Combat.Core;
using Combat.Damage;

namespace Combat.Ability
{
    public class PhaseAbility : IAbility
    {
        private bool _triggered = false;
        private float _hpThreshold;
        private float _attackMultiplier;

        public PhaseAbility(float hpThreshold = 0.5f, float attackMultiplier = 2f)
        {
            _hpThreshold      = hpThreshold;
            _attackMultiplier = attackMultiplier;
        }

        public void OnTurnStart(CombatEntity owner) { }
        public void OnTurnEnd(CombatEntity owner)   { }
        public void OnDealDamage(CombatEntity owner, ref DamageData damage) { }

        public void OnTakeDamage(CombatEntity owner, ref DamageData damage)
        {
            if (_triggered) return;

            if (owner.Stats.HPPercent <= _hpThreshold)
            {
                _triggered = true;
                // Boost base attack langsung di stats
                owner.Stats.BonusAttack += Mathf.RoundToInt(owner.Stats.BaseAttack * (_attackMultiplier - 1f));
                Debug.Log($"[{owner.EntityName}] Phase 2! Attack meningkat drastis!");
            }
        }

        public bool OnDeath(CombatEntity owner) => false; // Tidak batalkan kematian
    }
}

// ── Data Asset ───────────────────────────────────────────────

namespace Data
{
    [CreateAssetMenu(menuName = "RPG/Ability/Phase", fileName = "PhaseAbilityData")]
    public class PhaseAbilityData : AbilityData
    {
        public float hpThreshold      = 0.5f;
        public float attackMultiplier = 2f;

        public override Combat.IAbility CreateAbility()
            => new Abilities.PhaseAbility(hpThreshold, attackMultiplier);
    }
}
