using System.ComponentModel.DataAnnotations;
using FocusQuest.Exceptions;
using ValidationException = FocusQuest.Exceptions.ValidationException;

namespace FocusQuest.Models;

public enum FocusSessionStatus
{
    Active = 0,
    CompletedValid = 1,
    CompletedInvalid = 2,
    Abandoned = 3
}

/// <summary>
/// Server-synchronized Pomodoro focus session (BR-06, BR-07, BR-08, BR-09).
/// Start time is stored on the server so refreshing the browser cannot cheat the timer.
/// </summary>
public class FocusSession
{
    [Key]
    public int SessionId { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    public int? QuestId { get; set; }
    public StudyQuest? Quest { get; set; }

    public DateTime StartTimeUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EndTimeUtc { get; private set; }

    public int PlannedDurationMinutes { get; set; }
    public int ActualDurationMinutes { get; private set; }

    // Encapsulated session status and validation outcome.
    public FocusSessionStatus Status { get; private set; } = FocusSessionStatus.Active;
    public bool IsValid { get; private set; }
    public int XpAwarded { get; private set; }

    /// <summary>
    /// Completes an active session using server time and validates the 80% completion rule (BR-07).
    /// </summary>
    public bool Complete(DateTime utcNow, double minimumCompletionRatio = 0.80)
    {
        if (Status != FocusSessionStatus.Active)
            throw new RuleViolationException(
                "This focus session has already ended.",
                "SESSION_ALREADY_ENDED");

        var elapsedMinutes = Math.Max(0, (int)Math.Floor((utcNow - StartTimeUtc).TotalMinutes));
        ActualDurationMinutes = elapsedMinutes;
        EndTimeUtc = utcNow;

        var requiredMinutes = PlannedDurationMinutes * minimumCompletionRatio;
        IsValid = elapsedMinutes >= requiredMinutes;
        Status = IsValid ? FocusSessionStatus.CompletedValid : FocusSessionStatus.CompletedInvalid;

        return IsValid;
    }

    /// <summary>
    /// Marks the session as abandoned with zero XP or rewards (BR-09).
    /// </summary>
    public void Abandon(DateTime utcNow)
    {
        if (Status != FocusSessionStatus.Active)
            throw new RuleViolationException(
                "This focus session has already ended.",
                "SESSION_ALREADY_ENDED");

        ActualDurationMinutes = Math.Max(0, (int)Math.Floor((utcNow - StartTimeUtc).TotalMinutes));
        EndTimeUtc = utcNow;
        IsValid = false;
        XpAwarded = 0;
        Status = FocusSessionStatus.Abandoned;
    }

    public void RecordXpAwarded(int xp)
    {
        if (!IsValid)
            throw new RuleViolationException(
                "XP cannot be awarded to an invalid or abandoned focus session.",
                "INVALID_SESSION_REWARD");

        if (xp < 0)
            throw new ValidationException("XP cannot be negative.", nameof(xp));

        XpAwarded = xp;
    }
}
