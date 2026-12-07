using System.Net;
using System.Net.Http.Json;
using FocusQuest.Data;
using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Models.Api;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FocusQuest.Tests;

/// <summary>
/// Regression tests for resolved bugs (BUG-03, BUG-04, BUG-05) and live HTTP integration tests
/// for Focus Quest REST API & Swagger OpenAPI endpoints.
/// </summary>
public class RegressionAndApiTests
{
    [Fact]
    public void Bug03_UpdateStreak_OutOfOrderPastDate_DoesNotRewindLastValidStudyDate()
    {
        var student = new Student();
        var day1 = new DateOnly(2026, 12, 5);
        var day2 = new DateOnly(2026, 12, 6);
        var olderDate = new DateOnly(2026, 12, 1);

        student.UpdateStreak(day1);
        student.UpdateStreak(day2);
        Assert.Equal(2, student.CurrentStreak);
        Assert.Equal(day2, student.LastValidStudyDate);

        // Out-of-order historical date must not corrupt LastValidStudyDate or streak.
        student.UpdateStreak(olderDate);
        Assert.Equal(2, student.CurrentStreak);
        Assert.Equal(day2, student.LastValidStudyDate);
    }

    [Fact]
    public async Task Bug04_MentorRiskRadar_ExpiredPastExam_IsNotFlaggedAsUrgent()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync("Active Scholar", "active@bahria.edu.pk");
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "Web Eng", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "MVC", null);
        var quest = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Complete Lab", null, "Reading", DateTime.UtcNow.AddDays(3));
        await harness.QuestService.CompleteQuestAsync(student.UserId, quest.QuestId);

        // Insert a historical exam boss whose exam date already passed 10 days ago.
        harness.Db.Exams.Add(new ExamBoss
        {
            UserId = student.UserId,
            CourseId = course.CourseId,
            ExamTitle = "Old Quiz",
            ExamDateUtc = DateTime.UtcNow.AddDays(-10)
        });
        await harness.Db.SaveChangesAsync();

        var dashboard = await harness.MentorService.GetDashboardDataAsync();
        var overview = Assert.Single(dashboard.Students);
        Assert.False(overview.IsAtRisk);
    }

    [Fact]
    public async Task Bug05_AdminUpdateRules_InvalidDailyXpCap_ThrowsValidationException()
    {
        using var harness = new TestServiceHarness();
        var admin = await harness.CreateAdminAsync();

        var badModel = new UpdateRulesViewModel
        {
            DailyXpCap = 0,
            MinSessionMinutes = 15,
            MaxSessionMinutes = 60,
            MinSessionCompletionPercent = 80,
            MaxFailedLoginAttempts = 5,
            LockoutMinutes = 15,
            BossDefeatBonusXp = 100,
            BossDefeatBonusCoins = 50
        };

        await Assert.ThrowsAsync<ValidationException>(() =>
            harness.AdminService.UpdateRulesAsync(admin.UserId, badModel));
    }

    [Fact]
    public async Task Bug05_FocusSession_LinkingCompletedQuest_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "DB", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "SQL", null);
        var quest = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Joins Practice", null, "Practice", DateTime.UtcNow.AddDays(2));

        await harness.QuestService.CompleteQuestAsync(student.UserId, quest.QuestId);

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.FocusSessionService.StartSessionAsync(student.UserId, 25, quest.QuestId));

        Assert.Equal("QUEST_ALREADY_COMPLETED", ex.RuleCode);
    }

    [Fact]
    public async Task MentorAlerts_PostMessageAndChallenge_PersistUnreadPopupsForStudents()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync("PopUp Scholar", "popup@bahria.edu.pk");
        var mentor = await harness.CreateMentorAsync("Engr. Saad", "saad@bahria.edu.pk");

        await harness.MentorService.PostAnnouncementAsync(
            mentor.UserId,
            mentor.Name,
            "Final Viva Reminder",
            "Bring laptops fully charged for live Focus Quest demo.");

        await harness.MentorService.PublishChallengeAsync(
            mentor.UserId,
            mentor.Name,
            "Finals 200 XP Sprint",
            "Complete quests before midnight!",
            200,
            DateTime.UtcNow.AddDays(3));

        var repo = new FocusQuest.Repositories.GamificationRepository(harness.Db);
        var unread = await repo.GetUnreadMentorAlertsAsync(student.UserId);

        Assert.Equal(2, unread.Count);
        Assert.Contains(unread, n => n.Category == "MentorMessage" && n.Title.Contains("Final Viva Reminder"));
        Assert.Contains(unread, n => n.Category == "MentorChallenge" && n.Title.Contains("Finals 200 XP Sprint"));

        await repo.MarkMentorAlertsReadAsync(student.UserId);
        await repo.SaveChangesAsync();

        var afterRead = await repo.GetUnreadMentorAlertsAsync(student.UserId);
        Assert.Empty(afterRead);
    }

    [Fact]
    public async Task Api_HealthRulesSwaggerAndAuthGuard_WorkEndToEnd()
    {
        await using var factory = new FocusQuestWebFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // 1. Health endpoint
        var healthResp = await client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, healthResp.StatusCode);
        var health = await healthResp.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.NotNull(health);
        Assert.Equal("Healthy", health!.Status);

        // 2. Public rules endpoint
        var rulesResp = await client.GetAsync("/api/rules");
        Assert.Equal(HttpStatusCode.OK, rulesResp.StatusCode);
        var rules = await rulesResp.Content.ReadFromJsonAsync<RuleSummaryResponse>();
        Assert.NotNull(rules);
        Assert.Equal(80, rules!.MinSessionCompletionPercent);

        // 3. Swagger OpenAPI document
        var swaggerResp = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, swaggerResp.StatusCode);
        var swaggerBody = await swaggerResp.Content.ReadAsStringAsync();
        Assert.Contains("Focus Quest REST API", swaggerBody);

        // 4. Protected API endpoint returns clean 401 JSON (not HTML redirect)
        var unauthResp = await client.GetAsync("/api/courses");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);

        // 5. Register a student in the test DB, sign in via POST /api/auth/login, and create a course via POST /api/courses
        using (var scope = factory.Services.CreateScope())
        {
            var auth = scope.ServiceProvider.GetRequiredService<FocusQuest.Services.Interfaces.IAuthService>();
            await auth.RegisterAsync("API Tester", "api@bahria.edu.pk", "StrongPass1!", "Student");
        }

        var loginResp = await client.PostAsJsonAsync("/api/auth/login", new ApiLoginRequest("api@bahria.edu.pk", "StrongPass1!"));
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        var me = await loginResp.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.Equal("Student", me!.Role);

        var createCourseResp = await client.PostAsJsonAsync("/api/courses", new CreateCourseRequest("Software Construction", "SEL-311 API Test"));
        Assert.Equal(HttpStatusCode.Created, createCourseResp.StatusCode);

        var coursesResp = await client.GetAsync("/api/courses");
        Assert.Equal(HttpStatusCode.OK, coursesResp.StatusCode);
        var courses = await coursesResp.Content.ReadFromJsonAsync<List<CourseDto>>();
        Assert.NotNull(courses);
        Assert.Single(courses!);
        Assert.Equal("Software Construction", courses[0].CourseName);
    }

    private sealed class FocusQuestWebFactory : WebApplicationFactory<Program>
    {
        private readonly string _tempDbPath = Path.Combine(
            Path.GetTempPath(),
            $"focusquest_test_{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlite($"Data Source={_tempDbPath}"));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();
            if (File.Exists(_tempDbPath))
            {
                try { File.Delete(_tempDbPath); } catch { /* ignore temp cleanup races */ }
            }
        }
    }
}
