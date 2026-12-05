using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models;

public class Reward
{
    [Key]
    public int RewardId { get; set; }

    [Required, StringLength(120)]
    public string RewardName { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int CoinCost { get; set; }

    [StringLength(400)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public List<RewardRedemption> Redemptions { get; set; } = new();
}

public class RewardRedemption
{
    [Key]
    public int RedemptionId { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    public int RewardId { get; set; }
    public Reward? Reward { get; set; }

    public int CoinsSpent { get; set; }
    public DateTime RedeemedAtUtc { get; set; } = DateTime.UtcNow;
}
