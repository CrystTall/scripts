// ============================================================
// EntityRigController.cs
// MonoBehaviour yang dipasang pada Prefab rig 2D.
//
// SATU prefab ini dipakai untuk SEMUA entity (player & enemy).
// Saat battle dimulai, panggil Setup(spriteData) untuk
// mengganti semua sprite sesuai karakter.
//
// Prefab Hierarchy yang diharapkan:
//
//  [EntityRig]  ← pasang EntityRigController di sini
//    ├─ [Root]
//    │   ├─ [Torso]        ← SpriteResolver "torso"
//    │   │   ├─ [Head]     ← SpriteResolver "head"
//    │   │   │   └─ [Hair] ← SpriteResolver "hair"
//    │   │   ├─ [ArmR]     ← SpriteResolver "armRight"
//    │   │   │   ├─ [HandR]← SpriteResolver "handRight"
//    │   │   │   └─ [WeaponR] ← SpriteRenderer "weapon"
//    │   │   ├─ [ArmL]     ← SpriteResolver "armLeft"
//    │   │   │   ├─ [HandL]← SpriteResolver "handLeft"
//    │   │   │   └─ [ShieldL] ← SpriteRenderer "shield"
//    │   │   └─ [Cape]     ← SpriteResolver "cape"
//    │   ├─ [LegR]         ← SpriteResolver "legRight"
//    │   │   └─ [FootR]    ← SpriteResolver "footRight"
//    │   └─ [LegL]         ← SpriteResolver "legLeft"
//    │       └─ [FootL]    ← SpriteResolver "footLeft"
//    └─ [Shadow]           ← SpriteRenderer shadow
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation; // Butuh package: 2D Animation

namespace Animation
{
    [RequireComponent(typeof(Animator))]
    public class EntityRigController : MonoBehaviour
    {
        // ── Inspector References ───────────────────────────────
        // Isi di Inspector dengan drag-drop SpriteResolver masing-masing part.

        [Header("Body Part SpriteResolvers")]
        [SerializeField] private SpriteResolver _head;
        [SerializeField] private SpriteResolver _torso;
        [SerializeField] private SpriteResolver _armRight;
        [SerializeField] private SpriteResolver _armLeft;
        [SerializeField] private SpriteResolver _handRight;
        [SerializeField] private SpriteResolver _handLeft;
        [SerializeField] private SpriteResolver _legRight;
        [SerializeField] private SpriteResolver _legLeft;
        [SerializeField] private SpriteResolver _footRight;
        [SerializeField] private SpriteResolver _footLeft;

        [Header("Optional Parts")]
        [SerializeField] private SpriteRenderer _weapon;
        [SerializeField] private SpriteRenderer _shield;
        [SerializeField] private SpriteRenderer _hair;
        [SerializeField] private SpriteRenderer _cape;
        [SerializeField] private SpriteRenderer _tail;
        [SerializeField] private SpriteRenderer _wing;

        [Header("Shadow")]
        [SerializeField] private SpriteRenderer _shadow;

        // ── Internal ───────────────────────────────────────────
        private Animator           _animator;
        private EntitySpriteData   _currentData;
        private EntityAnimationState _currentState = EntityAnimationState.Idle;

        // Animator Parameter Hashes (cached agar tidak string lookup tiap frame)
        private static readonly int HashState    = Animator.StringToHash("State");
        private static readonly int HashTrigger  = Animator.StringToHash("ActionTrigger");

        // ── Unity ──────────────────────────────────────────────

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        // ── Setup ──────────────────────────────────────────────

        /// <summary>
        /// Panggil ini saat entity muncul di battle untuk
        /// mengganti seluruh sprite sesuai karakter.
        /// </summary>
        public void Setup(EntitySpriteData data)
        {
            _currentData = data;
            ApplySprites(data);
            ApplyTransform(data);
        }

        // ── Sprite Swap ────────────────────────────────────────

