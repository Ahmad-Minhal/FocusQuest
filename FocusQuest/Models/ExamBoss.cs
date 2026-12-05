using System.ComponentModel.DataAnnotations;
using FocusQuest.Exceptions;
using ValidationException = FocusQuest.Exceptions.ValidationException;

namespace FocusQuest.Models;

/// <summary>
/// Represents an upcoming examination as a Boss whose health drops from 100 to 0
/// only when validated quests or focus sessions are completed (BR-10, BR-11).
/// </summary>
public class ExamBoss
{
    [Key]
    public int ExamId { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, StringLength(150)]
    public string ExamTitle { get; set; } = string.Empty;

    public DateTime ExamDateUtc { get; set; }

    // Encapsulated Boss HP (always clamped between 0 and 100).
    public int BossHealth { get; private set; } = 100;
    public bool DefeatBonusAwarded { get; private set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsDefeated => BossHealth == 0;
    public int ReadinessPercentage => 100 - BossHealth;

    /// <summary>
    /// Applies damage to Boss HP, keeping it strictly between 0 and 100 (BR-10).
    /// Returns the actual HP reduced.
    /// </summary>
    public int ApplyDamage(int damage)
    {
        if (damage <= 0)
            throw new ValidationException("Boss damage must be greater than zero.", nameof(damage));

        if (BossHealth == 0)
            return 0;

        var previousHealth = BossHealth;
        BossHealth = Math.Max(0, BossHealth - damage);
        return previousHealth - BossHealth;
    }

    /// <summary>
    /// Ensures the Boss defeat bonus is granted at most once per exam (BR-11).
    /// </summary>
    public bool TryClaimDefeatBonus()
    {
        if (!IsDefeated || DefeatBonusAwarded)
            return false;

        DefeatBonusAwarded = true;
        return true;
    }
}
