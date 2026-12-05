using FocusQuest.Models;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Data;

/// <summary>
/// Entity Framework Core database context for Focus Quest (SQLite).
/// Configures TPH inheritance for User and StudyQuest hierarchies, relationships,
/// unique constraints, and default seed records.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Mentor> Mentors => Set<Mentor>();
    public DbSet<Admin> Admins => Set<Admin>();

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<StudyQuest> Quests => Set<StudyQuest>();
    public DbSet<ExamBoss> Exams => Set<ExamBoss>();
    public DbSet<FocusSession> FocusSessions => Set<FocusSession>();

    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<UserBadge> UserBadges => Set<UserBadge>();
    public DbSet<Reward> Rewards => Set<Reward>();
    public DbSet<RewardRedemption> RewardRedemptions => Set<RewardRedemption>();

    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<ChallengeMember> ChallengeMembers => Set<ChallengeMember>();

    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<SystemRuleConfig> SystemRuleConfigs => Set<SystemRuleConfig>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User TPH inheritance: Student, Mentor, Admin stored in Users table with Role discriminator.
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasDiscriminator<string>("Role")
                .HasValue<Student>("Student")
                .HasValue<Mentor>("Mentor")
                .HasValue<Admin>("Admin");

            entity.HasIndex(u => u.Email).IsUnique();
        });

        // StudyQuest TPH inheritance: ReadingQuest, PracticeQuest, RevisionQuest.
        modelBuilder.Entity<StudyQuest>(entity =>
        {
            entity.ToTable("Quests");
            entity.HasDiscriminator<string>("QuestType")
                .HasValue<ReadingQuest>("Reading")
                .HasValue<PracticeQuest>("Practice")
                .HasValue<RevisionQuest>("Revision");

            entity.HasOne(q => q.Topic)
                .WithMany(t => t.Quests)
                .HasForeignKey(q => q.TopicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Course: unique course name per student (BR-03).
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasIndex(c => new { c.UserId, c.CourseName }).IsUnique();
            entity.HasOne(c => c.Student)
                .WithMany(s => s.Courses)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Topic -> Course (1:N).
        modelBuilder.Entity<Topic>(entity =>
        {
            entity.ToTable("Topics");
            entity.HasOne(t => t.Course)
                .WithMany(c => c.Topics)
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ExamBoss -> Student & Course.
        modelBuilder.Entity<ExamBoss>(entity =>
        {
            entity.ToTable("Exams");
            entity.HasOne(e => e.Student)
                .WithMany(s => s.ExamBosses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                .WithMany(c => c.ExamBosses)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // FocusSession -> Student & optional StudyQuest.
        modelBuilder.Entity<FocusSession>(entity =>
        {
            entity.ToTable("FocusSessions");
            entity.HasOne(f => f.Student)
                .WithMany(s => s.FocusSessions)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(f => f.Quest)
                .WithMany(q => q.FocusSessions)
                .HasForeignKey(f => f.QuestId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Badges & UserBadges: each badge awarded at most once per student (BR-14).
        modelBuilder.Entity<Badge>(entity =>
        {
            entity.ToTable("Badges");
            entity.HasIndex(b => b.Code).IsUnique();
        });

        modelBuilder.Entity<UserBadge>(entity =>
        {
            entity.ToTable("UserBadges");
            entity.HasIndex(ub => new { ub.UserId, ub.BadgeId }).IsUnique();

            entity.HasOne(ub => ub.Student)
                .WithMany(s => s.UserBadges)
                .HasForeignKey(ub => ub.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ub => ub.Badge)
                .WithMany(b => b.UserBadges)
                .HasForeignKey(ub => ub.BadgeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Rewards & RewardRedemptions.
        modelBuilder.Entity<Reward>(entity => entity.ToTable("Rewards"));

        modelBuilder.Entity<RewardRedemption>(entity =>
        {
            entity.ToTable("RewardRedemptions");
            entity.HasOne(r => r.Student)
                .WithMany(s => s.Redemptions)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Reward)
                .WithMany(rw => rw.Redemptions)
                .HasForeignKey(r => r.RewardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Challenges & ChallengeMembers.
        modelBuilder.Entity<Challenge>(entity =>
        {
            entity.ToTable("Challenges");
            entity.HasOne(c => c.Mentor)
                .WithMany(m => m.CreatedChallenges)
                .HasForeignKey(c => c.MentorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChallengeMember>(entity =>
        {
            entity.ToTable("ChallengeMembers");
            entity.HasIndex(cm => new { cm.ChallengeId, cm.UserId }).IsUnique();

            entity.HasOne(cm => cm.Challenge)
                .WithMany(c => c.Members)
                .HasForeignKey(cm => cm.ChallengeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cm => cm.Student)
                .WithMany(s => s.ChallengeMemberships)
                .HasForeignKey(cm => cm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Notifications, Announcements, AuditLogs.
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.ToTable("Announcements");
            entity.HasOne(a => a.Mentor)
                .WithMany(m => m.Announcements)
                .HasForeignKey(a => a.MentorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasOne(al => al.Admin)
                .WithMany(a => a.AuditLogs)
                .HasForeignKey(al => al.AdminId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Seed default system rules.
        modelBuilder.Entity<SystemRuleConfig>().HasData(new SystemRuleConfig
        {
            RuleConfigId = 1,
            DailyXpCap = 300,
            MinSessionMinutes = 15,
            MaxSessionMinutes = 60,
            MinSessionCompletionPercent = 80,
            MaxFailedLoginAttempts = 5,
            LockoutMinutes = 15,
            BossDefeatBonusXp = 100,
            BossDefeatBonusCoins = 50,
            UpdatedAtUtc = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // Seed default achievement badges.
        modelBuilder.Entity<Badge>().HasData(
            new Badge { BadgeId = 1, Code = "FIRST_QUEST", Name = "Quest Starter", Description = "Completed your very first study quest.", Icon = "flag" },
            new Badge { BadgeId = 2, Code = "FIRST_SESSION", Name = "Deep Focus", Description = "Completed your first validated Pomodoro session.", Icon = "clock" },
            new Badge { BadgeId = 3, Code = "STREAK_3", Name = "3-Day Streak", Description = "Maintained a valid focus session streak for 3 consecutive days.", Icon = "flame" },
            new Badge { BadgeId = 4, Code = "BOSS_SLAYER", Name = "Boss Slayer", Description = "Reduced an Exam Boss to 0 HP through consistent study.", Icon = "trophy" },
            new Badge { BadgeId = 5, Code = "XP_500", Name = "Scholar Rising", Description = "Earned 500 or more total XP.", Icon = "star" }
        );

        // Seed default redeemable rewards.
        modelBuilder.Entity<Reward>().HasData(
            new Reward { RewardId = 1, RewardName = "Coffee Break Pass", CoinCost = 25, Description = "Treat yourself to a guilt-free 15-minute coffee break.", IsActive = true },
            new Reward { RewardId = 2, RewardName = "Gaming Hour Token", CoinCost = 60, Description = "Unlock one full hour of relaxing gameplay after studying.", IsActive = true },
            new Reward { RewardId = 3, RewardName = "Movie Night Pass", CoinCost = 100, Description = "Celebrate exam readiness with a movie night.", IsActive = true },
            new Reward { RewardId = 4, RewardName = "Campus Snack Voucher", CoinCost = 40, Description = "Reward yourself with your favorite snack on campus.", IsActive = true }
        );
    }
}