        private void ApplySprites(EntitySpriteData data)
        {
            // Untuk SpriteResolver: set sprite langsung via spriteRenderer
            // karena kita tidak pakai SpriteLibraryAsset, melainkan sprite langsung.
            SetResolverSprite(_head,      data.head);
            SetResolverSprite(_torso,     data.torso);
            SetResolverSprite(_armRight,  data.armRight);
            SetResolverSprite(_armLeft,   data.armLeft);
            SetResolverSprite(_handRight, data.handRight);
            SetResolverSprite(_handLeft,  data.handLeft);
            SetResolverSprite(_legRight,  data.legRight);
            SetResolverSprite(_legLeft,   data.legLeft);
            SetResolverSprite(_footRight, data.footRight);
            SetResolverSprite(_footLeft,  data.footLeft);

            // Optional parts: jika sprite null, nonaktifkan GameObject
            SetOptionalSprite(_weapon, data.weapon);
            SetOptionalSprite(_shield, data.shield);
            SetOptionalSprite(_hair,   data.hair);
            SetOptionalSprite(_cape,   data.cape);
            SetOptionalSprite(_tail,   data.tail);
            SetOptionalSprite(_wing,   data.wing);

            // Terapkan tint warna ke semua SpriteRenderer
            ApplyTintToAll(data.bodyTint);
        }

        private void ApplyTransform(EntitySpriteData data)
        {
            transform.localScale = data.localScale;

            // Flip rig untuk enemy yang menghadap ke kiri
            var scale = transform.localScale;
            scale.x = data.flipX ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            transform.localScale = scale;

            // Offset posisi di slot battle
            transform.localPosition = data.battleOffset;
        }

        // ── Helper Sprite ──────────────────────────────────────

        private void SetResolverSprite(SpriteResolver resolver, Sprite sprite)
        {
            if (resolver == null) return;
            // Akses SpriteRenderer di object yang sama dengan resolver
            var sr = resolver.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = sprite;
        }

        private void SetOptionalSprite(SpriteRenderer sr, Sprite sprite)
        {
            if (sr == null) return;
            sr.gameObject.SetActive(sprite != null);
            sr.sprite = sprite;
        }

        private void ApplyTintToAll(Color tint)
        {
            var renderers = GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in renderers)
                sr.color = tint;
        }

        // ── Animation Control ──────────────────────────────────

        /// <summary>
        /// Pindah ke state animasi. Animator Controller harus
        /// punya parameter int "State" dengan nilai sesuai enum.
        /// </summary>
        public void SetState(EntityAnimationState state)
        {
            if (_currentState == state) return;
            _currentState = state;
            _animator.SetInteger(HashState, (int)state);
        }

        /// <summary>
        /// Trigger animasi satu kali (attack, hurt, dll).
        /// Setelah selesai, Animator kembali ke state sebelumnya.
        /// </summary>
        public void TriggerAction()
        {
            _animator.SetTrigger(HashTrigger);
        }

        public EntityAnimationState CurrentState => _currentState;

        // ── Flash Effect ───────────────────────────────────────

        /// <summary>Flash merah saat kena damage.</summary>
        public void FlashDamage()
        {
            StartCoroutine(FlashCoroutine(Color.red, 0.1f));
        }

        /// <summary>Flash putih saat heal/buff.</summary>
        public void FlashHeal()
        {
            StartCoroutine(FlashCoroutine(Color.green, 0.15f));
        }

        private System.Collections.IEnumerator FlashCoroutine(Color flashColor, float duration)
        {
            ApplyTintToAll(flashColor);
            yield return new WaitForSeconds(duration);
            ApplyTintToAll(_currentData?.bodyTint ?? Color.white);
        }

        // ── Shake Effect ───────────────────────────────────────

        /// <summary>Shake posisi saat kena damage besar.</summary>
        public void ShakeHurt(float intensity = 0.15f, float duration = 0.3f)
        {
            StartCoroutine(ShakeCoroutine(intensity, duration));
        }

        private System.Collections.IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            Vector3 origin = transform.localPosition;
            float   elapsed = 0f;

            while (elapsed < duration)
            {
                transform.localPosition = origin + (Vector3)Random.insideUnitCircle * intensity;
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = origin;
        }
    }
}
