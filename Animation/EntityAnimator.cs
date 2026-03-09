// ============================================================
// EntityAnimator.cs
// Jembatan antara CombatEntity (data/logic) dan
// EntityRigController (visual/animasi).
//
// TANGGUNG JAWAB:
//   - Listen event dari CombatEntity
//   - Terjemahkan event tersebut ke perintah animasi
//   - Mengembalikan kontrol ke CombatManager setelah
//     animasi selesai (via Coroutine + callback)
//
// CARA PASANG:
//   GameObject di scene punya:
//     ├─ EntityRigController  (prefab rig)
//     └─ EntityAnimator       (script ini, di parent atau sibling)
//
// ── PENTING ──────────────────────────────────────────────────
// EntityAnimator adalah MonoBehaviour di scene.
// CombatEntity adalah class C# murni (bukan MonoBehaviour).
// Keduanya dihubungkan saat battle setup melalui Bind().
// ============================================================

using System;
using System.Collections;
using UnityEngine;
using Combat.Core;
using Data;

namespace Animation
{
    public class EntityAnimator : MonoBehaviour
    {
        // ── References ─────────────────────────────────────────
        [SerializeField] private EntityRigController _rig;

        // ── Binding ────────────────────────────────────────────
        private CombatEntity _entity;

        // ── Events ke luar (untuk CombatAnimationDirector) ─────
        /// <summary>
        /// Dipanggil setelah animasi aksi (attack/skill) selesai.
        /// CombatAnimationDirector tunggu event ini sebelum lanjut.
        /// </summary>
        public event Action OnActionAnimationDone;

        // ── Setup ──────────────────────────────────────────────

        /// <summary>
        /// Hubungkan EntityAnimator ke CombatEntity.
        /// Panggil ini saat battle dimulai.
        /// </summary>
        public void Bind(CombatEntity entity, EntitySpriteData spriteData)
        {
            // Unbind dari entity lama jika ada
            if (_entity != null)
            {
                _entity.OnDamageTaken -= HandleDamageTaken;
                _entity.OnDied        -= HandleDied;
            }

            _entity = entity;
            _entity.OnDamageTaken += HandleDamageTaken;
            _entity.OnDied        += HandleDied;

            // Setup sprite pada rig
            _rig.Setup(spriteData);
            _rig.SetState(EntityAnimationState.Idle);
        }

        // ── Public Perintah Animasi ────────────────────────────
        // Dipanggil oleh CombatAnimationDirector sesuai giliran.

        /// <summary>Main idle — dipakai saat menunggu giliran.</summary>
        public void PlayIdle()
        {
            _rig.SetState(EntityAnimationState.Idle);
        }

        /// <summary>
        /// Animasi serangan fisik.
        /// Setelah selesai, memanggil OnActionAnimationDone.
        /// </summary>
        public void PlayAttack(float clipDuration = 0.6f)
        {
            StartCoroutine(PlayActionCoroutine(
                EntityAnimationState.AttackMelee, clipDuration));
        }

        /// <summary>
        /// Animasi cast skill (angin-up + cast + kembali idle).
        /// </summary>
        public void PlayCastSkill(float clipDuration = 0.9f)
        {
            StartCoroutine(PlayActionCoroutine(
                EntityAnimationState.CastSkill, clipDuration));
        }

        /// <summary>
        /// Animasi terkena serangan ringan.
        /// </summary>
        public void PlayHurt(bool heavy = false)
        {
            var state = heavy
                ? EntityAnimationState.HurtHeavy
                : EntityAnimationState.Hurt;

            StartCoroutine(ReturnToIdleAfter(state, 0.4f));
            _rig.FlashDamage();

            if (heavy) _rig.ShakeHurt();
        }

        /// <summary>Animasi mati — tidak kembali ke idle.</summary>
        public void PlayDie()
        {
            _rig.SetState(EntityAnimationState.Die);
        }

        /// <summary>Animasi buff / heal.</summary>
        public void PlayBuff()
        {
            StartCoroutine(ReturnToIdleAfter(EntityAnimationState.Buffed, 0.5f));
            _rig.FlashHeal();
        }

        /// <summary>Animasi menang.</summary>
        public void PlayVictory()
        {
            _rig.SetState(EntityAnimationState.Victory);
        }

        // ── Event Handlers (dari CombatEntity) ─────────────────

        private void HandleDamageTaken(CombatEntity entity, DamageData damage)
        {
            bool heavy = damage.isCritical || damage.FinalAmount > entity.Stats.MaxHP * 0.2f;
            PlayHurt(heavy);
        }

        private void HandleDied(CombatEntity entity)
        {
            StopAllCoroutines();
            PlayDie();
        }

        // ── Coroutines ─────────────────────────────────────────

        /// <summary>
        /// Set state, tunggu clipDuration, kembali idle,
        /// lalu fire OnActionAnimationDone.
        /// </summary>
        private IEnumerator PlayActionCoroutine(EntityAnimationState state, float duration)
        {
            _rig.SetState(state);
            _rig.TriggerAction();

            yield return new WaitForSeconds(duration);

            _rig.SetState(EntityAnimationState.Idle);

            OnActionAnimationDone?.Invoke();
        }

        private IEnumerator ReturnToIdleAfter(EntityAnimationState state, float duration)
        {
            _rig.SetState(state);
            yield return new WaitForSeconds(duration);

            // Kembalikan ke idle atau LowHP jika HP kritis
            if (_entity != null && _entity.Stats.HPPercent < 0.25f)
                _rig.SetState(EntityAnimationState.LowHP);
            else
                _rig.SetState(EntityAnimationState.Idle);
        }

        // ── Status Effect Visual ───────────────────────────────

        /// <summary>
        /// Update visual state berdasarkan status effect aktif.
        /// Dipanggil tiap awal giliran entity oleh CombatAnimationDirector.
        /// </summary>
        public void RefreshStatusVisual()
        {
            if (_entity == null) return;

            if (_entity.StatusEffects.HasEffect("stun"))
                _rig.SetState(EntityAnimationState.Stunned);
            else if (_entity.StatusEffects.HasEffect("poison"))
                _rig.SetState(EntityAnimationState.Poisoned);
            else if (_entity.Stats.HPPercent < 0.25f)
                _rig.SetState(EntityAnimationState.LowHP);
            else
                _rig.SetState(EntityAnimationState.Idle);
        }
    }
}
