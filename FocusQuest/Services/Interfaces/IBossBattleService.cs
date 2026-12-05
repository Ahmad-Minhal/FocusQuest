using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public record BossDamageResult(
    int ExamId,
    string ExamTitle,
    int DamageDealt,
    int RemainingHealth,
    bool DefeatedNow,
    int BonusXp,
    int BonusCoins);

public interface IBossBattleService
{
    Task<BossDamageResult?> ApplyCourseDamageAsync(Student student, int courseId, int damage);
    Task<List<ExamBoss>> GetStudentBossesAsync(int studentId);
}
