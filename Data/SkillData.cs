using UnityEngine;

namespace Data
{
    public abstract class SkillData : ScriptableObject
    {
        public string skillName;
        [TextArea] public string description;
    }
}