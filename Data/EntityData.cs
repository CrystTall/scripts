// ============================================================
// EntityData.cs
// Base ScriptableObject untuk semua unit.
// Buat asset baru via klik kanan > Create > RPG > Entity
// ============================================================

using UnityEngine;

namespace Data
{
    public class EntityData : ScriptableObject
    {
        [Header("Identitas")]
        public string entityName;

        [Header("Sprite & Visual")]
        /// <summary>
        /// Asset EntitySpriteData yang berisi semua sprite part
        /// untuk rig 2D karakter ini.
        /// Buat asset baru: klik kanan > Create > RPG/Animation/EntitySpriteData
        /// </summary>
        public EntitySpriteData spriteData;

        [Header("Stats Dasar")]
        public int baseHP = 100;
        public int baseAttack = 10;
        public int baseDefense = 5;
        public int baseSpeed = 10;

        [Header("Skills")]
        public SkillData[] skills;

        [Header("Passive Abilities")]
        public AbilityData[] abilities;
    }
}
