using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models.Api;

public record HealthResponse(
    string Status,
    string Application,
    string Version,
    DateTime ServerTimeUtc);

public record RuleSummaryResponse(
    int DailyXpCap,
    int MinSessionMinutes,
    int MaxSessionMinutes,
    int MinSessionCompletionPercent,
    int MaxFailedLoginAttempts,
    int LockoutMinutes,
    int BossDefeatBonusXp,
    int BossDefeatBonusCoins,
    DateTime UpdatedAtUtc);

public record ApiLoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record CurrentUserResponse(
    int UserId,
    string Name,
    string Email,
    string Role,
    string DashboardRoute);

public record CourseDto(
    int CourseId,
    string CourseName,
    string? Description,
    int TopicCount,
    int ActiveBossCount,
    DateTime CreatedAtUtc);

public record CreateCourseRequest(
    [Required, StringLength(120)] string CourseName,
    [StringLength(500)] string? Description);

public record QuestDto(
    int QuestId,
    int TopicId,
    string? TopicName,
    string Title,
    string? Description,
    string QuestType,
    string Status,
    int XpReward,
    DateTime DeadlineUtc,
    DateTime? CompletedAtUtc);

public record CreateQuestRequest(
    [Required] int TopicId,
    [Required, StringLength(150)] string Title,
    [StringLength(600)] string? Description,
    [Required] string QuestType,
    [Required] DateTime DeadlineUtc);

public record StartFocusRequest(
    [Range(5, 180)] int PlannedMinutes,
    int? QuestId);

public record FocusSessionDto(
    int SessionId,
    int? QuestId,
    int PlannedDurationMinutes,
    int ActualDurationMinutes,
    string Status,
    bool IsValid,
    int XpAwarded,
    DateTime StartTimeUtc,
    DateTime? EndTimeUtc);
