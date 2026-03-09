// ============================================================
// AbilityData.cs
// Data asset untuk passive ability.
// Sub-class ini menentukan ability apa yang dibuat.
// ============================================================

using UnityEngine;
using Combat;

namespace Data
{
    /// <summary>
    /// Base class. Extend ini untuk tiap jenis ability.
    /// Contoh: PhaseAbilityData, ReviveAbilityData, dll.
    /// </summary>
    public abstract class AbilityData : ScriptableObject
    {
        public string abilityName;
        [TextArea] public string description;

        /// <summary>Factory: buat runtime ability dari data ini.</summary>
        public abstract IAbility CreateAbility();
    }
}
