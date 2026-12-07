using FocusQuest.Exceptions;
using FocusQuest.Models;

namespace FocusQuest.Tests;

/// <summary>
/// Automated xUnit test suite covering all 15 Focus Quest accountability rules (T01-T15 / BR-01 to BR-15).
/// </summary>
public class AccountabilityRulesTests
{
    [Fact]
    public async Task T01_Register_DuplicateEmail_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        await harness.CreateStudentAsync("Ahmad Minhal", "duplicate@bahria.edu.pk");

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.AuthService.RegisterAsync("Another Student", "DUPLICATE@bahria.edu.pk", "StrongPass1!", "Student"));

        Assert.Equal("EMAIL_ALREADY_EXISTS", ex.RuleCode);
    }

    [Fact]
    public async Task T02_Login_FiveFailedAttempts_LocksAccountFor15Minutes()
    {
        using var harness = new TestServiceHarness();
        await harness.CreateStudentAsync("Lockout User", "lockout@bahria.edu.pk");

        for (var i = 0; i < 4; i++)
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                harness.AuthService.LoginAsync("lockout@bahria.edu.pk", "WrongPass9!"));
        }

        // 5th consecutive failed login triggers BR-02 lockout.
        var lockedEx = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.AuthService.LoginAsync("lockout@bahria.edu.pk", "WrongPass9!"));
        Assert.Equal("ACCOUNT_LOCKED", lockedEx.RuleCode);

        // Even with the right password during lockout window, access stays blocked.
        var blockedEx = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.AuthService.LoginAsync("lockout@bahria.edu.pk", "StrongPass1!"));
        Assert.Equal("ACCOUNT_LOCKED", blockedEx.RuleCode);
    }

    [Fact]
    public async Task T03_CreateCourse_DuplicateCourseNameForSameStudent_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();

        await harness.CourseService.CreateCourseAsync(student.UserId, "Software Construction", "SEL-311");

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.CourseService.CreateCourseAsync(student.UserId, "software construction", "Duplicate"));

        Assert.Equal("DUPLICATE_COURSE_NAME", ex.RuleCode);
    }

    [Fact]
    public async Task T04_CreateQuest_PastDeadline_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "DSA", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "Graphs", null);

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.QuestService.CreateQuestAsync(
                student.UserId,
                topic.TopicId,
                "Past Quest",
                null,
                "Practice",
                DateTime.UtcNow.AddHours(-2)));

        Assert.Equal("PAST_QUEST_DEADLINE", ex.RuleCode);
    }

    [Fact]
    public async Task T05_CompleteQuest_AlreadyCompleted_BlocksDuplicateXp()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "OS", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "Deadlocks", null);
        var quest = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Solve Banker's Algorithm", null, "Practice", DateTime.UtcNow.AddDays(2));

        var first = await harness.QuestService.CompleteQuestAsync(student.UserId, quest.QuestId);
        Assert.Equal(30, first.CreditedXp);

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.QuestService.CompleteQuestAsync(student.UserId, quest.QuestId));

        Assert.Equal("QUEST_ALREADY_COMPLETED", ex.RuleCode);
        Assert.Equal(30, student.Xp);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(75)]
    public async Task T06_StartFocusSession_OutsideAllowedRange_ThrowsValidationException(int minutes)
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();

        await Assert.ThrowsAsync<ValidationException>(() =>
            harness.FocusSessionService.StartSessionAsync(student.UserId, minutes, null));
    }

    [Fact]
    public async Task T07_CompleteFocusSession_Below80Percent_InvalidAndZeroXp()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var session = await harness.FocusSessionService.StartSessionAsync(student.UserId, 25, null);

        // 10 / 25 minutes = 40% (< 80% minimum threshold).
        var result = await harness.FocusSessionService.CompleteSessionAsync(
            student.UserId,
            session.SessionId,
            session.StartTimeUtc.AddMinutes(10));

        Assert.False(result.IsValid);
        Assert.Equal(0, result.CreditedXp);
        Assert.Equal(0, student.Xp);
        Assert.Equal(0, student.CurrentStreak);
    }

    [Fact]
    public async Task T08_StartFocusSession_WhileActiveSessionExists_BlocksOverlap()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        await harness.FocusSessionService.StartSessionAsync(student.UserId, 25, null);

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.FocusSessionService.StartSessionAsync(student.UserId, 30, null));

        Assert.Equal("OVERLAPPING_FOCUS_SESSION", ex.RuleCode);
    }

    [Fact]
    public async Task T09_AbandonFocusSession_AwardsZeroXpAndNoStreak()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var session = await harness.FocusSessionService.StartSessionAsync(student.UserId, 30, null);

        var abandoned = await harness.FocusSessionService.AbandonSessionAsync(student.UserId, session.SessionId);

        Assert.Equal(FocusSessionStatus.Abandoned, abandoned.Status);
        Assert.False(abandoned.IsValid);
        Assert.Equal(0, abandoned.XpAwarded);
        Assert.Equal(0, student.Xp);
        Assert.Equal(0, student.CurrentStreak);
    }

    [Fact]
    public async Task T10_PolymorphicQuests_DealDistinctBossDamageAndClampHpAtZero()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "Compilers", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "Parsing", null);
        var boss = await harness.CourseService.CreateExamBossAsync(
            course.CourseId, student.UserId, "Midterm Boss", DateTime.UtcNow.AddDays(5));

        var reading = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Read Ch.1", null, "Reading", DateTime.UtcNow.AddDays(2));
        var revision = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Revise Grammar", null, "Revision", DateTime.UtcNow.AddDays(2));
        var practice = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Build LL(1) Table", null, "Practice", DateTime.UtcNow.AddDays(2));

        var r1 = await harness.QuestService.CompleteQuestAsync(student.UserId, reading.QuestId);
        var r2 = await harness.QuestService.CompleteQuestAsync(student.UserId, revision.QuestId);
        var r3 = await harness.QuestService.CompleteQuestAsync(student.UserId, practice.QuestId);

        Assert.Equal(15, r1.CreditedXp);
        Assert.Equal(20, r2.CreditedXp);
        Assert.Equal(30, r3.CreditedXp);
        // Boss HP: 100 - 8 (Reading) - 12 (Revision) - 18 (Practice) = 62
        Assert.Equal(62, boss.BossHealth);

        // Excess damage clamps cleanly at 0 (never negative).
        boss.ApplyDamage(500);
        Assert.Equal(0, boss.BossHealth);
        Assert.True(boss.IsDefeated);
    }

    [Fact]
    public async Task T11_DefeatExamBoss_GrantsOneTimeDefeatBonusOnlyOnce()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "Networks", null);
        var boss = await harness.CourseService.CreateExamBossAsync(
            course.CourseId, student.UserId, "Final Exam Boss", DateTime.UtcNow.AddDays(10));

        var firstKill = await harness.BossBattleService.ApplyCourseDamageAsync(student, course.CourseId, 100);
        Assert.NotNull(firstKill);
        Assert.True(firstKill!.DefeatedNow);
        Assert.Equal(0, firstKill.RemainingHealth);
        Assert.Equal(100, firstKill.BonusXp);
        Assert.Equal(50, firstKill.BonusCoins);

        var xpAfterFirst = student.Xp;
        var coinsAfterFirst = student.Coins;

        // Second claim attempt returns false and grants no extra bonus.
        Assert.False(boss.TryClaimDefeatBonus());
        Assert.Equal(xpAfterFirst, student.Xp);
        Assert.Equal(coinsAfterFirst, student.Coins);
    }

    [Fact]
    public async Task T12_DailyXpCap_LimitsCreditedXpAcrossQuests()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var rules = await harness.Db.SystemRuleConfigs.FindAsync(1);
        Assert.NotNull(rules);
        rules!.DailyXpCap = 50;
        await harness.Db.SaveChangesAsync();

        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "AI", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "Search", null);

        var q1 = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "A* Practice 1", null, "Practice", DateTime.UtcNow.AddDays(1));
        var q2 = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "A* Practice 2", null, "Practice", DateTime.UtcNow.AddDays(1));

        var first = await harness.QuestService.CompleteQuestAsync(student.UserId, q1.QuestId);
        var second = await harness.QuestService.CompleteQuestAsync(student.UserId, q2.QuestId);

        Assert.Equal(30, first.CreditedXp);
        Assert.Equal(20, second.CreditedXp); // Capped at 50 daily XP!
        Assert.Equal(50, student.Xp);
    }

    [Fact]
    public async Task T13_RedeemReward_InsufficientCoins_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var rewards = await harness.RewardService.GetActiveRewardsAsync();
        Assert.NotEmpty(rewards);

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.RewardService.RedeemRewardAsync(student.UserId, rewards[0].RewardId));

        Assert.Equal("INSUFFICIENT_COINS", ex.RuleCode);
    }

    [Fact]
    public async Task T14_BadgeEvaluation_HashSetPreventsDuplicateBadgeAwards()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var course = await harness.CourseService.CreateCourseAsync(student.UserId, "SE", null);
        var topic = await harness.CourseService.AddTopicAsync(course.CourseId, student.UserId, "Testing", null);
        var quest = await harness.QuestService.CreateQuestAsync(
            student.UserId, topic.TopicId, "Write Unit Tests", null, "Reading", DateTime.UtcNow.AddDays(2));

        await harness.QuestService.CompleteQuestAsync(student.UserId, quest.QuestId);
        var badgesAfterFirst = await harness.BadgeService.GetStudentBadgesAsync(student.UserId);
        Assert.Contains(badgesAfterFirst, ub => ub.Badge!.Code == "FIRST_QUEST");

        // Re-evaluating badges must NOT duplicate FIRST_QUEST (HashSet deduplication).
        var secondEval = await harness.BadgeService.EvaluateAndAwardBadgesAsync(student);
        Assert.Empty(secondEval);
        var badgesAfterSecond = await harness.BadgeService.GetStudentBadgesAsync(student.UserId);
        Assert.Equal(badgesAfterFirst.Count, badgesAfterSecond.Count);
    }

    [Fact]
    public async Task T15_JoinChallenge_ExpiredChallenge_ThrowsRuleViolation()
    {
        using var harness = new TestServiceHarness();
        var student = await harness.CreateStudentAsync();
        var mentor = await harness.CreateMentorAsync();

        var expiredChallenge = new Challenge
        {
            MentorId = mentor.UserId,
            Title = "Past Midterm Sprint",
            TargetXp = 150,
            StartDateUtc = DateTime.UtcNow.AddDays(-10),
            EndDateUtc = DateTime.UtcNow.AddDays(-1)
        };
        harness.Db.Challenges.Add(expiredChallenge);
        await harness.Db.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<RuleViolationException>(() =>
            harness.ChallengeService.JoinChallengeAsync(student.UserId, expiredChallenge.ChallengeId));

        Assert.Equal("CHALLENGE_EXPIRED", ex.RuleCode);
    }
}
