// ============================================================
// TurnManager.cs
// Mengelola urutan giliran berdasarkan Speed entity.
// Mendukung extra turn dan skip turn (stun).
// ============================================================

using System.Collections.Generic;
using System.Linq;
using Combat.Core;
using UnityEngine;

namespace Manager
{
    public class TurnManager
    {
        private List<CombatEntity> _turnOrder = new List<CombatEntity>();
        private int                _currentIndex = 0;

        public CombatEntity CurrentEntity => _turnOrder.Count > 0
            ? _turnOrder[_currentIndex]
            : null;

        /// <summary>Susun urutan turn berdasarkan Speed (descending).</summary>
        public void BuildTurnOrder(List<CombatEntity> entities)
        {
            _turnOrder = entities
                .Where(e => e.IsAlive)
                .OrderByDescending(e => e.Stats.Speed)
                .ToList();

            _currentIndex = 0;
            Debug.Log("[TurnManager] Urutan turn: " +
                string.Join(" → ", _turnOrder.Select(e => e.EntityName)));
        }

        /// <summary>Pindah ke entity berikutnya. Lewati yang sudah mati.</summary>
        public CombatEntity NextTurn()
        {
            // Hapus entity yang sudah mati dari urutan
            _turnOrder.RemoveAll(e => !e.IsAlive);

            if (_turnOrder.Count == 0) return null;

            _currentIndex = (_currentIndex + 1) % _turnOrder.Count;
            return _turnOrder[_currentIndex];
        }

        /// <summary>Cek apakah entity saat ini ter-stun.</summary>
        public bool IsCurrentEntityStunned()
        {
            return CurrentEntity?.StatusEffects.HasEffect("stun") ?? false;
        }
    }
}
