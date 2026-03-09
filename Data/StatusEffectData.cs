// ============================================================
// StatusEffectData.cs
// Data asset untuk status effect.
// Sub-class menentukan jenis effect yang dibuat.
// ============================================================

using UnityEngine;
using RPG.Combat;

namespace Data
{
    public abstract class StatusEffectData : ScriptableObject
    {
        public string effectId;
        [TextArea] public string description;
        public int duration = 3; // dalam turn
        public abstract IStatusEffect CreateEffect();
    }
}
