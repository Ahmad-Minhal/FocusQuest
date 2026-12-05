using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Manages Exam Boss health points (0..100) and one-time defeat bonuses (BR-10, BR-11).
/// </summary>
public class BossBattleService : IBossBattleService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IAdminRepository _adminRepository;

    public BossBattleService(ICourseRepository courseRepository, IAdminRepository adminRepository)
    {
        _courseRepository = courseRepository;
        _adminRepository = adminRepository;
    }

    public async Task<BossDamageResult?> ApplyCourseDamageAsync(Student student, int courseId, int damage)
    {
        if (damage <= 0)
            return null;

        var boss = await _courseRepository.GetActiveExamBossForCourseAsync(courseId, student.UserId);
        if (boss is null)
            return null;

        var dealt = boss.ApplyDamage(damage);
        var defeatedNow = false;
        var bonusXp = 0;
        var bonusCoins = 0;

        if (boss.TryClaimDefeatBonus())
        {
            var rules = await _adminRepository.GetRuleConfigAsync();
            bonusXp = rules.BossDefeatBonusXp;
            bonusCoins = rules.BossDefeatBonusCoins;
            student.AddBonusReward(bonusXp, bonusCoins);
            defeatedNow = true;
        }

        return new BossDamageResult(
            boss.ExamId,
            boss.ExamTitle,
            dealt,
            boss.BossHealth,
            defeatedNow,
            bonusXp,
            bonusCoins);
    }

    public Task<List<ExamBoss>> GetStudentBossesAsync(int studentId) =>
        _courseRepository.GetExamBossesByStudentAsync(studentId);
}
