using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories;
using FocusQuest.Services;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Tests;

internal sealed class NoOpRealtimeNotifier : IRealtimeNotifier
{
    public Task NotifyBossHpChangedAsync(
        int studentId,
        int examId,
        string examTitle,
        int remainingHealth,
        int readinessPercentage,
        bool isDefeated) => Task.CompletedTask;

    public Task NotifyLeaderboardUpdatedAsync(string studentName, int xpGained) => Task.CompletedTask;

    public Task NotifyUserToastAsync(int userId, string title, string message, string variant = "ember") =>
        Task.CompletedTask;

    public Task NotifyClassAnnouncementAsync(string mentorName, string title, string message) =>
        Task.CompletedTask;

    public Task NotifyNewChallengeAsync(string mentorName, string challengeTitle, int targetXp) =>
        Task.CompletedTask;
}

internal sealed class TestServiceHarness : IDisposable
{
    private readonly SqliteConnection _connection;

    public AppDbContext Db { get; }
    public AuthService AuthService { get; }
    public CourseService CourseService { get; }
    public BossBattleService BossBattleService { get; }
    public BadgeService BadgeService { get; }
    public RewardService RewardService { get; }
    public QuestService QuestService { get; }
    public FocusSessionService FocusSessionService { get; }
    public ChallengeService ChallengeService { get; }
    public AnalyticsService AnalyticsService { get; }
    public MentorService MentorService { get; }
    public AdminService AdminService { get; }

    public TestServiceHarness()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new AppDbContext(options);
        Db.Database.EnsureCreated();

        var userRepo = new UserRepository(Db);
        var courseRepo = new CourseRepository(Db);
        var questRepo = new QuestRepository(Db);
        var sessionRepo = new FocusSessionRepository(Db);
        var gamificationRepo = new GamificationRepository(Db);
        var adminRepo = new AdminRepository(Db);
        var notifier = new NoOpRealtimeNotifier();
        var hasher = new PasswordHasher<User>();

        AuthService = new AuthService(userRepo, adminRepo, hasher);
        CourseService = new CourseService(courseRepo);
        BossBattleService = new BossBattleService(courseRepo, adminRepo);
        BadgeService = new BadgeService(gamificationRepo, questRepo, sessionRepo, courseRepo);
        RewardService = new RewardService(gamificationRepo, userRepo);
        QuestService = new QuestService(
            questRepo,
            courseRepo,
            userRepo,
            sessionRepo,
            gamificationRepo,
            adminRepo,
            BossBattleService,
            BadgeService,
            notifier);
        FocusSessionService = new FocusSessionService(
            sessionRepo,
            questRepo,
            userRepo,
            gamificationRepo,
            adminRepo,
            BossBattleService,
            BadgeService,
            notifier);
        ChallengeService = new ChallengeService(gamificationRepo);
        AnalyticsService = new AnalyticsService(sessionRepo, questRepo, courseRepo, userRepo);
        MentorService = new MentorService(
            userRepo,
            gamificationRepo,
            ChallengeService,
            AnalyticsService,
            notifier);
        AdminService = new AdminService(adminRepo, userRepo, gamificationRepo);
    }

    public async Task<Student> CreateStudentAsync(string name = "Ahmad Student", string email = "ahmad@bahria.edu.pk")
    {
        var user = await AuthService.RegisterAsync(name, email, "StrongPass1!", "Student");
        return (Student)user;
    }

    public async Task<Mentor> CreateMentorAsync(string name = "Dr. Saad", string email = "mentor@bahria.edu.pk")
    {
        var user = await AuthService.RegisterAsync(name, email, "StrongPass1!", "Mentor");
        return (Mentor)user;
    }

    public async Task<Admin> CreateAdminAsync(string name = "System Admin", string email = "admin@bahria.edu.pk")
    {
        var user = await AuthService.RegisterAsync(name, email, "StrongPass1!", "Admin");
        return (Admin)user;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
