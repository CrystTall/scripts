// ============================================================
// SkillSettings.cs
// Enum dan config untuk animasi & VFX skill.
// Dipakai oleh SkillData dan CombatAnimationDirector.
// ============================================================



// ── Target Type ───────────────────────────────────────────────

using System;
using UnityEngine;

public enum SkillTargetType
{
    SingleEnemy,
    AllEnemies,
    MultipleEnemies,
    Self,
    SingleAlly,
    AllAllies,
    MultipleAllies
}

// ── Animation Type ────────────────────────────────────────────
// Menentukan bagaimana user bergerak saat menggunakan skill.

public enum SkillAnimationType
{
    Self,       // Buff / heal diri sendiri — tidak bergerak
    Melee,      // Maju ke arah target, serang, lalu kembali
    Ranged      // Tetap di tempat, cast animasi, kirim proyektil
}

// ── VFX Spawn Mode ────────────────────────────────────────────

public enum VFXSpawnMode
{
    Single,     // Satu VFX di target pertama
    EachTarget   // Satu VFX per target
}

// ── VFX Settings (serializable, dipakai dalam SkillData) ─────

[Serializable]
public class SkillVFXSettings
{
    [Tooltip("Key untuk SkillVFXPool. Contoh: fire_ball, heal_aura, lightning.\nKosongkan jika tidak pakai VFX.")]
    public string vfxKey;

    [Tooltip("Single = satu VFX untuk semua target. PerTarget = satu per target.")]
    public VFXSpawnMode SpawnMode = VFXSpawnMode.EachTarget;

    public bool HasVFX => !string.IsNullOrEmpty(vfxKey);
}

public enum ModifierType
{
    Flat,
    Percent
}

public class StatModifier
{
    public StatType statType;
    public ModifierType type;
    public float value;
}