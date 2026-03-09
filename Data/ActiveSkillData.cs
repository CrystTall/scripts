using System.Collections.Generic;
using UnityEngine;
using Combat;

namespace Data
{
    [CreateAssetMenu(menuName = "RPG/Skill/Active", fileName = "NewActiveSkill")]
    public class ActiveSkillData : SkillData
    {
        [Header("Penggunaan")]
        public int cooldown = 0;
        public int mpCost = 0;
        public SkillTargetType targetType = SkillTargetType.SingleEnemy;
        public int targetCount = 1;

        [Header("Damage")]
        public float damageMultiplier = 1f;
        public DamageType damageType = DamageType.Physical;

        [Header("Status Effect")]
        public StatusEffectData applyEffect;
        public float effectChance = 1f;

        [Header("Animasi")]
        public string vfxKey;
        public bool isMeleeAnimation = true;
        public float animationDuration = 0.6f;

        public void Execute(CombatEntity user, List<CombatEntity> targets)
        {
            foreach (var target in targets)
            {
                if (target == null || !target.IsAlive) continue;

                int damage = CombatResolver.ResolveDamage(user, target, this);

                var dmg = new DamageData(damage, damageType, user);

                target.TakeDamage(dmg);
            }
        }
    }
}