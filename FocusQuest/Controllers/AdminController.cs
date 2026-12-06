using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var model = await _adminService.GetDashboardDataAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRules(UpdateRulesViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please enter valid rule thresholds within allowed bounds.";
            return RedirectToAction(nameof(Dashboard));
        }

        try
        {
            await _adminService.UpdateRulesAsync(User.GetUserId(), model);
            TempData["SuccessMessage"] = "System accountability rules updated and recorded in audit log.";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserActive(int userId)
    {
        try
        {
            var user = await _adminService.ToggleUserActiveAsync(User.GetUserId(), userId);
            TempData["SuccessMessage"] = $"Account '{user.Email}' is now {(user.IsActive ? "Active" : "Deactivated")}.";
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RecordNotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnlockUser(int userId)
    {
        try
        {
            var user = await _adminService.UnlockUserAsync(User.GetUserId(), userId);
            TempData["SuccessMessage"] = $"Account '{user.Email}' unlocked and failed login counter reset.";
        }
        catch (RecordNotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReward(CreateRewardViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please enter a valid reward name and coin cost.";
            return RedirectToAction(nameof(Dashboard));
        }

        try
        {
            var reward = await _adminService.CreateRewardAsync(User.GetUserId(), model);
            TempData["SuccessMessage"] = $"Reward '{reward.RewardName}' ({reward.CoinCost} coins) added to Dragon Vault.";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRewardActive(int rewardId)
    {
        try
        {
            var reward = await _adminService.ToggleRewardActiveAsync(User.GetUserId(), rewardId);
            TempData["SuccessMessage"] = $"Reward '{reward.RewardName}' is now {(reward.IsActive ? "Visible" : "Hidden")} in store.";
        }
        catch (RecordNotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Dashboard));
    }
}
