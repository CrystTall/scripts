// ============================================================
// ReviveAbility.cs
// Passive ability: satu kali bisa bangkit dari kematian.
// ============================================================

using Combat.Core;
using Combat.Damage;
using UnityEngine;

namespace Combat.Ability
{
    public class ReviveAbility : IAbility
    {
        private bool  _used = false;
        private float _reviveHpPercent;

        public ReviveAbility(float reviveHpPercent = 0.3f)
        {
            _reviveHpPercent = reviveHpPercent;
        }

        public void OnTurnStart(CombatEntity owner) { }
        public void OnTurnEnd(CombatEntity owner)   { }
        public void OnTakeDamage(CombatEntity owner, ref DamageData damage) { }
        public void OnDealDamage(CombatEntity owner, ref DamageData damage) { }

        /// <summary>Batalkan kematian, pulihkan HP sebagian.</summary>
        public bool OnDeath(CombatEntity owner)
        {
            if (_used) return false;

            _used = true;
            int reviveHP = Mathf.RoundToInt(owner.Stats.MaxHP * _reviveHpPercent);
            owner.Stats.SetHP(reviveHP);

            Debug.Log($"[{owner.EntityName}] Revive! HP dipulihkan ke {reviveHP}.");
            return true; // Batalkan kematian
        }
    }
}

// ── Data Asset ───────────────────────────────────────────────

namespace Data
{
    [CreateAssetMenu(menuName = "RPG/Ability/Revive", fileName = "ReviveAbilityData")]
    public class ReviveAbilityData : AbilityData
    {
        [UnityEngine.Range(0.1f, 1f)]
        public float reviveHpPercent = 0.3f;

        public override Combat.IAbility CreateAbility()
            => new Abilities.ReviveAbility(reviveHpPercent);
    }
}
