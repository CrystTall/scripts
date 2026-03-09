// ============================================================
// StunEffect.cs
// Contoh implementasi IStatusEffect: Stun.
// Target tidak bisa melakukan aksi selama effect aktif.
// ============================================================

using UnityEngine;
using RPG.Combat;

namespace RPG.StatusEffects
{
    public class StunEffect : IStatusEffect
    {
        public string EffectId  => "stun";
        public bool   IsExpired => _remainingTurns <= 0;

        private int _remainingTurns;

        public StunEffect(int duration)
        {
            _remainingTurns = duration;
        }

        public void OnApply(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Terkena Stun ({_remainingTurns} turn).");
        }

        public void OnTurnStart(CombatEntity owner)
        {
            // CombatManager / AI mengecek HasEffect("stun") sebelum memperbolehkan aksi
            Debug.Log($"[{owner.EntityName}] Ter-stun! Tidak bisa beraksi.");
            _remainingTurns--;
        }

        public void OnTurnEnd(CombatEntity owner) { }

        public void OnTakeDamage(CombatEntity owner, ref DamageData damage) { }

        public void OnRemove(CombatEntity owner)
        {
            Debug.Log($"[{owner.EntityName}] Stun hilang.");
        }
    }
}

// ── Data Asset ───────────────────────────────────────────────

namespace RPG.Data
{
    [UnityEngine.CreateAssetMenu(menuName = "RPG/StatusEffect/Stun", fileName = "StunEffectData")]
    public class StunEffectData : StatusEffectData
    {
        public override Combat.IStatusEffect CreateEffect()
            => new StatusEffects.StunEffect(duration);
    }
}
