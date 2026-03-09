namespace Data
{
    [CreateAssetMenu(menuName = "Skill/Passive", fileName = "NewPassiveSkill")]
    public class PassiveSkillData : SkillData
    {
        [Header("Stat Bonus")]
        public StatType statType;
        public float value;

        [Header("Ability Logic")]
        public AbilityData ability; // opsional behaviour
    }
}