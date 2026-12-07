# Focus Quest — Verified Bug Tracking & Resolution Log

This document records **5 genuine defects** discovered during live UI testing, domain-model code review, and API/security verification of **Focus Quest** (`SEL-311 Software Construction`, Bahria University H-11 Islamabad). Every bug was fixed in its own atomic commit on branch `feature/bugfixes-api-tests` (merged via **PR #10** — [`00baff6`](https://github.com/Ahmad-Minhal/FocusQuest/commit/00baff6)) and verified via either headless browser visual testing or automated xUnit regression tests.

---

## Summary Table

| Bug ID | Severity | Area | Summary | Fix Commit | Verification | Status |
|---|---|---|---|---|---|---|
| **BUG-01** | Medium | Razor UI (`Mentor/Dashboard.cshtml`) | Literal `L@s.Level` rendered instead of student level badge (`L1`, `L2`) | [`fe95b22`](https://github.com/Ahmad-Minhal/FocusQuest/commit/fe95b22) | Live Chrome visual verification (`05-mentor-command-hub.png`) | **Fixed** |
| **BUG-02** | Medium | CSS / Dark Theme (`wwwroot/css/site.css`) | Dark-mode override `.text-dark` made yellow `bg-warning` badges unreadable and dimmed table cell contrast | [`c976f15`](https://github.com/Ahmad-Minhal/FocusQuest/commit/c976f15) | Live Chrome visual verification (`05-mentor-command-hub.png`, `06-admin-forge-console.png`) | **Fixed** |
| **BUG-03** | High | Domain Model (`Models/User.cs`) | `Student.UpdateStreak` rewound `LastValidStudyDate` backwards when given an out-of-order past date | [`b6a7909`](https://github.com/Ahmad-Minhal/FocusQuest/commit/b6a7909) | xUnit regression test `Bug03_UpdateStreak_OutOfOrderPastDate_DoesNotRewindLastValidStudyDate` | **Fixed** |
| **BUG-04** | High | Mentor Risk Radar (`Services/MentorService.cs`) | Already-expired past `ExamBoss` records permanently flagged active students as `At Risk` | [`aa12960`](https://github.com/Ahmad-Minhal/FocusQuest/commit/aa12960) | xUnit regression test `Bug04_MentorRiskRadar_ExpiredPastExam_IsNotFlaggedAsUrgent` | **Fixed** |
| **BUG-05** | High | Admin & Focus Services (`AdminService.cs`, `FocusSessionService.cs`) | Missing server-side lower/upper bounds on `DailyXpCap`/lockout rules & completed quests allowed in new Pomodoro sessions | [`fe064dc`](https://github.com/Ahmad-Minhal/FocusQuest/commit/fe064dc) | xUnit regression tests `Bug05_AdminUpdateRules_InvalidDailyXpCap_ThrowsValidationException` & `Bug05_FocusSession_LinkingCompletedQuest_ThrowsRuleViolation` | **Fixed** |
| **BUG-06** | High | Pomodoro Timer UI (`Views/Focus/Index.cshtml`) | SQLite `DateTimeKind.Unspecified` omitted UTC `Z` suffix in ISO timestamp, causing JS countdown to jump to `00:00` in non-UTC timezones (`PKT UTC+5`) | PR #11 (`feature/ci-docker-docs-release`) | Live Chrome verification (`04-focus-pomodoro.png` showing accurate `24:5x` countdown) | **Fixed** |

---

## Detailed Bug Reports

### BUG-01 — Razor Email Heuristic Renders Literal `L@s.Level` on Mentor Command Hub
- **Component:** `FocusQuest/Views/Mentor/Dashboard.cshtml` (Line 128)
- **Steps to Reproduce:**
  1. Register at least one student and sign in as a Mentor.
  2. Open `/Mentor/Dashboard` and inspect the **Level & XP** column in the Student Exam Readiness table.
- **Observed Behavior:** The yellow badge rendered the literal text `L@s.Level` instead of `L1`.
- **Root Cause:** In ASP.NET Core Razor syntax, the sequence `L@s.Level` matches the compiler's email-address heuristic (`<identifier>@<domain>.<tld>`), causing Razor to emit plain text rather than evaluating `@s.Level`.
- **Resolution:** Replaced `L@s.Level` with explicit Razor expression delimiters `L@(s.Level)`.
- **Commit Reference:** [`fe95b22`](https://github.com/Ahmad-Minhal/FocusQuest/commit/fe95b22)

---

### BUG-02 — Dark-Theme Global `.text-dark` Override Breaks Warning Badge Legibility & Dims Table Contrast
- **Component:** `FocusQuest/wwwroot/css/site.css` (Lines 1401–1425)
- **Steps to Reproduce:**
  1. Open `/Mentor/Dashboard` or `/Admin/Dashboard` in the full-dark Molten Dragon theme.
  2. Inspect `.badge.bg-warning.text-dark` badges (e.g., Mentor Role / Student Level pills) and `.table` headers/rows.
- **Observed Behavior:** White text (`#f8fafc`) appeared on bright yellow `#ffc107` badges (very low contrast), and Bootstrap table cells inherited dull text contrast on obsidian backgrounds.
- **Root Cause:** The global dark-mode safety override `.text-dark { color: #f8fafc !important; }` inadvertently overrode Bootstrap dark text inside bright yellow warning badges, and `.table > :not(caption) > * > *` lacked explicit dark-surface foreground/border styling.
- **Resolution:** Scoped `.badge.bg-warning.text-dark` and `.badge.text-bg-warning` to dark obsidian ink (`#0b0d14`) with bold weight, and explicitly styled `.table > :not(caption) > * > *` and `.table thead th` for crisp dark-mode contrast.
- **Commit Reference:** [`c976f15`](https://github.com/Ahmad-Minhal/FocusQuest/commit/c976f15)

---

### BUG-03 — `Student.UpdateStreak` Corrupts `LastValidStudyDate` on Out-of-Order Historical Dates
- **Component:** `FocusQuest/Models/User.cs` (Lines 134–156)
- **Steps to Reproduce:**
  1. Record valid focus sessions on `2026-12-05` and `2026-12-06` (`CurrentStreak == 2`, `LastValidStudyDate == 2026-12-06`).
  2. Invoke `student.UpdateStreak(new DateOnly(2026, 12, 1))` (an earlier date).
- **Observed Behavior:** `LastValidStudyDate` was unconditionally overwritten backwards to `2026-12-01` even though `studyDate < LastValidStudyDate`.
- **Root Cause:** The guard only checked `if (LastValidStudyDate.Value == studyDate) return;` and fell through to `LastValidStudyDate = studyDate;` for earlier dates.
- **Resolution:** Updated the early-return guard to `if (studyDate <= LastValidStudyDate.Value) return;`, ensuring streaks progress strictly monotonically forward in time.
- **Commit Reference:** [`b6a7909`](https://github.com/Ahmad-Minhal/FocusQuest/commit/b6a7909)

---

### BUG-04 — Mentor Risk Radar Flags Already-Expired Past Exams as Urgent
- **Component:** `FocusQuest/Services/MentorService.cs` (Lines 66–69)
- **Steps to Reproduce:**
  1. Create a student who has active study progress and an undefeated `ExamBoss` whose `ExamDateUtc` was 10 days ago.
  2. Load `/Mentor/Dashboard` (`MentorService.GetDashboardDataAsync()`).
- **Observed Behavior:** The student remained permanently flagged as **At Risk** because `(b.ExamDateUtc - utcNow).TotalDays` was negative (`-10 <= 7`).
- **Root Cause:** The LINQ predicate checked `(b.ExamDateUtc - utcNow).TotalDays <= 7` without enforcing a lower bound `b.ExamDateUtc >= utcNow`.
- **Resolution:** Added `b.ExamDateUtc >= utcNow &&` to the urgent-exam predicate so only upcoming exams within the next 7 days trigger an urgent readiness warning.
- **Commit Reference:** [`aa12960`](https://github.com/Ahmad-Minhal/FocusQuest/commit/aa12960)

---

### BUG-05 — Missing Server-Side Rule Bounds in `AdminService` & Completed Quests Allowed in New Pomodoro Sessions
- **Components:** `FocusQuest/Services/AdminService.cs` (Lines 52–85) & `FocusQuest/Services/FocusSessionService.cs` (Lines 64–75)
- **Steps to Reproduce:**
  1. Submit `UpdateRulesAsync` with `DailyXpCap = 0` or `LockoutMinutes = 0` bypassing HTML form constraints.
  2. Call `FocusSessionService.StartSessionAsync(studentId, 25, completedQuestId)` referencing an already-completed quest.
- **Observed Behavior:** `AdminService` persisted `DailyXpCap = 0`, which caused subsequent `Student.AddXp(...)` calls to throw `ValidationException` for every student. Meanwhile, `FocusSessionService` accepted an already-completed quest as the target of a new study session.
- **Root Cause:** Server-side validation only verified `MinSessionMinutes < MaxSessionMinutes` and completion percentage, relying on HTML `min`/`max` attributes for the other rule fields. `FocusSessionService` validated quest ownership but did not check `quest.Status == QuestStatus.Completed`.
- **Resolution:** Added complete server-side range checks for `DailyXpCap` (`50–5000`), `Min/MaxSessionMinutes` (`5–180`), `MaxFailedLoginAttempts` (`3–15`), `LockoutMinutes` (`1–120`), and non-negative boss defeat bonuses in `AdminService`; blocked starting focus sessions linked to already-completed quests with `RuleViolationException("QUEST_ALREADY_COMPLETED")` in `FocusSessionService`.
- **Commit Reference:** [`fe064dc`](https://github.com/Ahmad-Minhal/FocusQuest/commit/fe064dc)

---

### BUG-06 — Pomodoro Countdown Immediately Jumped to `00:00` in Non-UTC Timezones (`UTC+5`)
- **Component:** `FocusQuest/Views/Focus/Index.cshtml` (Lines 5 & 175)
- **Steps to Reproduce:**
  1. Sign in as a Student on a machine in Pakistan Standard Time (`UTC+5`) and open `/Focus`.
  2. Click **Ignite Focus Session** (`25m Classic`).
- **Observed Behavior:** Even though the session had just started (`0 / 25 min` on the server), the circular SVG countdown timer immediately displayed `00:00 — 100% completed`.
- **Root Cause:** SQLite materializes `DateTime` columns with `DateTimeKind.Unspecified`. Calling `StartTimeUtc.ToString("O")` therefore omitted the trailing UTC `Z` designator, causing `Date.parse(...)` in JavaScript to interpret the UTC timestamp as local time (5 hours in the past in `UTC+5`).
- **Resolution:** Explicitly normalized timestamps via `DateTime.SpecifyKind(active.StartTimeUtc, DateTimeKind.Utc).ToString("O")` (emitting ISO-8601 with trailing `Z`) and `DateTime.SpecifyKind(s.StartTimeUtc, DateTimeKind.Utc).ToLocalTime()` for history rows.
- **Commit Reference:** PR #11 (`feature/ci-docker-docs-release`)
