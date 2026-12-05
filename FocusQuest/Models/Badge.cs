using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models;

public class Badge
{
    [Key]
    public int BadgeId { get; set; }

    [Required, StringLength(60)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string Description { get; set; } = string.Empty;

    [StringLength(40)]
    public string Icon { get; set; } = "award";

    public List<UserBadge> UserBadges { get; set; } = new();
}

public class UserBadge
{
    [Key]
    public int UserBadgeId { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    public int BadgeId { get; set; }
    public Badge? Badge { get; set; }

    public DateTime EarnedAtUtc { get; set; } = DateTime.UtcNow;
}
