using FocusQuest.Hubs;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace FocusQuest.Services;

public class RealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<FocusHub> _hubContext;

    public RealtimeNotifier(IHubContext<FocusHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyBossHpChangedAsync(
        int studentId,
        int examId,
        string examTitle,
        int remainingHealth,
        int readinessPercentage,
        bool isDefeated)
    {
        var payload = new
        {
            examId,
            examTitle,
            remainingHealth,
            readinessPercentage,
            isDefeated
        };

        return _hubContext.Clients
            .Group(FocusHub.GetUserGroup(studentId))
            .SendAsync("BossHpUpdated", payload);
    }

    public Task NotifyLeaderboardUpdatedAsync(string studentName, int xpGained)
    {
        return _hubContext.Clients
            .Group(FocusHub.LeaderboardGroup)
            .SendAsync("LeaderboardUpdated", new { studentName, xpGained, timestampUtc = DateTime.UtcNow });
    }

    public Task NotifyUserToastAsync(int userId, string title, string message, string variant = "ember")
    {
        return _hubContext.Clients
            .Group(FocusHub.GetUserGroup(userId))
            .SendAsync("ReceiveToast", new { title, message, variant });
    }

    public Task NotifyClassAnnouncementAsync(string mentorName, string title, string message)
    {
        return _hubContext.Clients
            .Group(FocusHub.LeaderboardGroup)
            .SendAsync("ClassAnnouncement", new { mentorName, title, message, timestampUtc = DateTime.UtcNow });
    }

    public Task NotifyNewChallengeAsync(string mentorName, string challengeTitle, int targetXp)
    {
        return _hubContext.Clients
            .Group(FocusHub.LeaderboardGroup)
            .SendAsync("ReceiveToast", new
            {
                title = $"New Mentor Challenge by {mentorName}",
                message = $"{challengeTitle} (Target: {targetXp} XP)",
                variant = "gold"
            });
    }
}
