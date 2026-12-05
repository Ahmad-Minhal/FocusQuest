using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public interface IRewardService
{
    Task<List<Reward>> GetActiveRewardsAsync();
    Task<List<RewardRedemption>> GetStudentRedemptionsAsync(int studentId);
    Task<RewardRedemption> RedeemRewardAsync(int studentId, int rewardId);
}
