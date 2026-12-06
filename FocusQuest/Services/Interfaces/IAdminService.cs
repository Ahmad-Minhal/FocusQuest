using FocusQuest.Models;
using FocusQuest.ViewModels;

namespace FocusQuest.Services.Interfaces;

public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardDataAsync();
    Task<SystemRuleConfig> UpdateRulesAsync(int adminId, UpdateRulesViewModel model);
    Task<User> ToggleUserActiveAsync(int adminId, int targetUserId);
    Task<User> UnlockUserAsync(int adminId, int targetUserId);
    Task<Reward> CreateRewardAsync(int adminId, CreateRewardViewModel model);
    Task<Reward> ToggleRewardActiveAsync(int adminId, int rewardId);
}
