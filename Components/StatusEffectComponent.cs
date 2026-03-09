// ============================================================
// StatusEffectComponent.cs
// Mengelola semua status effect aktif pada entity.
// Mendukung stacking, overwrite, dan dispel.
// ============================================================
using Unity;
using System.Collections.Generic;
using RPG.Combat;
using Combat.Core;

namespace Components
{
    public class StatusEffectComponent
    {
        private readonly List<IStatusEffect> _effects = new List<IStatusEffect>();

        // --- Apply ---

        /// <summary>
        /// Tambahkan effect baru. Jika EffectId sama sudah ada,
        /// effect lama di-remove dulu (overwrite).
        /// </summary>
        public void ApplyEffect(CombatEntity owner, IStatusEffect effect)
        {
            // Hapus efek dengan ID sama jika ada
            RemoveById(owner, effect.EffectId);

            _effects.Add(effect);
            effect.OnApply(owner);
        }

        // --- Tick ---

        public void OnTurnStart(CombatEntity owner)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                _effects[i].OnTurnStart(owner);
                if (_effects[i].IsExpired)
                    ExpireEffect(owner, i);
            }
        }

        public void OnTurnEnd(CombatEntity owner)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                _effects[i].OnTurnEnd(owner);
                if (_effects[i].IsExpired)
                    ExpireEffect(owner, i);
            }
        }

        // --- Damage Pipeline ---

        public void ProcessIncomingDamage(CombatEntity owner, ref DamageData damage)
        {
            foreach (var effect in _effects)
                effect.OnTakeDamage(owner, ref damage);
        }

        // --- Queries ---

        public bool HasEffect(string effectId)
        {
            foreach (var e in _effects)
                if (e.EffectId == effectId) return true;
            return false;
        }

        // --- Remove ---

        public void RemoveById(CombatEntity owner, string effectId)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                if (_effects[i].EffectId == effectId)
                {
                    _effects[i].OnRemove(owner);
                    _effects.RemoveAt(i);
                }
            }
        }

        public void DispelAll(CombatEntity owner)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                _effects[i].OnRemove(owner);
            }
            _effects.Clear();
        }

        // --- Internal ---

        private void ExpireEffect(CombatEntity owner, int index)
        {
            _effects[index].OnRemove(owner);
            _effects.RemoveAt(index);
        }
    }
}
