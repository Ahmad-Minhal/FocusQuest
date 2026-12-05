using System.ComponentModel.DataAnnotations;
using FocusQuest.Exceptions;
using ValidationException = FocusQuest.Exceptions.ValidationException;

namespace FocusQuest.Models;

public enum QuestStatus
{
    Pending = 0,
    Completed = 1
}

/// <summary>
/// Abstract base class for study quests (demonstrates Inheritance & Polymorphism).
/// Services operate on StudyQuest and invoke overridden CalculateXp() and CalculateBossDamage().
/// </summary>
public abstract class StudyQuest
{
    [Key]
    public int QuestId { get; set; }

    public int TopicId { get; set; }
    public Topic? Topic { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    public DateTime DeadlineUtc { get; set; }

    // Encapsulated completion state (BR-05: completed quests cannot be completed again).
    public QuestStatus Status { get; private set; } = QuestStatus.Pending;
    public DateTime? CompletedAtUtc { get; private set; }
    public int XpReward { get; private set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<FocusSession> FocusSessions { get; set; } = new();

    public abstract string QuestTypeName { get; }
    public abstract int CalculateXp();
    public abstract int CalculateBossDamage();

    public void MarkCompleted(DateTime utcNow, int creditedXp)
    {
        if (Status == QuestStatus.Completed)
            throw new RuleViolationException(
                "This quest has already been completed and cannot be completed again.",
                "QUEST_ALREADY_COMPLETED");

        if (creditedXp < 0)
            throw new ValidationException("Credited XP cannot be negative.", nameof(creditedXp));

        Status = QuestStatus.Completed;
        CompletedAtUtc = utcNow;
        XpReward = creditedXp;
    }
}

public class ReadingQuest : StudyQuest
{
    public override string QuestTypeName => "Reading";
    public override int CalculateXp() => 15;
    public override int CalculateBossDamage() => 8;
}

public class PracticeQuest : StudyQuest
{
    public override string QuestTypeName => "Practice";
    public override int CalculateXp() => 30;
    public override int CalculateBossDamage() => 18;
}

public class RevisionQuest : StudyQuest
{
    public override string QuestTypeName => "Revision";
    public override int CalculateXp() => 20;
    public override int CalculateBossDamage() => 12;
}
