using FocusQuest.Models;

namespace FocusQuest.ViewModels;

public class RewardsStoreViewModel
{
    public int StudentCoins { get; set; }
    public int StudentXp { get; set; }
    public int StudentLevel { get; set; }
    public List<Reward> AvailableRewards { get; set; } = new();
    public List<RewardRedemption> Redemptions { get; set; } = new();
    public List<Badge> AllBadges { get; set; } = new();
    public HashSet<int> EarnedBadgeIds { get; set; } = new();
}
