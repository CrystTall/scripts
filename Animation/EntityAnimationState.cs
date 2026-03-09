// ============================================================
// EntityAnimationState.cs
// Semua state animasi yang bisa dimiliki entity manapun.
// Dipakai oleh EntityAnimator dan CombatAnimationDirector.
// ============================================================

namespace Animation
{
    public enum EntityAnimationState
    {
        // ── Idle & Movement ────────────────────────────────────
        Idle,
        Walk,
        Run,

        // ── Aksi Serang ────────────────────────────────────────
        AttackMelee,        // Serangan fisik jarak dekat
        AttackRanged,       // Serangan jarak jauh (panah, sihir tembak)
        CastSkill,          // Cast skill / magic

        // ── Reaksi Kena Serangan ───────────────────────────────
        Hurt,               // Kena damage ringan
        HurtHeavy,          // Kena damage besar / knockback
        Blocked,            // Serangan diblok / shield

        // ── Status Effect Visual ───────────────────────────────
        Stunned,            // Sedang ter-stun
        Poisoned,           // Sedang ter-poison (idle dengan efek warna)
        Burning,            // Sedang terbakar

        // ── HP Kritis ──────────────────────────────────────────
        LowHP,              // HP < 25%, pose kepayahan

        // ── Kematian ───────────────────────────────────────────
        Die,                // Animasi mati
        DeadIdle,           // Sudah mati, diam

        // ── Skill Khusus ───────────────────────────────────────
        SkillIntro,         // Fase wind-up skill besar
        SkillLoop,          // Phase puncak (boss transformasi, dll)
        SkillOutro,         // Fase selesai skill

        // ── Buff / Heal ────────────────────────────────────────
        Buffed,             // Menerima buff / heal
        Victory,            // Menang
        Defeat,             // Kalah
    }
}
