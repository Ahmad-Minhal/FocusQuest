CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Badges" (
    "BadgeId" INTEGER NOT NULL CONSTRAINT "PK_Badges" PRIMARY KEY AUTOINCREMENT,
    "Code" TEXT NOT NULL,
    "Name" TEXT NOT NULL,
    "Description" TEXT NOT NULL,
    "Icon" TEXT NOT NULL
);

CREATE TABLE "Rewards" (
    "RewardId" INTEGER NOT NULL CONSTRAINT "PK_Rewards" PRIMARY KEY AUTOINCREMENT,
    "RewardName" TEXT NOT NULL,
    "CoinCost" INTEGER NOT NULL,
    "Description" TEXT NULL,
    "IsActive" INTEGER NOT NULL
);

CREATE TABLE "SystemRuleConfigs" (
    "RuleConfigId" INTEGER NOT NULL CONSTRAINT "PK_SystemRuleConfigs" PRIMARY KEY AUTOINCREMENT,
    "DailyXpCap" INTEGER NOT NULL,
    "MinSessionMinutes" INTEGER NOT NULL,
    "MaxSessionMinutes" INTEGER NOT NULL,
    "MinSessionCompletionPercent" INTEGER NOT NULL,
    "MaxFailedLoginAttempts" INTEGER NOT NULL,
    "LockoutMinutes" INTEGER NOT NULL,
    "BossDefeatBonusXp" INTEGER NOT NULL,
    "BossDefeatBonusCoins" INTEGER NOT NULL,
    "UpdatedAtUtc" TEXT NOT NULL
);

CREATE TABLE "Users" (
    "UserId" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    "FailedLoginAttempts" INTEGER NOT NULL,
    "LockoutEndUtc" TEXT NULL,
    "IsActive" INTEGER NOT NULL,
    "Role" TEXT NOT NULL,
    "Department" TEXT NULL,
    "Xp" INTEGER NULL,
    "Coins" INTEGER NULL,
    "CurrentStreak" INTEGER NULL,
    "LastValidStudyDate" TEXT NULL
);

