using FocusQuest.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FocusQuest.Hubs;

/// <summary>
/// Real-time SignalR hub pushing live Exam Boss HP updates, weekly leaderboard activity,
/// badge unlocks, and mentor announcements without page refreshes.
/// </summary>
[Authorize]
public class FocusHub : Hub
{
    public const string LeaderboardGroup = "leaderboard";
    public const string StaffGroup = "staff";

    public static string GetUserGroup(int userId) => $"user-{userId}";

    public override async Task OnConnectedAsync()
    {
        if (Context.User is not null)
        {
            var userId = Context.User.GetUserId();
            if (userId > 0)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, GetUserGroup(userId));
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, LeaderboardGroup);

            if (Context.User.IsInRole("Mentor") || Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);
            }
        }

        await base.OnConnectedAsync();
    }
}
