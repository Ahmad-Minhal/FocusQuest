using System.ComponentModel.DataAnnotations;
using FocusQuest.Exceptions;
using ValidationException = FocusQuest.Exceptions.ValidationException;

namespace FocusQuest.Models;

/// <summary>
/// Abstract base class for all Focus Quest users (demonstrates Inheritance & Encapsulation).
/// Extended by Student, Mentor, and Admin.
/// </summary>
public abstract class User
{
    [Key]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Encapsulated account-lockout state (BR-02: 5 failed logins -> 15 min lockout).
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockoutEndUtc { get; private set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    // Polymorphic role metadata overridden by each user subclass.
    public abstract string RoleName { get; }
    public abstract string GetDashboardRoute();

    public bool IsLockedOut(DateTime utcNow) =>
        LockoutEndUtc.HasValue && LockoutEndUtc.Value > utcNow;

    public void RecordFailedLogin(DateTime utcNow, int maxAttempts = 5, int lockoutMinutes = 15)
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= maxAttempts)
        {
            LockoutEndUtc = utcNow.AddMinutes(lockoutMinutes);
            FailedLoginAttempts = 0;
        }
    }

    public void ResetFailedLogins()
    {
        FailedLoginAttempts = 0;
        LockoutEndUtc = null;
    }
}

public class Student : User
{
    // Encapsulated gamification properties: modified only through validated methods.
    public int Xp { get; private set; }
    public int Coins { get; private set; }
    public int CurrentStreak { get; private set; }
    public DateOnly? LastValidStudyDate { get; private set; }

    public int Level => (Xp / 100) + 1;

    public override string RoleName => "Student";
    public override string GetDashboardRoute() => "/Student/Dashboard";

    public List<Course> Courses { get; set; } = new();
    public List<ExamBoss> ExamBosses { get; set; } = new();
    public List<FocusSession> FocusSessions { get; set; } = new();
    public List<UserBadge> UserBadges { get; set; } = new();
    public List<RewardRedemption> Redemptions { get; set; } = new();
    public List<ChallengeMember> ChallengeMemberships { get; set; } = new();

    /// <summary>
    /// Adds XP while enforcing the daily XP cap (BR-12) and awards proportional coins.
    /// Returns the actual XP credited after applying the daily cap.
    /// </summary>
    public int AddXp(int requestedXp, int xpEarnedToday, int dailyXpCap)
    {
        if (requestedXp <= 0)
            throw new ValidationException("XP amount must be greater than zero.", nameof(requestedXp));

        if (dailyXpCap <= 0)
            throw new ValidationException("Daily XP cap must be greater than zero.", nameof(dailyXpCap));

        var remainingAllowance = Math.Max(0, dailyXpCap - xpEarnedToday);
        var creditedXp = Math.Min(requestedXp, remainingAllowance);

        if (creditedXp > 0)
        {
            Xp += creditedXp;
            var earnedCoins = Math.Max(1, creditedXp / 2);
            Coins += earnedCoins;
        }

        return creditedXp;
    }

    /// <summary>
    /// Credits one-time bonus XP and coins (for example, defeating an Exam Boss).
    /// </summary>
    public void AddBonusReward(int bonusXp, int bonusCoins)
    {
        if (bonusXp < 0 || bonusCoins < 0)
            throw new ValidationException("Bonus XP and coins cannot be negative.");

        Xp += bonusXp;
        Coins += bonusCoins;
    }

    /// <summary>
    /// Deducts coins when redeeming a reward, enforcing BR-13 (sufficient balance).
    /// </summary>
    public void SpendCoins(int coinCost)
    {
        if (coinCost <= 0)
            throw new ValidationException("Coin cost must be greater than zero.", nameof(coinCost));

        if (Coins < coinCost)
            throw new RuleViolationException(
                "You do not have enough coins to redeem this reward.",
                "INSUFFICIENT_COINS");

        Coins -= coinCost;
    }

    /// <summary>
    /// Updates study streak only when a valid focus session is completed on a given date.
    /// </summary>
    public void UpdateStreak(DateOnly studyDate)
    {
        if (LastValidStudyDate is null)
        {
            CurrentStreak = 1;
            LastValidStudyDate = studyDate;
            return;
        }

        if (LastValidStudyDate.Value == studyDate)
            return;

        if (LastValidStudyDate.Value.AddDays(1) == studyDate)
        {
            CurrentStreak++;
        }
        else if (studyDate > LastValidStudyDate.Value)
        {
            CurrentStreak = 1;
        }

        LastValidStudyDate = studyDate;
    }
}

public class Mentor : User
{
    [StringLength(100)]
    public string? Department { get; set; } = "Software Engineering";

    public override string RoleName => "Mentor";
    public override string GetDashboardRoute() => "/Mentor/Dashboard";

    public List<Challenge> CreatedChallenges { get; set; } = new();
    public List<Announcement> Announcements { get; set; } = new();
}

public class Admin : User
{
    public override string RoleName => "Admin";
    public override string GetDashboardRoute() => "/Admin/Dashboard";

    public List<AuditLog> AuditLogs { get; set; } = new();
}
