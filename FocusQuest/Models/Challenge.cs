using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models;

public class Challenge
{
    [Key]
    public int ChallengeId { get; set; }

    public int MentorId { get; set; }
    public Mentor? Mentor { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    public int TargetXp { get; set; } = 150;

    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime EndDateUtc { get; set; }

    public List<ChallengeMember> Members { get; set; } = new();

    public bool IsExpired(DateTime utcNow) => utcNow > EndDateUtc;
}

public class ChallengeMember
{
    [Key]
    public int ChallengeMemberId { get; set; }

    public int ChallengeId { get; set; }
    public Challenge? Challenge { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    public int ProgressXp { get; private set; }
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

    public void AddProgressXp(int xp)
    {
        if (xp > 0)
        {
            ProgressXp += xp;
        }
    }
}
