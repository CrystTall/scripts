// ============================================================
// CombatAnimationDirector.cs  [tanpa namespace]
// Koordinasi semua animasi dalam battle.
// Membaca SkillAnimationType dari SkillData untuk menentukan
// apakah user harus maju (Melee), cast di tempat (Ranged),
// atau buff diri sendiri (Self).
// ============================================================

using System;
using System.Collections;
using System.Collections.Generic;
using Combat.Core;
using UnityEngine;

namespace Animation
{
    public class CombatAnimationDirector : MonoBehaviour
    {
        [Header("VFX Pool")]
        [SerializeField] private SkillVFXPool _vfxPool;

        // entity → EntityAnimator di scene
        private Dictionary<CombatEntity, EntityAnimator> _animatorMap
            = new Dictionary<CombatEntity, EntityAnimator>();

        private bool _animationPending;

        // ── Registration ──────────────────────────────────────────

        public void Register(CombatEntity entity, EntityAnimator animator)
        {
            if (!_animatorMap.ContainsKey(entity))
                _animatorMap[entity] = animator;
        }

        public void Unregister(CombatEntity entity)
        {
            _animatorMap.Remove(entity);
        }

        // ── Battle Events ─────────────────────────────────────────

        public void OnBattleStart()
        {
            foreach (var (_, anim) in _animatorMap)
                anim.PlayIdle();
        }

        public void OnTurnBegin(CombatEntity entity)
        {
            foreach (var (_, anim) in _animatorMap)
                anim.RefreshStatusVisual();
        }

        public void OnTurnEnd(CombatEntity entity)
        {
            foreach (var (e, anim) in _animatorMap)
            {
                if (e.IsAlive) anim.PlayIdle();
            }
        }

        public void OnBattleEnd(bool playerWon)
        {
            foreach (var (entity, anim) in _animatorMap)
            {
                if (!entity.IsAlive) continue;

                bool isPlayer = entity is Player;
                if (playerWon == isPlayer)
                    anim.PlayVictory();
            }
        }

        // ── Skill Animation ───────────────────────────────────────
        //
        // Alur berdasarkan SkillAnimationType:
        //
        //   Self   → cast animasi di tempat → execute
        //   Ranged → cast animasi di tempat → VFX muncul → execute
        //   Melee  → user maju ke target   → attack anim → execute → kembali

        public IEnumerator PlaySkillAnimation(
            CombatEntity user,
            List<CombatEntity> targets,
            SkillData skill,
            Action onComplete)
        {
            _animationPending = true;

            _animatorMap.TryGetValue(user, out var userAnim);

            switch (skill.animationType)
            {
                case SkillAnimationType.Self:
                    yield return PlaySelfAnimation(user, userAnim, skill);
                    break;

                case SkillAnimationType.Ranged:
                    yield return PlayRangedAnimation(user, userAnim, skill, targets);
                    break;

                case SkillAnimationType.Melee:
                    yield return PlayMeleeAnimation(user, userAnim, skill, targets);
                    break;
            }

            _animationPending = false;
            onComplete?.Invoke();
        }

        // ── Self (buff/heal diri sendiri) ─────────────────────────

        private IEnumerator PlaySelfAnimation(CombatEntity user, EntityAnimator userAnim, SkillData skill)
        {
            if (userAnim != null)
            {
                bool done = false;
                userAnim.OnActionAnimationDone += () => done = true;
                userAnim.PlayCastSkill(skill.animationDuration);
                yield return new WaitUntil(() => done);
            }
            else
            {
                yield return new WaitForSeconds(skill.animationDuration);
            }
        }

        // ── Ranged (tetap di tempat, kirim proyektil) ─────────────

        private IEnumerator PlayRangedAnimation(
            CombatEntity user, EntityAnimator userAnim,
            SkillData skill, List<CombatEntity> targets)
        {
            if (userAnim != null)
            {
                bool done = false;
                userAnim.OnActionAnimationDone += () => done = true;
                userAnim.PlayCastSkill(skill.animationDuration);
                yield return new WaitUntil(() => done);
            }
            else
            {
                yield return new WaitForSeconds(skill.animationDuration);
            }

            // VFX
            yield return PlayVFX(skill, targets);
        }

        // ── Melee (maju ke target, serang, kembali) ───────────────

        private IEnumerator PlayMeleeAnimation(
            CombatEntity user, EntityAnimator userAnim,
            SkillData skill, List<CombatEntity> targets)
        {
            if (userAnim != null && targets.Count > 0)
            {
                // Maju ke target
                _animatorMap.TryGetValue(targets[0], out var targetAnim);
                Vector3 targetPos = targetAnim != null ? targetAnim.transform.position : Vector3.zero;
                Vector3 originPos = userAnim.transform.position;
                Vector3 attackPos = Vector3.Lerp(originPos, targetPos, 0.7f);

                yield return MoveEntity(userAnim.transform, attackPos, 0.2f);

                // Serang
                bool done = false;
                userAnim.OnActionAnimationDone += () => done = true;
                userAnim.PlayAttack(skill.animationDuration);
                yield return new WaitUntil(() => done);

                // VFX
                yield return PlayVFX(skill, targets);

                // Kembali ke posisi asal
                yield return MoveEntity(userAnim.transform, originPos, 0.2f);
            }
            else
            {
                yield return new WaitForSeconds(skill.animationDuration);
                yield return PlayVFX(skill, targets);
            }
        }

        // ── VFX ───────────────────────────────────────────────────

        private IEnumerator PlayVFX(SkillData skill, List<CombatEntity> targets)
        {
            if (_vfxPool == null || skill.vfx == null || !skill.vfx.HasVFX)
                yield break;

            if (skill.vfx.spawnMode == VFXSpawnMode.Single)
            {
                if (targets.Count > 0)
                {
                    Vector3 pos = GetEntityPosition(targets[0]);
                    yield return _vfxPool.PlayVFX(skill.vfx.vfxKey, pos);
                }
            }
            else // PerTarget
            {
                foreach (var target in targets)
                {
                    if (target == null || !target.IsAlive) continue;
                    yield return _vfxPool.PlayVFX(skill.vfx.vfxKey, GetEntityPosition(target));
                }
            }
        }

        // ── Helpers ───────────────────────────────────────────────

        private Vector3 GetEntityPosition(CombatEntity entity)
        {
            if (_animatorMap.TryGetValue(entity, out var anim))
                return anim.transform.position;
            return Vector3.zero;
        }

        private IEnumerator MoveEntity(Transform t, Vector3 destination, float duration)
        {
            Vector3 start = t.position;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                t.position = Vector3.Lerp(start, destination, elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            t.position = destination;
        }

        public bool IsAnimationPending => _animationPending;

        public EntityAnimator GetAnimator(CombatEntity entity)
        {
            _animatorMap.TryGetValue(entity, out var anim);
            return anim;
        }
    }
}