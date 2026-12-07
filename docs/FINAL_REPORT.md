# Focus Quest — Final Project Report

**Course:** SEL-311 Software Construction (BSE-5B)  
**Department:** Software Engineering, Bahria University H-11 Campus, Islamabad  
**Instructor:** Engr. Saad Mazhar Khan  
**Group Members:** Ahmad Minhal (`09-131242-010`) & Ameer Hamza (`09-131242-018`)  
**Repository:** https://github.com/Ahmad-Minhal/FocusQuest  
**Release Version:** `v1.0`  

---

## 1. Executive Summary

**Focus Quest** is a full-stack, rule-driven academic accountability and exam-preparation platform built with **ASP.NET Core 9.0 MVC**, **Entity Framework Core + SQLite**, **SignalR**, **Chart.js**, **REST API + Swagger UI**, and **xUnit automated testing**.

Unlike passive to-do apps or easily manipulated study timers, Focus Quest enforces **15 server-side academic accountability rules (`BR-01` to `BR-15`)** inside its domain models and business-logic layer. Every student's Exam Boss readiness score (`0%–100%`), study streak, daily XP/coin balance, badge cabinet, and 7-day leaderboard rank is backed by tamper-proof server validation.

---

## 2. System Architecture & Layered Design

Focus Quest implements a strict **5-layer architecture** connected through ASP.NET Core Dependency Injection (`Program.cs`):

1. **Presentation Layer (`Views/`, `wwwroot/`):** Full-dark *Molten Dragon* Razor UI with custom dark-fantasy banners, 3 morphing landing realms, circular SVG Pomodoro ring, Chart.js study analytics, and SignalR live toast/Boss-HP bindings (`wwwroot/js/realtime.js`).
2. **Controller & API Layer (`Controllers/`, `Controllers/Api/`, `Hubs/FocusHub.cs`):** Role-protected MVC controllers (`Student`, `Course`, `Quest`, `Focus`, `Rewards`, `Challenges`, `Analytics`, `Mentor`, `Admin`), interactive REST API endpoints (`/api/*`) documented via **Swagger UI (`/swagger`)**, and a real-time SignalR hub (`/hubs/focus`).
3. **Business Logic / Service Layer (`Services/`):** 13 focused services (`AuthService`, `CourseService`, `QuestService`, `FocusSessionService`, `BossBattleService`, `BadgeService`, `RewardService`, `AnalyticsService`, `ChallengeService`, `NotificationService`, `MentorService`, `AdminService`, `RealtimeNotifier`) coordinating rules and transactions.
4. **Data Access Layer (`Repositories/`):** 6 repository abstractions (`IUserRepository`, `ICourseRepository`, `IQuestRepository`, `IFocusSessionRepository`, `IGamificationRepository`, `IAdminRepository`) isolating parameterized EF Core queries.
5. **Database Layer (`Data/AppDbContext.cs`, `Migrations/`, `docs/database.sql`):** Normalized SQLite schema using Table-Per-Hierarchy (TPH) inheritance, unique constraints, and automatic migrations on startup.

---

## 3. Object-Oriented Programming & Refactoring Evidence

### 3.1 Inheritance & Polymorphism
- **`User` Hierarchy (`Models/User.cs`):** Abstract `User` base class extended by `Student`, `Mentor`, and `Admin`, each overriding `RoleName` and `GetDashboardRoute()`.
- **`StudyQuest` Hierarchy (`Models/StudyQuest.cs`):** Abstract `StudyQuest` base class extended by:
  - `ReadingQuest` (`15 XP`, `8 Boss Damage`)
  - `RevisionQuest` (`20 XP`, `12 Boss Damage`)
  - `PracticeQuest` (`30 XP`, `18 Boss Damage`)

### 3.2 Documented Refactoring (Before → After in Git History)
- **Before (`a6c211b`):** Initial `QuestController` calculated XP and Boss damage using conditional `if/else` branching on quest type strings.
- **After (`91909f6`):** Refactored into polymorphic virtual dispatch (`quest.CalculateXp()` and `quest.CalculateBossDamage()`) inside `QuestService`, eliminating type conditionals and adhering to the **Open/Closed Principle**.

### 3.3 Encapsulation & Collections
- **Encapsulation:** Sensitive domain properties (`Student.Xp`, `Student.Coins`, `Student.CurrentStreak`, `ExamBoss.BossHealth`, `StudyQuest.Status`, `FocusSession.IsValid`, `User.LockoutEndUtc`) use `private set` and can only be mutated via validated domain methods (`AddXp`, `SpendCoins`, `ApplyDamage`, `MarkCompleted`, `Complete`, `RecordFailedLogin`).
- **Collections & Algorithms:** `HashSet<int>` in `BadgeService` enforces O(1) duplicate badge prevention (`BR-14`); `Dictionary<DateOnly, int>` and LINQ aggregations in `AnalyticsService` compute 7-day study trends and verified weekly leaderboards.

