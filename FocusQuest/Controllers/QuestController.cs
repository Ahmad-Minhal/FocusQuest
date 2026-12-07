using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

/// <summary>
/// Thin controller that delegates all quest validation, polymorphic XP/Boss calculations,
/// and rule enforcement to IQuestService (high cohesion, low coupling).
/// </summary>
[Authorize(Roles = "Student")]
public class QuestController : Controller
{
    private readonly IQuestService _questService;

    public QuestController(IQuestService questService)
    {
        _questService = questService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuestViewModel model)
    {
        var studentId = User.GetUserId();
        try
        {
            var deadlineUtc = DateTime.SpecifyKind(model.Deadline, DateTimeKind.Local).ToUniversalTime();
            var quest = await _questService.CreateQuestAsync(
                studentId,
                model.TopicId,
                model.Title,
                model.Description,
                model.QuestType,
                deadlineUtc);

            TempData["SuccessMessage"] = $"{quest.QuestTypeName} Quest '{quest.Title}' created.";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Details", "Course", new { id = model.CourseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int questId, int courseId)
    {
        var studentId = User.GetUserId();
        try
        {
            var result = await _questService.CompleteQuestAsync(studentId, questId);

            var msg = $"Completed {result.QuestType} Quest '{result.QuestTitle}'! +{result.CreditedXp} XP.";
            if (result.BossResult is not null)
            {
                TempData["BossStrikeExamId"] = result.BossResult.ExamId.ToString();
                TempData["BossStrikeDamage"] = result.BossResult.DamageDealt.ToString();
                TempData["BossStrikeRemainingHp"] = result.BossResult.RemainingHealth.ToString();
                TempData["BossStrikeQuestType"] = result.QuestType;
                TempData["BossStrikeDefeated"] = result.BossResult.DefeatedNow ? "1" : "0";

                msg += $" Exam Boss '{result.BossResult.ExamTitle}' took {result.BossResult.DamageDealt} damage ({result.BossResult.RemainingHealth} HP left).";
                if (result.BossResult.DefeatedNow)
                {
                    msg += $" BOSS DEFEATED! Bonus +{result.BossResult.BonusXp} XP & +{result.BossResult.BonusCoins} Coins!";
                }
            }

            TempData["SuccessMessage"] = msg;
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
        await _questService.DeleteQuestAsync(studentId, questId);
        TempData["SuccessMessage"] = "Quest removed.";
        return RedirectToAction("Details", "Course", new { id = courseId });
    }
}
