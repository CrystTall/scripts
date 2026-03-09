using UnityEngine;
using Components;

namespace Combat.Damage
{
    public static class CombatResolver
    {
        public static int ResolveDamage(CombatEntity attacker, CombatEntity target, SkillData skill)
        {
            if skill.DamageType = skill.DamageType.Physical
            float attack = attacker.Stats.GetStat(StatType.Attack);
            float defense = target.Stats.GetStat(StatType.Defense);

            float damage = attack * skill.damageMultiplier;

            // Armor penetration
            float pen = attacker.Stats.GetStat(StatType.ArmorPenetration);
            defense = Mathf.Max(0, defense - pen);

            damage -= defense * 0.5f;

            // Hit check
            float accuracy = attacker.Stats.GetStat(StatType.Accuracy);
            float evasion = target.Stats.GetStat(StatType.Evasion);

            if (Random.value > accuracy - evasion)
                return 0; // miss

            // Crit
            float critChance = attacker.Stats.GetStat(StatType.CritChance);

            bool isCrit = Random.value <= critChance;

            if (isCrit)
            {
                float critDamage = attacker.Stats.GetStat(StatType.CritDamage);
                damage *= critDamage;
            }

            // Damage resist
            float resist = target.Stats.GetStat(StatType.DamageResist);
            damage *= (1f - resist);

            damage = Mathf.Max(1, damage);

            int finalDamage = Mathf.RoundToInt(damage);

            // Lifesteal
            float lifesteal = attacker.Stats.GetStat(StatType.LifeSteal);
            int heal = Mathf.RoundToInt(finalDamage * lifesteal);

            if (heal > 0)
                attacker.Stats.RestoreHP(heal);

            return finalDamage;
        }
    }
}