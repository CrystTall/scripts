// ============================================================
// PoisonEffect.cs
// Contoh implementasi IStatusEffect: Poison.
// Mengurangi HP setiap akhir giliran.
// ============================================================

using UnityEngine;
using RPG.Combat;

namespace RPG.StatusEffects
{
    public class PoisonEffect : IStatusEffect
    {
        public string EffectId   => "poison";
        public bool   IsExpired  => _remainingTurns <= 0;

        private int _damagePerTurn;
        private int _remainingTurns;

        public PoisonEffect(int damagePerTurn, int duration)
        {
            _damagePerTurn  = damagePerTurn;
            _remainingTurns = duration;
        }

        public void OnApply(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Terkena Poison ({_remainingTurns} turn, {_damagePerTurn} dmg/turn).");
        }

        public void OnTurnStart(CombatEntity owner) { }

        public void OnTurnEnd(CombatEntity owner)
        {
            if (IsExpired) return;

            // True damage agar tidak diblok defense
            var dmg = new DamageData(_damagePerTurn, DamageType.True, null);
            owner.TakeDamage(dmg);
            Debug.Log($"[{owner.EntityName}] Poison tick: -{_damagePerTurn} HP.");

            _remainingTurns--;
        }

        public void OnTakeDamage(CombatEntity owner, ref DamageData damage) { }

        public void OnRemove(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Poison hilang.");
        }
    }
}

// ── Data Asset ───────────────────────────────────────────────

namespace RPG.Data
{
    [UnityEngine.CreateAssetMenu(menuName = "RPG/StatusEffect/Poison", fileName = "PoisonEffectData")]
    public class PoisonEffectData : StatusEffectData
    {
        public int damagePerTurn = 5;

        public override Combat.IStatusEffect CreateEffect()
            => new StatusEffects.PoisonEffect(damagePerTurn, duration);
    }
}
