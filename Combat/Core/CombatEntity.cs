// ============================================================
// CombatEntity.cs  [tanpa namespace]
// Base class untuk semua unit dalam battle.
// Semua logika combat ada di sini lewat component.
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Component;

namespace Combat.Core
{
    public abstract class CombatEntity
    {
        // ── Identitas ─────────────────────────────────────────────
        public string EntityName { get; protected set; }

        // ── Components ────────────────────────────────────────────
        public StatComponent Stats { get; private set; }
        public AbilityComponent Abilities { get; private set; }
        public StatusEffectComponent StatusEffects { get; private set; }
        public SkillComponent Skills { get; private set; }

        // ── State ─────────────────────────────────────────────────
        public bool IsAlive => Stats.IsAlive;

        // ── Events ────────────────────────────────────────────────
        public event System.Action<CombatEntity, DamageData> OnDamageTaken;
        public event System.Action<CombatEntity> OnHealReceived;
        public event System.Action<CombatEntity> OnDied;

        // ── Init ──────────────────────────────────────────────────

        public void Init(EntityData data)
        {
            EntityName = data.entityName;
            Stats = new StatComponent(data);
            Abilities = new AbilityComponent(this, data.abilities);
            StatusEffects = new StatusEffectComponent();
            Skills = new SkillComponent(data.skills);
        }

        // ── Turn Flow ─────────────────────────────────────────────

        public virtual void OnTurnStart()
        {
            Abilities.OnTurnStart(this);
            StatusEffects.OnTurnStart(this);
        }

        public virtual void OnTurnEnd()
        {
            Abilities.OnTurnEnd(this);
            StatusEffects.OnTurnEnd(this);
            Skills.OnTurnEnd();
        }

        // ── Damage Pipeline ───────────────────────────────────────
        //
        // Urutan:
        //   1. Kurangi Defense (kecuali True damage)
        //   2. Ability memodifikasi (PhaseAbility, ReflectAbility, dll)
        //   3. StatusEffect memodifikasi (ShieldEffect, dll)
        //   4. Apply ke HP

        public void TakeDamage(DamageData damage)
        {
            if (!IsAlive) return;

            // 1. Defense reduction
            if (damage.type != DamageType.True)
                damage.amount = Mathf.Max(1, damage.amount - Stats.Defense);

            // 2. Abilities
            Abilities.ProcessIncomingDamage(this, ref damage);
            if (damage.isBlocked) return;

            // 3. Status Effects
            StatusEffects.ProcessIncomingDamage(this, ref damage);
            if (damage.isBlocked) return;

            // 4. Apply
            int finalDamage = damage.FinalAmount;
            Stats.ReduceHP(finalDamage);

            OnDamageTaken?.Invoke(this, damage);
            Debug.Log($"[{EntityName}] -{finalDamage} HP ({damage.type}). HP: {Stats.CurrentHP}/{Stats.MaxHP}");

            if (!IsAlive) HandleDeath();
        }

        // ── Heal ──────────────────────────────────────────────────

        public void Heal(int amount)
        {
            if (!IsAlive) return;
            Stats.RestoreHP(amount);
            OnHealReceived?.Invoke(this);
            Debug.Log($"[{EntityName}] +{amount} HP. HP: {Stats.CurrentHP}/{Stats.MaxHP}");
        }

        public void RestoreMP(int amount)
        {
            Stats.RestoreMP(amount);
            Debug.Log($"[{EntityName}] +{amount} MP. MP: {Stats.CurrentMP}/{Stats.MaxMP}");
        }

        // ── Skill ─────────────────────────────────────────────────

        public void UseSkill(int index, List<CombatEntity> targets)
        {
            if (!IsAlive) return;

            var skill = Skills.GetSkill(index);
            if (skill == null) return;

            // Cek & kurangi MP
            if (!Stats.HasEnoughMP(skill.mpCost))
            {
                Debug.LogWarning($"[{EntityName}] MP tidak cukup untuk {skill.skillName}.");
                return;
            }

            Stats.ReduceMP(skill.mpCost);
            Skills.UseSkill(this, index, targets);
        }

        // ── Death ─────────────────────────────────────────────────

        private void HandleDeath()
        {
            bool cancelled = Abilities.OnDeath(this);
            if (!cancelled) Die();
        }

        protected virtual void Die()
        {
            Debug.Log($"[{EntityName}] Mati.");
            OnDied?.Invoke(this);
        }
    }
}