using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class QuestController : Controller
{
    private readonly IQuestRepository _questRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly IAdminRepository _adminRepository;

    public QuestController(
        IQuestRepository questRepository,
        ICourseRepository courseRepository,
        IUserRepository userRepository,
        IFocusSessionRepository sessionRepository,
        IAdminRepository adminRepository)
    {
        _questRepository = questRepository;
        _courseRepository = courseRepository;
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _adminRepository = adminRepository;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuestViewModel model)
    {
        var studentId = User.GetUserId();
        var topic = await _courseRepository.GetTopicWithCourseAsync(model.TopicId);
        if (topic is null || topic.Course is null || topic.Course.UserId != studentId)
            throw new RecordNotFoundException("Topic", model.TopicId);

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            TempData["ErrorMessage"] = "Quest title is required.";
            return RedirectToAction("Details", "Course", new { id = topic.CourseId });
        }

        var deadlineUtc = DateTime.SpecifyKind(model.Deadline, DateTimeKind.Local).ToUniversalTime();
        if (deadlineUtc <= DateTime.UtcNow)
        {
            TempData["ErrorMessage"] = "Please enter a valid quest deadline. Deadlines cannot be in the past.";
            return RedirectToAction("Details", "Course", new { id = topic.CourseId });
        }

        StudyQuest quest = model.QuestType switch
        {
            "Practice" => new PracticeQuest(),
            "Revision" => new RevisionQuest(),
            _ => new ReadingQuest()
        };

        quest.TopicId = topic.TopicId;
        quest.Title = model.Title.Trim();
        quest.Description = model.Description?.Trim();
        quest.DeadlineUtc = deadlineUtc;
        quest.CreatedAtUtc = DateTime.UtcNow;

        await _questRepository.AddAsync(quest);
        await _questRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"{quest.QuestTypeName} Quest '{quest.Title}' created.";
        return RedirectToAction("Details", "Course", new { id = topic.CourseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int questId, int courseId)
    {
        var studentId = User.GetUserId();
        var quest = await _questRepository.GetByIdWithTopicAndCourseAsync(questId);
        if (quest is null || quest.Topic?.Course is null || quest.Topic.Course.UserId != studentId)
            throw new RecordNotFoundException("StudyQuest", questId);

        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        try
        {
            // BEFORE REFACTORING: procedural if/else XP and Boss damage logic inside controller.
            int xp;
            int bossDamage;
            if (quest.QuestTypeName == "Reading")
            {
                xp = 15;
                bossDamage = 8;
            }
            else if (quest.QuestTypeName == "Practice")
            {
                xp = 30;
                bossDamage = 18;
            }
            else
            {
                xp = 20;
                bossDamage = 12;
            }

            var utcNow = DateTime.UtcNow;
            var todayStart = utcNow.Date;
            var rules = await _adminRepository.GetRuleConfigAsync();
            var xpToday = await _questRepository.GetQuestXpEarnedTodayAsync(studentId, todayStart)
                        + await _sessionRepository.GetSessionXpEarnedTodayAsync(studentId, todayStart);

            var creditedXp = student.AddXp(xp, xpToday, rules.DailyXpCap);
            quest.MarkCompleted(utcNow, creditedXp);

            var boss = await _courseRepository.GetActiveExamBossForCourseAsync(quest.Topic.CourseId, studentId);
            if (boss is not null)
            {
                boss.ApplyDamage(bossDamage);
                if (boss.TryClaimDefeatBonus())
                {
                    student.AddBonusReward(rules.BossDefeatBonusXp, rules.BossDefeatBonusCoins);
                }
            }

            await _questRepository.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Quest completed! +{creditedXp} XP earned.";
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Details", "Course", new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int questId, int courseId)
    {
        var studentId = User.GetUserId();
        var quest = await _questRepository.GetByIdWithTopicAndCourseAsync(questId);
        if (quest is null || quest.Topic?.Course is null || quest.Topic.Course.UserId != studentId)
            throw new RecordNotFoundException("StudyQuest", questId);

        await _questRepository.RemoveAsync(quest);
        await _questRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = "Quest removed.";
        return RedirectToAction("Details", "Course", new { id = courseId });
    }
}
