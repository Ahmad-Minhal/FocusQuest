using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models;

/// <summary>
/// Configurable business rule thresholds managed by Admin.
/// </summary>
public class SystemRuleConfig
{
    [Key]
    public int RuleConfigId { get; set; }

    public int DailyXpCap { get; set; } = 300;
    public int MinSessionMinutes { get; set; } = 15;
    public int MaxSessionMinutes { get; set; } = 60;
    public int MinSessionCompletionPercent { get; set; } = 80;
    public int MaxFailedLoginAttempts { get; set; } = 5;
    public int LockoutMinutes { get; set; } = 15;
    public int BossDefeatBonusXp { get; set; } = 100;
    public int BossDefeatBonusCoins { get; set; } = 50;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    [Key]
    public int AuditLogId { get; set; }

    public int? AdminId { get; set; }
    public Admin? Admin { get; set; }

    [Required, StringLength(100)]
    public string Action { get; set; } = string.Empty;

    [StringLength(500)]
    public string Details { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
