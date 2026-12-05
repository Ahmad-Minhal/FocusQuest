using FocusQuest.Models;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.ViewModels;

public class StudentDashboardViewModel
{
    public Student Student { get; set; } = new();
    public int XpEarnedToday { get; set; }
    public int DailyXpCap { get; set; } = 300;
    public FocusSession? ActiveSession { get; set; }
    public List<Course> Courses { get; set; } = new();
    public List<ExamBoss> ExamBosses { get; set; } = new();
    public List<StudyQuest> PendingQuests { get; set; } = new();
    public List<UserBadge> EarnedBadges { get; set; } = new();
    public List<Notification> Notifications { get; set; } = new();
    public List<Announcement> Announcements { get; set; } = new();
    public List<LeaderboardEntry> TopLeaderboard { get; set; } = new();
}

public class ChallengesLeaderboardViewModel
{
    public int CurrentStudentId { get; set; }
    public List<Challenge> Challenges { get; set; } = new();
    public List<LeaderboardEntry> WeeklyLeaderboard { get; set; } = new();
}
