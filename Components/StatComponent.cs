// ============================================================
// StatComponent.cs
// Menyimpan semua stat entity menggunakan enum stat.
// Base + bonus dipisah agar mudah dimodifikasi buff/equipment.
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Components
{
    public class StatComponent
    {
        // ── Base Stats ─────────────────────────────────────────
        private Dictionary<StatType, float> _baseStats =
            new Dictionary<StatType, float>();

        // ── Bonus Stats (buff, equipment, dll) ─────────────────
        private Dictionary<StatType, float> _bonusStats =
            new Dictionary<StatType, float>();

        // ── Runtime ────────────────────────────────────────────
        public int CurrentHP { get; private set; }
        public int CurrentMP { get; private set; }

        public int MaxHP { get; private set; }
        public int MaxMP { get; private set; }

        public bool IsAlive => CurrentHP > 0;

        public float HPPercent => GetStat(StatType.MaxHP) > 0
            ? CurrentHP / GetStat(StatType.MaxHP)
            : 0f;

        public float MPPercent => MaxMP > 0
            ? CurrentMP / MaxMP
            : 0f;

        // ── Constructor ────────────────────────────────────────
        public StatComponent(EntityData data)
        {
            SetBaseStat(StatType.MaxHP, data.baseHP);
            SetBaseStat(StatType.MaxMP, data.baseMP);

            SetBaseStat(StatType.PAttack, data.basePAttack);
            SetBaseStat(StatType.MAttack, data.baseMAttack);

            SetBaseStat(StatType.PDefense, data.basePDefense);
            SetBaseStat(StatType.MDefense, data.baseMDefense);

            SetBaseStat(StatType.Speed, data.baseSpeed);

            CurrentHP = Mathf.RoundToInt(GetStat(StatType.MaxHP));
            CurrentMP = Mathf.RoundToInt(GetStat(StatType.MaxMP));
        }

        // ── Stat Access ────────────────────────────────────────

        public float GetStat(StatType stat)
        {
            float baseValue = _baseStats.ContainsKey(stat) ? _baseStats[stat] : 0f;
            float bonusValue = _bonusStats.ContainsKey(stat) ? _bonusStats[stat] : 0f;

            return baseValue + bonusValue;
        }

        public int GetStatInt(StatType stat)
        {
            return Mathf.RoundToInt(GetStat(stat));
        }

        // ── Base Stat ──────────────────────────────────────────

        public void SetBaseStat(StatType stat, float value)
        {
            _baseStats[stat] = value;
        }

        // ── Bonus Stat (buff/equipment) ────────────────────────

        public void AddBonusStat(StatType stat, float value)
        {
            if (!_bonusStats.ContainsKey(stat))
                _bonusStats[stat] = 0;

            _bonusStats[stat] += value;
        }

        public void RemoveBonusStat(StatType stat, float value)
        {
            if (_bonusStats.ContainsKey(stat))
                _bonusStats[stat] -= value;
        }

        public void ClearBonusStat(StatType stat)
        {
            if (_bonusStats.ContainsKey(stat))
                _bonusStats[stat] = 0;
        }

        // ── HP ─────────────────────────────────────────────────

        public void ReduceHP(int amount)
        {
            CurrentHP = Mathf.Max(0, CurrentHP - amount);
        }

        public void RestoreHP(int amount)
        {
            CurrentHP = Mathf.Min(GetStatInt(StatType.MaxHP), CurrentHP + amount);
        }

        public void SetHP(int value)
        {
            CurrentHP = Mathf.Clamp(value, 0, GetStatInt(StatType.MaxHP));
        }

        // ── MP ─────────────────────────────────────────────────

        public void ReduceMP(int amount)
        {
            CurrentMP = Mathf.Max(0, CurrentMP - amount);
        }

        public void RestoreMP(int amount)
        {
            CurrentMP = Mathf.Min(MaxMP, CurrentMP + amount);
        }

        public bool HasEnoughMP(int cost) => CurrentMP >= cost;
    }
}