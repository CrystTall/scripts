# Sistem Animasi RPG — Panduan Lengkap
## 2D Rigging, Shared Rig, Sprite Swap, Easy Entity Baru

---

## 🏗 Gambaran Arsitektur Animasi

```
EntityData (ScriptableObject)
  └─ spriteData: EntitySpriteData   ← Sprite semua parts karakter

BattleEntitySpawner
  └─ Instantiate EntityRig.prefab (SATU prefab untuk semua entity)
      ├─ EntityRigController       ← Swap sprite, kontrol Animator
      └─ EntityAnimator            ← Jembatan logic ↔ visual

CombatAnimationDirector
  └─ Koordinasi semua EntityAnimator dalam battle

SkillVFXPool
  └─ Object pool VFX per skill
```

---

## 📁 File Baru yang Ditambahkan

```
Scripts/
 └─ Animation/
     ├─ EntityAnimationState.cs       ← Enum semua state animasi
     ├─ EntitySpriteData.cs           ← ScriptableObject sprite per karakter
     ├─ EntityRigController.cs        ← MonoBehaviour di prefab rig
     ├─ EntityAnimator.cs             ← Jembatan CombatEntity ↔ visual
     ├─ CombatAnimationDirector.cs    ← Koordinator animasi battle
     └─ SkillVFXPool.cs               ← Object pool VFX skill

 Manager/
     └─ BattleEntitySpawner.cs        ← Factory spawn rig entity di scene
```

---

## 🎬 Di Mana Animasi Ditaruh

### Setiap titik di combat ada hook-nya:

| Event Combat                  | Script yang Handle                | Animasi yang Main         |
|-------------------------------|-----------------------------------|---------------------------|
| Battle dimulai                | `CombatAnimationDirector`         | Semua entity → Idle       |
| Giliran entity dimulai        | `EntityAnimator.RefreshStatusVisual()` | Stun/Poison/LowHP idle |
| Player / Enemy pakai skill    | `CombatAnimationDirector.PlaySkillAnimation()` | Cast / AttackMelee |
| VFX skill muncul              | `SkillVFXPool.PlayVFX()`         | Particle System           |
| Entity kena damage            | `EntityAnimator.HandleDamageTaken()` via event | Hurt / HurtHeavy + Flash |
| Entity mati                   | `EntityAnimator.HandleDied()` via event | Die animation        |
| Battle selesai                | `CombatAnimationDirector.OnBattleEnd()` | Victory / Defeat      |

---

## 🔗 Alur Animasi Lengkap Per Skill

```
Player tekan tombol skill
 │
 ├─ CombatManager.SignalPlayerActionDone()
 │
 └─ CombatAnimationDirector.PlaySkillAnimation(user, targets, skillData)
      │
      ├─ 1. EntityAnimator(user).PlayAttack() atau PlayCastSkill()
      │      └─ EntityRigController.SetState(AttackMelee / CastSkill)
      │      └─ EntityRigController.TriggerAction()    ← picu animasi di Animator
      │      └─ Tunggu animationDuration selesai
      │
      ├─ 2. SkillVFXPool.PlayVFX(skillData.vfxKey, targetPosition)
      │      └─ Instantiate / enable VFX prefab dari pool
      │      └─ ParticleSystem.Play()
      │      └─ Tunggu particle selesai
      │
      └─ 3. (Otomatis via event OnDamageTaken di CombatEntity)
             └─ EntityAnimator(target).HandleDamageTaken()
                  ├─ EntityRigController.SetState(Hurt / HurtHeavy)
                  ├─ EntityRigController.FlashDamage()   ← flash merah
                  └─ EntityRigController.ShakeHurt()     ← shake jika heavy
```

---

## 🎭 Setup Prefab Rig (EntityRig.prefab)

