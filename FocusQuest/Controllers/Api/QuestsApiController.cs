using FocusQuest.Helpers;
using FocusQuest.Models.Api;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers.Api;

/// <summary>
/// Polymorphic study quest REST API endpoints enforcing BR-04, BR-05, BR-10, and BR-12.
/// </summary>
[ApiController]
[Route("api/quests")]
[Authorize(Roles = "Student")]
[Produces("application/json")]
public class QuestsApiController : ControllerBase
{
    private readonly IQuestService _questService;

    public QuestsApiController(IQuestService questService)
    {
        _questService = questService;
    }

    /// <summary>
    /// Lists all study quests belonging to the authenticated student.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<QuestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<QuestDto>>> GetQuests()
    {
        var quests = await _questService.GetStudentQuestsAsync(User.GetUserId());
        var result = quests.Select(q => new QuestDto(
            q.QuestId,
            q.TopicId,
            q.Topic?.TopicName,
            q.Title,
            q.Description,
            q.QuestTypeName,
            q.Status.ToString(),
            q.XpReward,
            q.DeadlineUtc,
            q.CompletedAtUtc)).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Creates a new Reading, Practice, or Revision quest under one of the student's topics.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(QuestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<QuestDto>> CreateQuest([FromBody] CreateQuestRequest request)
    {
        var quest = await _questService.CreateQuestAsync(
            User.GetUserId(),
            request.TopicId,
            request.Title,
            request.Description,
            request.QuestType,
            request.DeadlineUtc.Kind == DateTimeKind.Utc ? request.DeadlineUtc : request.DeadlineUtc.ToUniversalTime());

        var dto = new QuestDto(
            quest.QuestId,
            quest.TopicId,
            quest.Topic?.TopicName,
            quest.Title,
            quest.Description,
            quest.QuestTypeName,
            quest.Status.ToString(),
            quest.XpReward,
            quest.DeadlineUtc,
            quest.CompletedAtUtc);

        return CreatedAtAction(nameof(GetQuests), new { id = quest.QuestId }, dto);
    }

    /// <summary>
    /// Completes a quest polymorphically, awarding capped XP, coins, and Exam Boss damage.
    /// </summary>
    [HttpPost("{questId:int}/complete")]
    [ProducesResponseType(typeof(QuestCompletionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<QuestCompletionResult>> CompleteQuest(int questId)
    {
        var result = await _questService.CompleteQuestAsync(User.GetUserId(), questId);
        return Ok(result);
    }
}
