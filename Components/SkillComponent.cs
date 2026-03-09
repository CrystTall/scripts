// ============================================================
// SkillComponent.cs  [UPDATED — tanpa namespace]
// Mengelola skill aktif milik entity. Player & Enemy share ini.
// Cooldown di-tick tiap akhir giliran entity.
// ============================================================

using System.Collections.Generic;
using UnityEngine;

public class SkillComponent
{
    private readonly SkillData[] _skills;
    private readonly int[]       _cooldowns;

    public SkillComponent(SkillData[] skills)
    {
        _skills    = skills ?? new SkillData[0];
        _cooldowns = new int[_skills.Length];
    }

    // ── Cooldown ──────────────────────────────────────────────

    /// <summary>Tick semua cooldown turun 1 tiap akhir giliran.</summary>
    public void OnTurnEnd()
    {
        for (int i = 0; i < _cooldowns.Length; i++)
        {
            if (_cooldowns[i] > 0)
                _cooldowns[i]--;
        }
    }

    public bool CanUseSkill(int index)
    {
        if (index < 0 || index >= _skills.Length) return false;
        if (_skills[index] == null) return false;
        return _cooldowns[index] <= 0;
    }

    // ── Use ───────────────────────────────────────────────────

    /// <summary>
    /// Jalankan skill — delegate ke SkillData.Execute().
    /// Cooldown di-set setelah skill berhasil dipakai.
    /// </summary>
    public void UseSkill(CombatEntity user, int index, List<CombatEntity> targets)
    {
        if (!CanUseSkill(index))
        {
            Debug.LogWarning($"[SkillComponent] Skill {index} masih cooldown ({_cooldowns[index]} turn).");
            return;
        }

        var skill = _skills[index];
        skill.Execute(user, targets);

        _cooldowns[index] = skill.cooldown;
    }

    // ── Query ─────────────────────────────────────────────────

    public SkillData GetSkill(int index)    => _skills[index];
    public int       SkillCount             => _skills.Length;
    public int       GetCooldown(int index) => _cooldowns[index];
}