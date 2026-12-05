using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Manages reward catalog browsing and coin-based redemptions.
/// Enforces BR-13 (insufficient coins rejection via Student.SpendCoins).
/// </summary>
public class RewardService : IRewardService
{
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IUserRepository _userRepository;

    public RewardService(IGamificationRepository gamificationRepository, IUserRepository userRepository)
    {
        _gamificationRepository = gamificationRepository;
        _userRepository = userRepository;
    }

    public Task<List<Reward>> GetActiveRewardsAsync() =>
        _gamificationRepository.GetActiveRewardsAsync();

    public Task<List<RewardRedemption>> GetStudentRedemptionsAsync(int studentId) =>
        _gamificationRepository.GetRedemptionsByStudentAsync(studentId);

    public async Task<RewardRedemption> RedeemRewardAsync(int studentId, int rewardId)
    {
        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        var reward = await _gamificationRepository.GetRewardByIdAsync(rewardId);
        if (reward is null || !reward.IsActive)
            throw new RecordNotFoundException("Reward", rewardId);

        // Encapsulated validation throws RuleViolationException if balance < CoinCost (BR-13, T14).
        student.SpendCoins(reward.CoinCost);

        var redemption = new RewardRedemption
        {
            UserId = student.UserId,
            RewardId = reward.RewardId,
            CoinsSpent = reward.CoinCost,
            RedeemedAtUtc = DateTime.UtcNow
        };

        await _gamificationRepository.AddRedemptionAsync(redemption);
        await _gamificationRepository.AddNotificationAsync(new Notification
        {
            UserId = student.UserId,
            Title = "Reward Redeemed",
            Message = $"You redeemed '{reward.RewardName}' for {reward.CoinCost} coins.",
            Category = "Reward",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _gamificationRepository.SaveChangesAsync();
        return redemption;
    }
}
