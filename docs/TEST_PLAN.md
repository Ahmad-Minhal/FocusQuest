# Focus Quest — Automated Test Plan & Verification Matrix (`T01–T15`)

All 15 core business accountability rules (`BR-01` through `BR-15`), 4 bug-fix regression checks, and end-to-end HTTP REST API + Swagger OpenAPI tests are automated in **[FocusQuest.Tests](../FocusQuest.Tests/)** using **xUnit**, **Entity Framework Core SQLite (in-memory)**, and **ASP.NET Core `WebApplicationFactory<Program>`**.

- **Command:** `dotnet test FocusQuest.sln --configuration Release --verbosity normal`
- **Latest Result:** **21 / 21 Passed (0 Failed, 0 Skipped)**
- **CI Enforcement:** Automatically executed on every push and pull request via [`.github/workflows/ci.yml`](../.github/workflows/ci.yml).

---

## 1. Core Accountability Rule Test Cases (`T01–T15`)

| Test ID | Rule | Test Case Description | Automated xUnit Method | Input / Precondition | Expected Result | Status |
|---|---|---|---|---|---|---|
| **T01** | BR-01 | Reject duplicate email registration (case-insensitive) | `T01_Register_DuplicateEmail_ThrowsRuleViolation` | Existing `duplicate@bahria.edu.pk`, register `DUPLICATE@bahria.edu.pk` | Throws `RuleViolationException` (`EMAIL_ALREADY_EXISTS`) | **PASS** |
| **T02** | BR-02 | Lock account for 15 minutes after 5 consecutive failed logins | `T02_Login_FiveFailedAttempts_LocksAccountFor15Minutes` | 5 consecutive wrong passwords, then 1 correct password | 5th attempt throws `ACCOUNT_LOCKED`; valid password remains blocked during lockout | **PASS** |
| **T03** | BR-03 | Enforce unique course names per student (case-insensitive) | `T03_CreateCourse_DuplicateCourseNameForSameStudent_ThrowsRuleViolation` | Create `"Software Construction"`, then `"software construction"` | Throws `RuleViolationException` (`DUPLICATE_COURSE_NAME`) | **PASS** |
| **T04** | BR-04 | Reject study quests with deadlines in the past | `T04_CreateQuest_PastDeadline_ThrowsRuleViolation` | Quest deadline set to `UtcNow.AddHours(-2)` | Throws `RuleViolationException` (`PAST_QUEST_DEADLINE`) | **PASS** |
| **T05** | BR-05 | Prevent re-completing an already completed quest for infinite XP | `T05_CompleteQuest_AlreadyCompleted_BlocksDuplicateXp` | Complete Practice quest once (`+30 XP`), attempt second completion | Throws `RuleViolationException` (`QUEST_ALREADY_COMPLETED`); XP stays `30` | **PASS** |
| **T06** | BR-06 | Enforce Pomodoro duration strictly within `15–60` minutes | `T06_StartFocusSession_OutsideAllowedRange_ThrowsValidationException` | `plannedMinutes = 10` and `plannedMinutes = 75` (`[Theory]`) | Throws `ValidationException` for both out-of-range inputs | **PASS** |
| **T07** | BR-07 | Invalidate focus sessions below 80% elapsed server duration | `T07_CompleteFocusSession_Below80Percent_InvalidAndZeroXp` | 25-min planned session completed after 10 min (`40%`) | `IsValid == false`, `CreditedXp == 0`, `CurrentStreak == 0` | **PASS** |
| **T08** | BR-08 | Block overlapping concurrent Pomodoro focus sessions | `T08_StartFocusSession_WhileActiveSessionExists_BlocksOverlap` | Start 25-min session, then start 30-min session before ending first | Throws `RuleViolationException` (`OVERLAPPING_FOCUS_SESSION`) | **PASS** |
| **T09** | BR-09 | Award zero XP and zero streak when a focus session is abandoned | `T09_AbandonFocusSession_AwardsZeroXpAndNoStreak` | Start 30-min session, immediately abandon | `Status == Abandoned`, `IsValid == false`, `XpAwarded == 0`, `Streak == 0` | **PASS** |
| **T10** | BR-10 | Verify polymorphic quest XP/Boss damage & clamp Boss HP to `0..100` | `T10_PolymorphicQuests_DealDistinctBossDamageAndClampsHpAtZero` | Complete Reading (`15 XP / 8 dmg`), Revision (`20 / 12`), Practice (`30 / 18`), then apply `500` damage | Boss HP reduces `100 -> 62`, then clamps cleanly at `0` (`IsDefeated == true`) | **PASS** |
| **T11** | BR-11 | Award Exam Boss defeat bonus strictly once per exam | `T11_DefeatExamBoss_GrantsOneTimeDefeatBonusOnlyOnce` | Deal `100` damage to defeat boss, then call `TryClaimDefeatBonus()` again | First defeat grants `+100 XP / +50 Coins`; second attempt returns `false` | **PASS** |
| **T12** | BR-12 | Enforce configurable Daily XP Cap across completed study activities | `T12_DailyXpCap_LimitsCreditedXpAcrossQuests` | Set `DailyXpCap = 50`, complete two 30-XP Practice quests | First awards `30 XP`, second capped at `20 XP`; student total = `50 XP` | **PASS** |
| **T13** | BR-13 | Reject reward redemption when student coin balance is insufficient | `T13_RedeemReward_InsufficientCoins_ThrowsRuleViolation` | Student with `0` coins attempts to redeem seeded store reward | Throws `RuleViolationException` (`INSUFFICIENT_COINS`) | **PASS** |
| **T14** | BR-14 | Guarantee each achievement badge is awarded at most once (`HashSet`) | `T14_BadgeEvaluation_HashSetPreventsDuplicateBadgeAwards` | Complete 1 quest (`FIRST_QUEST` unlocked), re-run `EvaluateAndAwardBadgesAsync` | Second evaluation returns empty list; total user badges unchanged | **PASS** |
| **T15** | BR-15 | Block students from joining expired Mentor challenges | `T15_JoinChallenge_ExpiredChallenge_ThrowsRuleViolation` | Mentor challenge with `EndDateUtc = UtcNow.AddDays(-1)` | Throws `RuleViolationException` (`CHALLENGE_EXPIRED`) | **PASS** |

