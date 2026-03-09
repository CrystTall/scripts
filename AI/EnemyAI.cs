// ============================================================
// IEnemyAI.cs
// Interface + implementasi dasar AI musuh.
// ============================================================

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Combat.Core;

namespace AI
{
    // ── Interface ─────────────────────────────────────────────

    public interface IEnemyAI
    {
        void DecideAction(CombatEntity self, List<CombatEntity> allEntities);
    }

    // ── Aggressive AI ─────────────────────────────────────────
    // Selalu serang target dengan HP terendah.

    public class AggressiveAI : IEnemyAI
    {
        public void DecideAction(CombatEntity self, List<CombatEntity> allEntities)
        {
            // Cari target yang bukan diri sendiri, masih hidup, dan bukan enemy
            var targets = allEntities
                .Where(e => e != self && e.IsAlive && !(e is Entities.Enemy))
                .OrderBy(e => e.Stats.CurrentHP)
                .ToList();

            if (targets.Count == 0) return;

            var target = targets[0]; // Target HP terendah

            // Cari skill terkuat yang tidak cooldown
            int bestSkill = -1;
            for (int i = 0; i < self.Skills.SkillCount; i++)
            {
                if (self.Skills.CanUseSkill(i))
                {
                    bestSkill = i;
                    break;
                }
            }

            if (bestSkill >= 0)
                self.UseSkill(bestSkill, new List<CombatEntity> { target });
            else
                Debug.Log($"[{self.EntityName}] Semua skill cooldown. Lewatkan giliran.");
        }
    }

    // ── Defensive AI ──────────────────────────────────────────
    // Jika HP < 50%, gunakan skill heal/shield. Jika tidak ada, serang.

    public class DefensiveAI : IEnemyAI
    {
        public void DecideAction(CombatEntity self, List<CombatEntity> allEntities)
        {
            // Cari skill self-target (index 0 diasumsikan heal/shield)
            // Logika lebih kompleks bisa dicek dari SkillData.targetType
            bool lowHP = self.Stats.HPPercent < 0.5f;

            if (lowHP && self.Skills.CanUseSkill(0))
            {
                self.UseSkill(0, new List<CombatEntity> { self });
                return;
            }

            // Fallback: serang
            var targets = allEntities
                .Where(e => e != self && e.IsAlive && !(e is Entities.Enemy))
                .ToList();

            if (targets.Count > 0)
                self.UseSkill(1, new List<CombatEntity> { targets[0] });
        }
    }

    // ── Support AI ────────────────────────────────────────────
    // Buff/heal ally dengan HP terendah.

    public class SupportAI : IEnemyAI
    {
        public void DecideAction(CombatEntity self, List<CombatEntity> allEntities)
        {
            var allies = allEntities
                .Where(e => e != self && e.IsAlive && e is Entities.Enemy)
                .OrderBy(e => e.Stats.HPPercent)
                .ToList();

            if (allies.Count > 0 && self.Skills.CanUseSkill(0))
            {
                self.UseSkill(0, new List<CombatEntity> { allies[0] });
            }
            else
            {
                // Fallback: serang musuh
                var targets = allEntities
                    .Where(e => e != self && e.IsAlive && !(e is Entities.Enemy))
                    .ToList();

                if (targets.Count > 0)
                    self.UseSkill(1, new List<CombatEntity> { targets[0] });
            }
        }
    }
}
