// ============================================================
// CombatManager.cs  [tanpa namespace]
// Mengatur keseluruhan alur battle dari awal sampai akhir.
//
// ALUR:
//   StartBattle()
//     └─ BattleLoop (Coroutine)
//          ├─ OnTurnStart
//          ├─ Cek stun
//          ├─ Player: tunggu input UI
//          │   Enemy: AI.DecideAction
//          ├─ CombatAnimationDirector.PlaySkillAnimation
//          └─ OnTurnEnd → cek menang/kalah → NextTurn
// ============================================================

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using Animation;
using Entities;
using Combat.Core;

namespace Manager
{
    public class CombatManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CombatAnimationDirector _director;

        // ── State ─────────────────────────────────────────────────
        private List<CombatEntity> _all = new List<CombatEntity>();
        private List<Player> _players = new List<Player>();
        private List<Enemy> _enemies = new List<Enemy>();
        private TurnManager _turns = new TurnManager();

        public bool IsBattleOver { get; private set; }

        // ── Events ────────────────────────────────────────────────
        public event System.Action OnBattleStart;
        public event System.Action<bool> OnBattleEnd;
        public event System.Action<CombatEntity> OnTurnBegin;
        public event System.Action<CombatEntity> OnTurnFinish;

        // ── Pending skill dari player (diisi oleh UI) ─────────────
        private int _pendingSkillIndex = -1;
        private List<CombatEntity> _pendingTargets;
        private bool _playerActionReady;

        // ── Start ─────────────────────────────────────────────────

        public void StartBattle(List<Player> players, List<Enemy> enemies)
        {
            _players = players;
            _enemies = enemies;

            _all.Clear();
            _all.AddRange(players);
            _all.AddRange(enemies);

            foreach (var e in _all)
                e.OnDied += HandleEntityDied;

            IsBattleOver = false;
            _turns.BuildTurnOrder(_all);

            _director?.OnBattleStart();
            OnBattleStart?.Invoke();

            StartCoroutine(BattleLoop());
        }

        // ── Battle Loop ───────────────────────────────────────────

        private IEnumerator BattleLoop()
        {
            var current = _turns.CurrentEntity;

            while (!IsBattleOver)
            {
                if (current == null || !current.IsAlive)
                {
                    current = _turns.NextTurn();
                    continue;
                }

                // ── Awal giliran ──
                OnTurnBegin?.Invoke(current);
                _director?.OnTurnBegin(current);
                current.OnTurnStart();

                // ── Aksi ──
                if (!current.StatusEffects.HasEffect("stun"))
                {
                    if (current is Enemy enemy)
                    {
                        enemy.TakeTurn(_all);
                    }
                    else
                    {
                        // Player: tunggu input dari UI
                        _playerActionReady = false;
                        yield return new WaitUntil(() => _playerActionReady);

                        if (_pendingSkillIndex >= 0 && _pendingTargets != null)
                        {
                            var skill = current.Skills.GetSkill(_pendingSkillIndex);

                            if (_director != null && skill != null)
                            {
                                bool animDone = false;
                                yield return _director.PlaySkillAnimation(
                                    current, _pendingTargets, skill, () => animDone = true);
                                yield return new WaitUntil(() => animDone);
                            }

                            current.UseSkill(_pendingSkillIndex, _pendingTargets);
                        }
                    }
                }

                // ── Akhir giliran ──
                current.OnTurnEnd();
                _director?.OnTurnEnd(current);
                OnTurnFinish?.Invoke(current);

                CheckBattleEnd();
                if (IsBattleOver) yield break;

                yield return new WaitForSeconds(0.4f);
                current = _turns.NextTurn();
            }
        }

        // ── Input dari UI ─────────────────────────────────────────

        /// <summary>
        /// Dipanggil CombatUI setelah player memilih skill dan target.
        /// </summary>
        public void SubmitPlayerAction(int skillIndex, List<CombatEntity> targets)
        {
            _pendingSkillIndex = skillIndex;
            _pendingTargets = targets;
            _playerActionReady = true;
        }

        // ── Win/Lose ──────────────────────────────────────────────

        private void CheckBattleEnd()
        {
            if (_enemies.All(e => !e.IsAlive))
            {
                IsBattleOver = true;
                _director?.OnBattleEnd(true);
                OnBattleEnd?.Invoke(true);
                Debug.Log("[CombatManager] Player MENANG!");
            }
            else if (_players.All(p => !p.IsAlive))
            {
                IsBattleOver = true;
                _director?.OnBattleEnd(false);
                OnBattleEnd?.Invoke(false);
                Debug.Log("[CombatManager] GAME OVER.");
            }
        }

        // ── Death ─────────────────────────────────────────────────

        private void HandleEntityDied(CombatEntity entity)
        {
            if (entity is Enemy deadEnemy && _players.Count > 0)
            {
                _players[0].AddGold(deadEnemy.RewardGold);
                Debug.Log($"[CombatManager] +{deadEnemy.RewardGold} gold, +{deadEnemy.RewardExp} exp.");
            }
        }
    }
}