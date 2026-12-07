using FocusQuest.Models.Api;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers.Api;

/// <summary>
/// Public telemetry, accountability rules, and weekly leaderboard REST API endpoints.
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public class PublicApiController : ControllerBase
{
    private readonly IAdminRepository _adminRepository;
    private readonly IAnalyticsService _analyticsService;

    public PublicApiController(IAdminRepository adminRepository, IAnalyticsService analyticsService)
    {
        _adminRepository = adminRepository;
        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Returns live application health and UTC server clock.
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> GetHealth() =>
        Ok(new HealthResponse("Healthy", "FocusQuest", "1.0.0", DateTime.UtcNow));

    /// <summary>
    /// Returns the currently active server-enforced Focus Quest accountability rules.
    /// </summary>
    [HttpGet("rules")]
    [ProducesResponseType(typeof(RuleSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RuleSummaryResponse>> GetRules()
    {
        var rules = await _adminRepository.GetRuleConfigAsync();
        return Ok(new RuleSummaryResponse(
            rules.DailyXpCap,
            rules.MinSessionMinutes,
            rules.MaxSessionMinutes,
            rules.MinSessionCompletionPercent,
            rules.MaxFailedLoginAttempts,
            rules.LockoutMinutes,
            rules.BossDefeatBonusXp,
            rules.BossDefeatBonusCoins,
            rules.UpdatedAtUtc));
    }

    /// <summary>
    /// Returns the 7-day verified XP leaderboard rankings.
    /// </summary>
    [HttpGet("leaderboard")]
    [ProducesResponseType(typeof(List<LeaderboardEntry>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaderboardEntry>>> GetLeaderboard([FromQuery] int take = 10)
    {
        var clampedTake = Math.Clamp(take, 1, 50);
        var entries = await _analyticsService.GetWeeklyLeaderboardAsync(clampedTake);
        return Ok(entries);
    }
}
