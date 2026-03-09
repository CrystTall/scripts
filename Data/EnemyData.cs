// ============================================================
// EnemyData.cs
// ScriptableObject khusus enemy, extend EntityData.
// Buat asset: klik kanan > Create > RPG > Enemy
// ============================================================

using UnityEngine;

namespace Data
{
    [CreateAssetMenu(menuName = "RPG/Enemy", fileName = "NewEnemy")]
    public class EnemyData : EntityData
    {
        [Header("Reward")]
        public int rewardExp;
        public int rewardGold;

        [Header("AI")]
        public EnemyAIType aiType = EnemyAIType.Aggressive;

        /// <summary>Factory: buat instance AI berdasarkan tipe.</summary>
        public AI.IEnemyAI CreateAI()
        {
            switch (aiType)
            {
                case EnemyAIType.Aggressive: return new AI.AggressiveAI();
                case EnemyAIType.Defensive:  return new AI.DefensiveAI();
                case EnemyAIType.Support:    return new AI.SupportAI();
                default:                     return new AI.AggressiveAI();
            }
        }
    }

    public enum EnemyAIType
    {
        Aggressive,
        Defensive,
        Support
    }
}
