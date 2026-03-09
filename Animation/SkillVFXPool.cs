// ============================================================
// SkillVFXPool.cs
// Object pool untuk semua VFX skill.
// VFX diidentifikasi lewat string key (misal "fire_ball", "heal").
//
// CARA KERJA:
//   1. Tambahkan entry di Inspector: key → prefab VFX
//   2. CombatAnimationDirector panggil PlayVFX(key, position)
//   3. VFX diambil dari pool, diputar, lalu dikembalikan ke pool
//
// CARA BUAT VFX BARU:
//   1. Buat Prefab dengan komponen SkillVFX
//   2. Tambahkan entry baru di SkillVFXPool Inspector
//   3. Di SkillData, isi field vfxKey dengan key yang sama
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Animation
{
    // ── Entry mapping key → prefab ────────────────────────────

    [System.Serializable]
    public class VFXEntry
    {
        public string    key;
        public GameObject prefab;
        public int       poolSize = 3;
    }

    // ── Pool utama ────────────────────────────────────────────

    public class SkillVFXPool : MonoBehaviour
    {
        [SerializeField] private List<VFXEntry> _entries = new List<VFXEntry>();

        // Dictionary: key → queue objek yang siap dipakai
        private Dictionary<string, Queue<SkillVFX>> _pools
            = new Dictionary<string, Queue<SkillVFX>>();

        private void Awake()
        {
            foreach (var entry in _entries)
                InitPool(entry);
        }

        private void InitPool(VFXEntry entry)
        {
            var queue = new Queue<SkillVFX>();

            for (int i = 0; i < entry.poolSize; i++)
            {
                var go  = Instantiate(entry.prefab, transform);
                var vfx = go.GetComponent<SkillVFX>();
                go.SetActive(false);
                queue.Enqueue(vfx);
            }

            _pools[entry.key] = queue;
        }

        /// <summary>
        /// Putar VFX di posisi tertentu. Yield sampai animasi selesai.
        /// </summary>
        public IEnumerator PlayVFX(string key, Vector3 worldPosition)
        {
            if (string.IsNullOrEmpty(key)) yield break;
            if (!_pools.TryGetValue(key, out var queue)) yield break;

            SkillVFX vfx = null;

            // Ambil yang tidak sedang aktif
            foreach (var v in queue)
            {
                if (!v.gameObject.activeSelf) { vfx = v; break; }
            }

            if (vfx == null)
            {
                Debug.LogWarning($"[SkillVFXPool] Semua VFX '{key}' sedang digunakan.");
                yield break;
            }

            vfx.transform.position = worldPosition;
            vfx.gameObject.SetActive(true);
            vfx.Play();

            yield return new WaitUntil(() => vfx.IsDone);

            vfx.gameObject.SetActive(false);
        }
    }

    // ── Komponen pada setiap VFX Prefab ───────────────────────

    [RequireComponent(typeof(ParticleSystem))]
    public class SkillVFX : MonoBehaviour
    {
        private ParticleSystem _ps;
        public  bool           IsDone { get; private set; }

        private void Awake() => _ps = GetComponent<ParticleSystem>();

        public void Play()
        {
            IsDone = false;
            _ps.Play();
            StartCoroutine(WaitForDone());
        }

        private IEnumerator WaitForDone()
        {
            yield return new WaitUntil(() => !_ps.IsAlive(true));
            IsDone = true;
        }
    }
}