---

## 2. Bug Regression & End-to-End REST API / Swagger Tests

| Test Method | Category | What It Verifies | Status |
|---|---|---|---|
| `Bug03_UpdateStreak_OutOfOrderPastDate_DoesNotRewindLastValidStudyDate` | Regression (BUG-03) | Out-of-order historical date does not overwrite `Student.LastValidStudyDate` or corrupt streak | **PASS** |
| `Bug04_MentorRiskRadar_ExpiredPastExam_IsNotFlaggedAsUrgent` | Regression (BUG-04) | Past exams (`ExamDateUtc < UtcNow`) do not permanently flag active students as `At Risk` | **PASS** |
| `Bug05_AdminUpdateRules_InvalidDailyXpCap_ThrowsValidationException` | Regression (BUG-05) | Server rejects invalid `DailyXpCap = 0` inside `AdminService.UpdateRulesAsync` | **PASS** |
| `Bug05_FocusSession_LinkingCompletedQuest_ThrowsRuleViolation` | Regression (BUG-05) | Starting a Pomodoro session linked to a completed quest throws `QUEST_ALREADY_COMPLETED` | **PASS** |
| `Api_HealthRulesSwaggerAndAuthGuard_WorkEndToEnd` | Live HTTP Integration | Full ASP.NET Core pipeline check: `GET /api/health` (`200`), `GET /api/rules` (`200`), `GET /swagger/v1/swagger.json` (`200`), unauthenticated `GET /api/courses` (`401` JSON), `POST /api/auth/login` (`200`), `POST /api/courses` (`201`), `GET /api/courses` (`200`) | **PASS** |
