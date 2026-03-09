// ============================================================
// ShieldEffect.cs
// Contoh implementasi IStatusEffect: Shield.
// Menyerap sejumlah damage sebelum HP berkurang.
// ============================================================

using UnityEngine;
using RPG.Combat;

namespace RPG.StatusEffects
{
    public class ShieldEffect : IStatusEffect
    {
        public string EffectId  => "shield";
        public bool   IsExpired => _shieldHP <= 0 || _remainingTurns <= 0;

        private int _shieldHP;
        private int _remainingTurns;

        public ShieldEffect(int shieldHP, int duration)
        {
            _shieldHP       = shieldHP;
            _remainingTurns = duration;
        }

        public void OnApply(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Shield aktif ({_shieldHP} HP, {_remainingTurns} turn).");
        }

        public void OnTurnStart(CombatEntity owner) { }

        public void OnTurnEnd(CombatEntity owner)
        {
            _remainingTurns--;
        }

        public void OnTakeDamage(CombatEntity owner, ref DamageData damage)
        {
            if (_shieldHP <= 0) return;

            int absorbed = Mathf.Min(_shieldHP, damage.amount);
            _shieldHP    -= absorbed;
            damage.amount -= absorbed;

            Debug.Log($"[{owner.EntityName}] Shield menyerap {absorbed} damage. Shield HP tersisa: {_shieldHP}.");

            if (_shieldHP <= 0)
                Debug.Log($"[{owner.EntityName}] Shield hancur!");
        }

        public void OnRemove(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Shield hilang.");
        }
    }
}

// ── Data Asset ───────────────────────────────────────────────

namespace RPG.Data
{
    [UnityEngine.CreateAssetMenu(menuName = "RPG/StatusEffect/Shield", fileName = "ShieldEffectData")]
    public class ShieldEffectData : StatusEffectData
    {
        public int shieldHP = 50;

        public override Combat.IStatusEffect CreateEffect()
            => new StatusEffects.ShieldEffect(shieldHP, duration);
    }
}
