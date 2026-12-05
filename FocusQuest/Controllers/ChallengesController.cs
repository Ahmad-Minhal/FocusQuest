using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class ChallengesController : Controller
{
    private readonly IChallengeService _challengeService;
    private readonly IAnalyticsService _analyticsService;

    public ChallengesController(IChallengeService challengeService, IAnalyticsService analyticsService)
    {
        _challengeService = challengeService;
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var studentId = User.GetUserId();
        var model = new ChallengesLeaderboardViewModel
        {
            CurrentStudentId = studentId,
            Challenges = await _challengeService.GetAllChallengesAsync(),
            WeeklyLeaderboard = await _analyticsService.GetWeeklyLeaderboardAsync(15)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int challengeId)
    {
        var studentId = User.GetUserId();
        try
        {
            await _challengeService.JoinChallengeAsync(studentId, challengeId);
            TempData["SuccessMessage"] = "You joined the challenge! Earn valid XP to climb progress.";
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RecordNotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
