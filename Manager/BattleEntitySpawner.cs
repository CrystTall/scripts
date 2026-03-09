// ============================================================
// BattleEntitySpawner.cs
// Factory yang spawn prefab rig untuk setiap entity di scene.
//
// CARA KERJA:
//   1. Satu prefab rig (EntityRig.prefab) untuk semua karakter
//   2. Spawner instantiate rig di slot posisi
//   3. EntitySpriteData dari EntityData di-apply ke rig
//   4. EntityAnimator di-bind ke CombatEntity
//   5. Hasil dikembalikan ke CombatManager dan Director
//
// ── CARA TAMBAH ENTITY BARU ───────────────────────────────────
//   1. Buat asset EnemyData baru (klik kanan > Create > RPG > Enemy)
//   2. Buat asset EntitySpriteData baru, isi semua sprite parts
//   3. Assign EntitySpriteData ke field 'spriteData' di EnemyData
//   4. Selesai! Tidak perlu prefab baru, tidak perlu class baru.
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Animation;
using Data;
using Entities;
using Combat.Core;

namespace Manager
{
    public class BattleEntitySpawner : MonoBehaviour
    {
        // ── Inspector ──────────────────────────────────────────
        [Header("Prefab Rig (satu untuk semua entity)")]
        [SerializeField] private GameObject _entityRigPrefab;

        [Header("Slot Posisi di Scene")]
        [SerializeField] private Transform[] _playerSlots;   // Posisi player di layar
        [SerializeField] private Transform[] _enemySlots;    // Posisi enemy di layar

        [Header("Director")]
        [SerializeField] private CombatAnimationDirector _director;

        // ── Runtime ────────────────────────────────────────────
        // Map: CombatEntity → GameObject rig di scene
        private Dictionary<CombatEntity, GameObject> _spawnedRigs
            = new Dictionary<CombatEntity, GameObject>();

        // ── Spawn Player ───────────────────────────────────────
        // **
        public EntityAnimator SpawnPlayer(Player player, EntityData playerData, int slotIndex)
        {
            return SpawnEntity(player, playerData.spriteData, _playerSlots, slotIndex);
        }

        // ── Spawn Enemy ────────────────────────────────────────

        public EntityAnimator SpawnEnemy(Enemy enemy, EnemyData enemyData, int slotIndex)
        {
            return SpawnEntity(enemy, enemyData.spriteData, _enemySlots, slotIndex);
        }

        // ── Core Spawn ─────────────────────────────────────────

        private EntityAnimator SpawnEntity(
            CombatEntity entity,
            EntitySpriteData spriteData,
            Transform[] slots,
            int slotIndex)
        {
            if (slotIndex >= slots.Length)
            {
                Debug.LogError($"[BattleEntitySpawner] Slot index {slotIndex} melebihi jumlah slot ({slots.Length}).");
                return null;
            }

            // Instantiate satu prefab rig
            var rig = Instantiate(_entityRigPrefab, slots[slotIndex]);
            rig.name = $"Rig_{entity.EntityName}";

            _spawnedRigs[entity] = rig;

            // Ambil komponen
            var rigController = rig.GetComponent<EntityRigController>();
            var animator      = rig.GetComponent<EntityAnimator>();

            if (rigController == null || animator == null)
            {
                Debug.LogError("[BattleEntitySpawner] Prefab rig tidak punya EntityRigController / EntityAnimator!");
                return null;
            }

            // Bind data ke komponen
            animator.Bind(entity, spriteData);

            // Daftarkan ke Director
            _director.Register(entity, animator);

            return animator;
        }

        // ── Cleanup ────────────────────────────────────────────

        public void DespawnAll()
        {
            foreach (var (entity, rig) in _spawnedRigs)
            {
                _director.Unregister(entity);
                if (rig != null) Destroy(rig);
            }
            _spawnedRigs.Clear();
        }

        public void DespawnEntity(CombatEntity entity)
        {
            if (_spawnedRigs.TryGetValue(entity, out var rig))
            {
                _director.Unregister(entity);
                if (rig != null) Destroy(rig);
                _spawnedRigs.Remove(entity);
            }
        }
    }
}
