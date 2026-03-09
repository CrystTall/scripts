// ============================================================
// Enemy.cs
// Entity enemy. Dilengkapi AI reference untuk pengambilan keputusan.
// ============================================================

using System.Collections.Generic;
using Combat.Core;
Using AI;

namespace Entities
{
    public class Enemy : CombatEntity
    {
        private AI.IEnemyAI _ai;

        // Reward ketika enemy mati
        public int RewardExp  { get; private set; }
        public int RewardGold { get; private set; }

        public void InitEnemy(Data.EnemyData data)
        {
            base.Init(data);
            RewardExp  = data.rewardExp;
            RewardGold = data.rewardGold;
            _ai        = data.CreateAI();
        }

        /// <summary>Dipanggil oleh TurnManager saat giliran enemy tiba.</summary>
        public void TakeTurn(List<CombatEntity> allEntities)
        {
            if (!IsAlive) return;

            OnTurnStart();
            _ai?.DecideAction(this, allEntities);
            OnTurnEnd();
        }

        protected override void Die()
        {
            base.Die();
            // Reward diberikan melalui event OnDied yang didengarkan CombatManager
        }
    }
}