---

## 4. Security & Server-Enforced Accountability (`BR-01` – `BR-15`)

- **Authentication & Password Protection:** Salted PBKDF2 hashing via `IPasswordHasher<User>`, unique email enforcement (`BR-01`), strong password policy, and 5-attempt 15-minute brute-force lockout (`BR-02`).
- **Role-Based Access Control (RBAC):** Dedicated `[Authorize(Roles = "...")]` workspaces for `Student`, `Mentor`, and `Admin`, returning `403 Forbidden` views for MVC and JSON `401/403` for `/api/*` routes.
- **CSRF & SQL Injection Protection:** `[ValidateAntiForgeryToken]` on all state-changing MVC forms; 100% parameterized EF Core LINQ queries.
- **Global Error Handling:** `ExceptionHandlingMiddleware` safely converts `ValidationException` (`400`), `RecordNotFoundException` (`404`), `RuleViolationException` (`422`), and `DbUpdateException`/`SqliteException` (`503`) into user-friendly views or structured JSON without leaking stack traces.
- **Server-Synced Anti-Cheat Pomodoro Timer (`BR-06`–`BR-09`):** Session start time is stored on the server (`StartTimeUtc`); refreshing the browser or editing client timers cannot bypass the 80% server-elapsed duration validation.

---

## 5. Real-Time SignalR, REST API & Swagger UI

- **SignalR (`Hubs/FocusHub.cs`):** Broadcasts live Exam Boss HP drops, Boss Defeat celebrations, live leaderboard XP pulses, newly published Mentor challenges, and instant Mentor class announcements directly to connected browsers.
- **REST API & Swagger (`/swagger`):** Exposes 12 JSON endpoints across `PublicApi`, `AuthApi`, `CoursesApi`, `QuestsApi`, and `FocusApi` with full OpenAPI 3.0 documentation and interactive Swagger testing.

---

## 6. Automated Testing, Bug Resolution & CI/CD

- **Automated xUnit Suite (`FocusQuest.Tests`):** **21/21 passing tests** covering all 15 accountability rules (`T01–T15`), 4 bug-fix regression tests, and full HTTP integration tests against live middleware, EF Core SQLite migrations, Swagger JSON, and authenticated REST endpoints. See [`docs/TEST_PLAN.md`](TEST_PLAN.md).
- **Verified Bug Log (`docs/BUG_LOG.md`):** 5 genuine UI, CSS, domain-model, and service-validation bugs discovered during testing, fixed in atomic commits (`fe95b22`, `c976f15`, `b6a7909`, `aa12960`, `fe064dc`), and verified via regression tests and headless Chrome captures.
- **CI/CD & Cloud Deployment:** GitHub Actions (`.github/workflows/ci.yml`) automatically restores, builds (`Release`), and runs all 21 xUnit tests on every push and pull request. Multi-stage `Dockerfile` and `render.yaml` enable reproducible containerized execution and one-click Render cloud deployment.

---

## 7. Team Contribution Matrix

| Member | Reg. No. | Key Responsibilities & Pull Requests |
|---|---|---|
| **Ahmad Minhal** | `09-131242-010` | Project setup, OOP domain models & EF Core SQLite schema (PR #1), Auth/Lockout & Middleware (PR #2), Courses/Quests/Boss polymorphic refactoring & Focus/Gamification backend (PR #5, PR #6), Molten Dragon visual redesign (PR #7), SignalR + Mentor/Admin backend services (PR #8), 5 verified bug fixes + REST API/Swagger + 21 xUnit tests (PR #10), GitHub Actions CI + Docker/Render + Final documentation & `v1.0` release (PR #11). |
| **Ameer Hamza** | `09-131242-018` | Responsive mobile-first layout, Focus Quest theme CSS, Landing/Rules & Auth UI with password meter (PR #3), Progress Log formatting & peer code reviews across PRs #1, #2, #5, #6, #7, #8 (PR #4), Full-Dark Molten Dragon UI for Mentor Command Hub & Admin System Forge Console, custom dark-fantasy banners, SignalR leaderboard pulse UI & Week 3 progress tracking (PR #9). |

---

## 8. Conclusion

Focus Quest fulfills every architectural, object-oriented, database, security, real-time, API, testing, CI/CD, and collaborative Git workflow objective for **SEL-311 Software Construction**, culminating in the verified **`v1.0`** production release.
