using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class FocusController : Controller
{
    private readonly IFocusSessionService _focusService;
    private readonly IQuestService _questService;
    private readonly IAdminRepository _adminRepository;

    public FocusController(
        IFocusSessionService focusService,
        IQuestService questService,
        IAdminRepository adminRepository)
    {
        _focusService = focusService;
        _questService = questService;
        _adminRepository = adminRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var studentId = User.GetUserId();
        var quests = await _questService.GetStudentQuestsAsync(studentId);
        var model = new FocusPageViewModel
        {
            ActiveSession = await _focusService.GetActiveSessionAsync(studentId),
            History = await _focusService.GetSessionHistoryAsync(studentId, 25),
            PendingQuests = quests.Where(q => q.Status == QuestStatus.Pending).ToList(),
            Rules = await _adminRepository.GetRuleConfigAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(int plannedMinutes, int? questId)
    {
        var studentId = User.GetUserId();
        try
        {
            await _focusService.StartSessionAsync(studentId, plannedMinutes, questId);
            TempData["SuccessMessage"] = $"Focus session started for {plannedMinutes} minutes. Stay focused!";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int sessionId)
    {
        var studentId = User.GetUserId();
        try
        {
            var result = await _focusService.CompleteSessionAsync(studentId, sessionId);
            TempData[result.IsValid ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Abandon(int sessionId)
    {
        var studentId = User.GetUserId();
        try
        {
            await _focusService.AbandonSessionAsync(studentId, sessionId);
            TempData["ErrorMessage"] = "Focus session abandoned. No XP or coins were awarded.";
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
