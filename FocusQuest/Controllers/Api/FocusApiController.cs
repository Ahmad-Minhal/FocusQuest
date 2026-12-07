using FocusQuest.Helpers;
using FocusQuest.Models;
using FocusQuest.Models.Api;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers.Api;

/// <summary>
/// Server-synchronized Pomodoro focus session REST API endpoints (BR-06 to BR-09).
/// </summary>
[ApiController]
[Route("api/focus")]
[Authorize(Roles = "Student")]
[Produces("application/json")]
public class FocusApiController : ControllerBase
{
    private readonly IFocusSessionService _focusService;

    public FocusApiController(IFocusSessionService focusService)
    {
        _focusService = focusService;
    }

    /// <summary>
    /// Returns the currently active focus session, if any.
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(FocusSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<FocusSessionDto>> GetActive()
    {
        var session = await _focusService.GetActiveSessionAsync(User.GetUserId());
        if (session is null)
            return NoContent();

        return Ok(ToDto(session));
    }

    /// <summary>
    /// Returns recent Pomodoro focus session history for the authenticated student.
    /// </summary>
    [HttpGet("history")]
    [ProducesResponseType(typeof(List<FocusSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FocusSessionDto>>> GetHistory([FromQuery] int take = 20)
    {
        var sessions = await _focusService.GetSessionHistoryAsync(User.GetUserId(), Math.Clamp(take, 1, 50));
        return Ok(sessions.Select(ToDto).ToList());
    }

    /// <summary>
    /// Starts a new server-timed Pomodoro focus session.
    /// </summary>
    [HttpPost("start")]
    [ProducesResponseType(typeof(FocusSessionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FocusSessionDto>> Start([FromBody] StartFocusRequest request)
    {
        var session = await _focusService.StartSessionAsync(
            User.GetUserId(),
            request.PlannedMinutes,
            request.QuestId);

        return CreatedAtAction(nameof(GetActive), ToDto(session));
    }

    /// <summary>
    /// Completes an active focus session and validates the minimum 80% elapsed duration rule.
    /// </summary>
    [HttpPost("{sessionId:int}/complete")]
    [ProducesResponseType(typeof(FocusCompletionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FocusCompletionResult>> Complete(int sessionId)
    {
        var result = await _focusService.CompleteSessionAsync(User.GetUserId(), sessionId);
        return Ok(result);
    }

    /// <summary>
    /// Abandons an active focus session with zero XP or coin rewards (BR-09).
    /// </summary>
    [HttpPost("{sessionId:int}/abandon")]
    [ProducesResponseType(typeof(FocusSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FocusSessionDto>> Abandon(int sessionId)
    {
        var session = await _focusService.AbandonSessionAsync(User.GetUserId(), sessionId);
        return Ok(ToDto(session));
    }

    private static FocusSessionDto ToDto(FocusSession s) => new(
        s.SessionId,
        s.QuestId,
        s.PlannedDurationMinutes,
        s.ActualDurationMinutes,
        s.Status.ToString(),
        s.IsValid,
        s.XpAwarded,
        s.StartTimeUtc,
        s.EndTimeUtc);
}
