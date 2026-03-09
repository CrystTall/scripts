// ============================================================
// Player.cs
// Entity player. Hanya berisi logika non-combat (inventory, dll).
// Semua logika combat ada di CombatEntity.
// ============================================================

using System.Collections.Generic;
using Combat.Core;
using Data;


namespace Entities
{
    public class Player : CombatEntity
    {
        // Slot untuk data non-combat
        public List<string> InventoryItems { get; private set; } = new List<string>();
        public int          Gold           { get; private set; }

        public void InitPlayer(Data.EntityData data)
        {
            base.Init(data);
        }

        public void AddGold(int amount)   => Gold += amount;
        public void SpendGold(int amount) => Gold = UnityEngine.Mathf.Max(0, Gold - amount);

        protected override void Die()
        {
            base.Die();
            // Game Over logic dipanggil di sini atau via event OnDied
        }
    }
}