```
[EntityRig]  ← pasang: EntityRigController, EntityAnimator, Animator
  └─ [Root]
      ├─ [Torso]         SpriteRenderer + SpriteResolver "torso"
      │   ├─ [Head]      SpriteRenderer + SpriteResolver "head"
      │   │   └─ [Hair]  SpriteRenderer (opsional)
      │   ├─ [ArmR]      SpriteRenderer + SpriteResolver "armRight"
      │   │   ├─ [HandR] SpriteRenderer + SpriteResolver "handRight"
      │   │   └─ [Weapon]SpriteRenderer (opsional, bisa null)
      │   ├─ [ArmL]      SpriteRenderer + SpriteResolver "armLeft"
      │   │   ├─ [HandL] SpriteRenderer + SpriteResolver "handLeft"
      │   │   └─ [Shield]SpriteRenderer (opsional)
      │   └─ [Cape]      SpriteRenderer (opsional)
      ├─ [LegR]          SpriteRenderer + SpriteResolver "legRight"
      │   └─ [FootR]     SpriteRenderer + SpriteResolver "footRight"
      └─ [LegL]          SpriteRenderer + SpriteResolver "legLeft"
          └─ [FootL]     SpriteRenderer + SpriteResolver "footLeft"
```

**Pastikan:**
- Semua SpriteResolver di-assign di Inspector `EntityRigController`
- Animator Controller punya parameter `int State` dan `trigger ActionTrigger`
- Setiap state di Animator Controller diberi nilai sesuai `EntityAnimationState` enum

---

## 🎞 Setup Animator Controller

Buat satu `AnimatorController` (pakai untuk semua entity):

```
Parameters:
  - int   State         ← nilai dari enum EntityAnimationState
  - trigger ActionTrigger ← untuk picu animasi satu kali

States:
  - Idle          (loop)       → nilai 0
  - AttackMelee   (once)       → nilai 3  — exit ke Idle otomatis
  - CastSkill     (once)       → nilai 5  — exit ke Idle otomatis
  - Hurt          (once)       → nilai 6  — exit ke Idle otomatis
  - HurtHeavy     (once)       → nilai 7  — exit ke Idle otomatis
  - Die           (once, halt) → nilai 12 — tidak exit
  - Stunned       (loop)       → nilai 10
  - Poisoned      (loop)       → nilai 11
  - LowHP         (loop)       → nilai 9
  - Victory       (loop)       → nilai 20
```

Transitions:
- `Any State` → action states: kondisi `ActionTrigger`
- Action states → `Idle`: `Has Exit Time = true`, tidak ada kondisi lain

---

## ✨ Cara Tambah Entity Baru (3 Langkah)

### Langkah 1 — Buat EntitySpriteData
```
Klik kanan > Create > RPG/Animation/EntitySpriteData
Nama: "Goblin_Sprites" misalnya
Isi semua field sprite:
  head    → sprite_goblin_head
  torso   → sprite_goblin_torso
  armRight → sprite_goblin_arm_r
  ... dst
Set flipX = true (jika enemy menghadap kiri)
```

### Langkah 2 — Buat EnemyData
```
Klik kanan > Create > RPG/Enemy
Nama: "Goblin"
Isi:
  spriteData → drag Goblin_Sprites asset
  baseHP     → 80
  baseAttack → 12
  skills     → [GoblinSlash, GoblinPoisonStab]
  abilities  → []
  aiType     → Aggressive
```

### Langkah 3 — Selesai!
```
BattleEntitySpawner.SpawnEnemy(enemy, goblinData, slotIndex)
  └─ Otomatis instantiate rig
  └─ Otomatis swap semua sprite jadi Goblin
  └─ Otomatis bind ke CombatManager & Director
```

---

## 💡 Kenapa Shared Rig?

| Pendekatan Lama              | Shared Rig (arsitektur ini)        |
|------------------------------|------------------------------------|
| 1 prefab per karakter        | **1 prefab untuk semua**           |
| Animasi didup per karakter   | **1 AnimatorController untuk semua** |
| Tambah karakter = bikin prefab baru | **Tambah karakter = buat 2 asset** |
| Sulit update animasi         | **Update rig = semua karakter update** |
| 50 karakter = 50 prefab      | **50 karakter = 50 EntitySpriteData** |
