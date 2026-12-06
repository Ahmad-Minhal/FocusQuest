using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Mentor")]
public class MentorController : Controller
{
    private readonly IMentorService _mentorService;

    public MentorController(IMentorService mentorService)
    {
        _mentorService = mentorService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var data = await _mentorService.GetDashboardDataAsync();
        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateChallenge(CreateChallengeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please provide a valid challenge title, target XP, and future end date.";
            return RedirectToAction(nameof(Dashboard));
        }

        try
        {
            var mentorId = User.GetUserId();
            var mentorName = User.Identity?.Name ?? "Mentor";
            var endUtc = DateTime.SpecifyKind(model.EndDate, DateTimeKind.Local).ToUniversalTime();

            var challenge = await _mentorService.PublishChallengeAsync(
                mentorId,
                mentorName,
                model.Title,
                model.Description,
                model.TargetXp,
                endUtc);

            TempData["SuccessMessage"] = $"Challenge '{challenge.Title}' published and broadcast live to students!";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostAnnouncement(CreateAnnouncementViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Announcement title and message are required.";
            return RedirectToAction(nameof(Dashboard));
        }

        try
        {
            var mentorId = User.GetUserId();
            var mentorName = User.Identity?.Name ?? "Mentor";

            await _mentorService.PostAnnouncementAsync(mentorId, mentorName, model.Title, model.Message);
            TempData["SuccessMessage"] = "Announcement posted and delivered live via SignalR!";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }
}