CREATE TABLE "Announcements" (
    "AnnouncementId" INTEGER NOT NULL CONSTRAINT "PK_Announcements" PRIMARY KEY AUTOINCREMENT,
    "MentorId" INTEGER NOT NULL,
    "Title" TEXT NOT NULL,
    "Message" TEXT NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_Announcements_Users_MentorId" FOREIGN KEY ("MentorId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "AuditLogs" (
    "AuditLogId" INTEGER NOT NULL CONSTRAINT "PK_AuditLogs" PRIMARY KEY AUTOINCREMENT,
    "AdminId" INTEGER NULL,
    "Action" TEXT NOT NULL,
    "Details" TEXT NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_AuditLogs_Users_AdminId" FOREIGN KEY ("AdminId") REFERENCES "Users" ("UserId") ON DELETE SET NULL
);

CREATE TABLE "Challenges" (
    "ChallengeId" INTEGER NOT NULL CONSTRAINT "PK_Challenges" PRIMARY KEY AUTOINCREMENT,
    "MentorId" INTEGER NOT NULL,
    "Title" TEXT NOT NULL,
    "Description" TEXT NULL,
    "TargetXp" INTEGER NOT NULL,
    "StartDateUtc" TEXT NOT NULL,
    "EndDateUtc" TEXT NOT NULL,
    CONSTRAINT "FK_Challenges_Users_MentorId" FOREIGN KEY ("MentorId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "Courses" (
    "CourseId" INTEGER NOT NULL CONSTRAINT "PK_Courses" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "CourseName" TEXT NOT NULL,
    "Description" TEXT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_Courses_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "Notifications" (
    "NotificationId" INTEGER NOT NULL CONSTRAINT "PK_Notifications" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "Title" TEXT NOT NULL,
    "Message" TEXT NOT NULL,
    "Category" TEXT NOT NULL,
    "IsRead" INTEGER NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_Notifications_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "RewardRedemptions" (
    "RedemptionId" INTEGER NOT NULL CONSTRAINT "PK_RewardRedemptions" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "RewardId" INTEGER NOT NULL,
    "CoinsSpent" INTEGER NOT NULL,
    "RedeemedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_RewardRedemptions_Rewards_RewardId" FOREIGN KEY ("RewardId") REFERENCES "Rewards" ("RewardId") ON DELETE CASCADE,
    CONSTRAINT "FK_RewardRedemptions_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "UserBadges" (
    "UserBadgeId" INTEGER NOT NULL CONSTRAINT "PK_UserBadges" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "BadgeId" INTEGER NOT NULL,
    "EarnedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_UserBadges_Badges_BadgeId" FOREIGN KEY ("BadgeId") REFERENCES "Badges" ("BadgeId") ON DELETE CASCADE,
    CONSTRAINT "FK_UserBadges_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "ChallengeMembers" (
    "ChallengeMemberId" INTEGER NOT NULL CONSTRAINT "PK_ChallengeMembers" PRIMARY KEY AUTOINCREMENT,
    "ChallengeId" INTEGER NOT NULL,
    "UserId" INTEGER NOT NULL,
    "ProgressXp" INTEGER NOT NULL,
    "JoinedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_ChallengeMembers_Challenges_ChallengeId" FOREIGN KEY ("ChallengeId") REFERENCES "Challenges" ("ChallengeId") ON DELETE CASCADE,
    CONSTRAINT "FK_ChallengeMembers_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "Exams" (
    "ExamId" INTEGER NOT NULL CONSTRAINT "PK_Exams" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "CourseId" INTEGER NOT NULL,
    "ExamTitle" TEXT NOT NULL,
    "ExamDateUtc" TEXT NOT NULL,
    "BossHealth" INTEGER NOT NULL,
    "DefeatBonusAwarded" INTEGER NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    CONSTRAINT "FK_Exams_Courses_CourseId" FOREIGN KEY ("CourseId") REFERENCES "Courses" ("CourseId") ON DELETE CASCADE,
    CONSTRAINT "FK_Exams_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

CREATE TABLE "Topics" (
    "TopicId" INTEGER NOT NULL CONSTRAINT "PK_Topics" PRIMARY KEY AUTOINCREMENT,
    "CourseId" INTEGER NOT NULL,
    "TopicName" TEXT NOT NULL,
    "Description" TEXT NULL,
    CONSTRAINT "FK_Topics_Courses_CourseId" FOREIGN KEY ("CourseId") REFERENCES "Courses" ("CourseId") ON DELETE CASCADE
);

CREATE TABLE "Quests" (
    "QuestId" INTEGER NOT NULL CONSTRAINT "PK_Quests" PRIMARY KEY AUTOINCREMENT,
    "TopicId" INTEGER NOT NULL,
    "Title" TEXT NOT NULL,
    "Description" TEXT NULL,
    "DeadlineUtc" TEXT NOT NULL,
    "Status" INTEGER NOT NULL,
    "CompletedAtUtc" TEXT NULL,
    "XpReward" INTEGER NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    "QuestType" TEXT NOT NULL,
    CONSTRAINT "FK_Quests_Topics_TopicId" FOREIGN KEY ("TopicId") REFERENCES "Topics" ("TopicId") ON DELETE CASCADE
);

CREATE TABLE "FocusSessions" (
    "SessionId" INTEGER NOT NULL CONSTRAINT "PK_FocusSessions" PRIMARY KEY AUTOINCREMENT,
    "UserId" INTEGER NOT NULL,
    "QuestId" INTEGER NULL,
    "StartTimeUtc" TEXT NOT NULL,
    "EndTimeUtc" TEXT NULL,
    "PlannedDurationMinutes" INTEGER NOT NULL,
    "ActualDurationMinutes" INTEGER NOT NULL,
    "Status" INTEGER NOT NULL,
    "IsValid" INTEGER NOT NULL,
    "XpAwarded" INTEGER NOT NULL,
    CONSTRAINT "FK_FocusSessions_Quests_QuestId" FOREIGN KEY ("QuestId") REFERENCES "Quests" ("QuestId") ON DELETE SET NULL,
    CONSTRAINT "FK_FocusSessions_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE
);

INSERT INTO "Badges" ("BadgeId", "Code", "Description", "Icon", "Name")
VALUES (1, 'FIRST_QUEST', 'Completed your very first study quest.', 'flag', 'Quest Starter');
SELECT changes();

INSERT INTO "Badges" ("BadgeId", "Code", "Description", "Icon", "Name")
VALUES (2, 'FIRST_SESSION', 'Completed your first validated Pomodoro session.', 'clock', 'Deep Focus');
SELECT changes();

INSERT INTO "Badges" ("BadgeId", "Code", "Description", "Icon", "Name")
VALUES (3, 'STREAK_3', 'Maintained a valid focus session streak for 3 consecutive days.', 'flame', '3-Day Streak');
SELECT changes();

INSERT INTO "Badges" ("BadgeId", "Code", "Description", "Icon", "Name")
VALUES (4, 'BOSS_SLAYER', 'Reduced an Exam Boss to 0 HP through consistent study.', 'trophy', 'Boss Slayer');
SELECT changes();

INSERT INTO "Badges" ("BadgeId", "Code", "Description", "Icon", "Name")
VALUES (5, 'XP_500', 'Earned 500 or more total XP.', 'star', 'Scholar Rising');
SELECT changes();


INSERT INTO "Rewards" ("RewardId", "CoinCost", "Description", "IsActive", "RewardName")
VALUES (1, 25, 'Treat yourself to a guilt-free 15-minute coffee break.', 1, 'Coffee Break Pass');
SELECT changes();

INSERT INTO "Rewards" ("RewardId", "CoinCost", "Description", "IsActive", "RewardName")
VALUES (2, 60, 'Unlock one full hour of relaxing gameplay after studying.', 1, 'Gaming Hour Token');
SELECT changes();

INSERT INTO "Rewards" ("RewardId", "CoinCost", "Description", "IsActive", "RewardName")
VALUES (3, 100, 'Celebrate exam readiness with a movie night.', 1, 'Movie Night Pass');
SELECT changes();

INSERT INTO "Rewards" ("RewardId", "CoinCost", "Description", "IsActive", "RewardName")
VALUES (4, 40, 'Reward yourself with your favorite snack on campus.', 1, 'Campus Snack Voucher');
SELECT changes();


INSERT INTO "SystemRuleConfigs" ("RuleConfigId", "BossDefeatBonusCoins", "BossDefeatBonusXp", "DailyXpCap", "LockoutMinutes", "MaxFailedLoginAttempts", "MaxSessionMinutes", "MinSessionCompletionPercent", "MinSessionMinutes", "UpdatedAtUtc")
VALUES (1, 50, 100, 300, 15, 5, 60, 80, 15, '2026-12-01 00:00:00');
SELECT changes();


CREATE INDEX "IX_Announcements_MentorId" ON "Announcements" ("MentorId");

CREATE INDEX "IX_AuditLogs_AdminId" ON "AuditLogs" ("AdminId");

CREATE UNIQUE INDEX "IX_Badges_Code" ON "Badges" ("Code");

CREATE UNIQUE INDEX "IX_ChallengeMembers_ChallengeId_UserId" ON "ChallengeMembers" ("ChallengeId", "UserId");

CREATE INDEX "IX_ChallengeMembers_UserId" ON "ChallengeMembers" ("UserId");

CREATE INDEX "IX_Challenges_MentorId" ON "Challenges" ("MentorId");

CREATE UNIQUE INDEX "IX_Courses_UserId_CourseName" ON "Courses" ("UserId", "CourseName");

CREATE INDEX "IX_Exams_CourseId" ON "Exams" ("CourseId");

CREATE INDEX "IX_Exams_UserId" ON "Exams" ("UserId");

CREATE INDEX "IX_FocusSessions_QuestId" ON "FocusSessions" ("QuestId");

CREATE INDEX "IX_FocusSessions_UserId" ON "FocusSessions" ("UserId");

CREATE INDEX "IX_Notifications_UserId" ON "Notifications" ("UserId");

CREATE INDEX "IX_Quests_TopicId" ON "Quests" ("TopicId");

CREATE INDEX "IX_RewardRedemptions_RewardId" ON "RewardRedemptions" ("RewardId");

CREATE INDEX "IX_RewardRedemptions_UserId" ON "RewardRedemptions" ("UserId");

CREATE INDEX "IX_Topics_CourseId" ON "Topics" ("CourseId");

CREATE INDEX "IX_UserBadges_BadgeId" ON "UserBadges" ("BadgeId");

CREATE UNIQUE INDEX "IX_UserBadges_UserId_BadgeId" ON "UserBadges" ("UserId", "BadgeId");

CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261205121629_InitialCreate', '9.0.0');

COMMIT;

