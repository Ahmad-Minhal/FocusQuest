using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class RewardsController : Controller
{
    private readonly IRewardService _rewardService;
    private readonly IBadgeService _badgeService;
    private readonly IUserRepository _userRepository;

    public RewardsController(
        IRewardService rewardService,
        IBadgeService badgeService,
        IUserRepository userRepository)
    {
        _rewardService = rewardService;
        _badgeService = badgeService;
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var studentId = User.GetUserId();
        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        var userBadges = await _badgeService.GetStudentBadgesAsync(studentId);
        var model = new RewardsStoreViewModel
        {
            StudentCoins = student.Coins,
            StudentXp = student.Xp,
            StudentLevel = student.Level,
            AvailableRewards = await _rewardService.GetActiveRewardsAsync(),
            Redemptions = await _rewardService.GetStudentRedemptionsAsync(studentId),
            AllBadges = await _badgeService.GetAllBadgesAsync(),
            EarnedBadgeIds = userBadges.Select(ub => ub.BadgeId).ToHashSet()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Redeem(int rewardId)
    {
        var studentId = User.GetUserId();
        try
        {
            var redemption = await _rewardService.RedeemRewardAsync(studentId, rewardId);
            TempData["SuccessMessage"] = $"Reward redeemed successfully! Spent {redemption.CoinsSpent} coins.";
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
