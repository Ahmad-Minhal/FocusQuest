# FOCUS QUEST — Rule-Driven Study Accountability & Exam Preparation Platform

![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20SignalR-0078D4?style=for-the-badge)
![SQLite + EF Core](https://img.shields.io/badge/Database-SQLite%20%2B%20EF%20Core%209-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Swagger UI](https://img.shields.io/badge/REST%20API-Swagger%20OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![xUnit Tests](https://img.shields.io/badge/xUnit%20Tests-21%2F21%20Passing-10B981?style=for-the-badge)
![Docker Ready](https://img.shields.io/badge/Docker-Render%20Ready-2496ED?style=for-the-badge&logo=docker&logoColor=white)

> **Focus Quest** transforms university exam preparation into a tamper-proof, server-enforced study battleground — connecting courses, topics, polymorphic study quests, server-synced Pomodoro sessions, live **Exam Boss HP bars** over **SignalR**, **Chart.js** analytics, **Mentor** readiness radars, and an **Admin** live rule engine.

---

## Live Platform Showcase

### Interactive Morphing Landing Arena & Split-Screen Dragon Sign-In
| Molten Dragon Landing Showcase | Dragon Split-Screen Authentication |
|---|---|
| ![Focus Quest Landing Arena](docs/screenshots/01-landing-arena.png) | ![Focus Quest Dragon Login](docs/screenshots/02-dragon-login.png) |

### Student Command Deck & Server-Synced Focus Arena
| Student Dashboard (KPIs, Boss HP & Analytics) | Circular SVG Pomodoro Focus Arena |
|---|---|
| ![Student Dashboard](docs/screenshots/03-student-dashboard.png) | ![Focus Pomodoro Arena](docs/screenshots/04-focus-pomodoro.png) |

### Mentor Command Hub, Admin System Forge & Interactive REST API
| Mentor Command Hub (Risk Radar + SignalR Live) | Admin System Forge Console (Live Rules + Audit) |
|---|---|
| ![Mentor Command Hub](docs/screenshots/05-mentor-command-hub.png) | ![Admin System Forge](docs/screenshots/06-admin-forge-console.png) |

![Focus Quest Swagger REST API](docs/screenshots/07-swagger-rest-api.png)

---

## Core Features by Role

### Student Workspace
- **Courses, Topics & Exam Bosses:** Organize subjects into topics and spawn Exam Bosses (`100 HP` down to `0 HP`) whose health drops strictly from real completed work.
- **Polymorphic Study Quests:** Create `ReadingQuest` (`15 XP`, `8 dmg`), `RevisionQuest` (`20 XP`, `12 dmg`), and `PracticeQuest` (`30 XP`, `18 dmg`) quests dispatched polymorphically through the abstract `StudyQuest` base class.
- **Tamper-Proof Pomodoro Focus Arena:** Server-timestamped `15–60 min` timer with glowing circular SVG progress ring, `>= 80%` elapsed validation, and overlap blocking.
- **Dragon Vault & Badges:** Redeem earned coins for rewards (`BR-13`) and unlock `HashSet`-deduplicated achievement badges (`BR-14`).
- **Champions Leaderboard & Chart.js Analytics:** 7-day verified XP rankings with live SignalR pulse, daily study wave chart, and course focus breakdown.

### Mentor Command Hub
- **At-Risk Scholar Radar:** Automatically flags students with upcoming exams (`<= 7 days`) below `50%` readiness or zero 7-day validated study activity.
- **Timed Study Challenges:** Launch XP sprint challenges (`BR-15` prevents joining after deadline).
- **Instant SignalR Broadcasts:** Publish class announcements pushed instantaneously as live toasts to every online student.

### Administrator System Forge Console
- **Live Rules Engine:** Tune `DailyXpCap`, Pomodoro duration bounds, completion percentage threshold, failed login lockout limits, and Boss defeat bonuses in real time with server-side validation.
- **Security & Account Controls:** Unlock brute-force locked accounts (`BR-02`) and activate/deactivate users safely (self-deactivation blocked).
- **Dragon Vault Manager & Immutable Audit Trail:** Manage store rewards and inspect timestamped administrative audit logs.

---

## 15 Server-Enforced Accountability Rules (`BR-01` – `BR-15`)

| Rule | Server-Side Enforcement |
|---|---|
| **BR-01** | Unique email per user account (case-insensitive) + strong password policy with salted PBKDF2 hashing |
| **BR-02** | 5 consecutive failed logins trigger a 15-minute account lockout |
| **BR-03** | Unique course names per student (case-insensitive) |
| **BR-04** | Study quest deadlines cannot be in the past |
| **BR-05** | Completed quests cannot be re-completed for duplicate XP/coins |
| **BR-06** | Pomodoro focus sessions must be between 15 and 60 minutes (admin-configurable bounds) |
| **BR-07** | Focus sessions validate only if server-elapsed duration is `>= 80%` of planned time |
| **BR-08** | Overlapping active Pomodoro focus sessions are rejected |
| **BR-09** | Abandoned focus sessions grant `0 XP`, `0 Coins`, and do not increment study streaks |
| **BR-10** | Exam Boss HP is strictly clamped within `0–100` |
| **BR-11** | Exam Boss defeat bonus (`+100 XP`, `+50 Coins`) is awarded strictly once per exam |
| **BR-12** | Daily XP Cap limits credited XP across quests and focus sessions |
| **BR-13** | Reward redemption requires sufficient student coin balance |
| **BR-14** | Achievement badges are deduplicated via `HashSet<int>` and unique DB index |
| **BR-15** | Expired mentor challenges block new student joins |

---

## REST API & Interactive Swagger UI (`/swagger`)

Interactive OpenAPI documentation is enabled at **`/swagger`**. Unauthenticated requests to protected `/api/*` endpoints return clean JSON `401 Unauthorized` (never HTML redirects).

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/health` | Public | Live service health & UTC server clock |
| `GET` | `/api/rules` | Public | Currently active server-enforced rule thresholds |
| `GET` | `/api/leaderboard?take=10` | Public | Top verified 7-day XP scholars |
| `POST` | `/api/auth/login` | Public | Authenticate & issue HttpOnly cookie (works inside Swagger UI) |
| `GET` | `/api/auth/me` | Authenticated | Return current user profile & role |
| `POST` | `/api/auth/logout` | Authenticated | Clear active session cookie |
| `GET` | `/api/courses` | Student | List student courses with topic & active Boss counts |
| `GET` | `/api/courses/{courseId}` | Student | Fetch specific course owned by student |
| `POST` | `/api/courses` | Student | Create a new course (`BR-03` enforced) |
| `GET` | `/api/quests` | Student | List student study quests |
| `POST` | `/api/quests` | Student | Create Reading, Practice, or Revision quest (`BR-04`) |
| `POST` | `/api/quests/{questId}/complete` | Student | Polymorphic quest completion + Boss damage (`BR-05`, `BR-10`, `BR-12`) |
| `GET` | `/api/focus/active` | Student | Get active server-synced Pomodoro session |
| `GET` | `/api/focus/history` | Student | Get recent focus session history |
| `POST` | `/api/focus/start` | Student | Start server-timed focus session (`BR-06`, `BR-08`) |
| `POST` | `/api/focus/{sessionId}/complete` | Student | Validate `>= 80%` elapsed rule & award XP/streak (`BR-07`) |
| `POST` | `/api/focus/{sessionId}/abandon` | Student | Abandon active focus session with zero reward (`BR-09`) |

---

## System Architecture

```text
FocusQuest/
├── .github/workflows/ci.yml      # GitHub Actions CI (Build + 21 xUnit Tests)
├── Dockerfile                    # Multi-stage .NET 9.0 production container
├── render.yaml                   # One-click Render cloud deployment blueprint
├── FocusQuest/                   # ASP.NET Core 9.0 MVC + REST API + SignalR app
│   ├── Controllers/              # MVC Role Controllers + Controllers/Api/ REST endpoints
│   ├── Hubs/FocusHub.cs          # Real-time SignalR hub
│   ├── Middleware/               # Global ExceptionHandlingMiddleware
│   ├── Models/                   # Encapsulated OOP models (User & StudyQuest hierarchies)
│   ├── Services/                 # Business logic layer (13 DI services)
│   ├── Repositories/             # EF Core SQLite data access layer
│   ├── Data/ & Migrations/       # AppDbContext, seed data & SQLite migrations
│   └── Views/ & wwwroot/         # Full-dark Molten Dragon UI, banners & JS engines
├── FocusQuest.Tests/             # xUnit suite (T01-T15 + 4 regressions + API/Swagger)
├── docs/
│   ├── SRS.pdf / SDS.pdf / PROTOTYPE.pdf
│   ├── database.sql              # Exported SQLite DDL schema
│   ├── BUG_LOG.md                # 5 verified real bugs with commit links
│   ├── TEST_PLAN.md              # 15-case test table (T01-T15) & integration results
│   ├── FINAL_REPORT.md           # Full SEL-311 academic final report
│   └── screenshots/              # 7 live UI & Swagger verification captures
└── PROGRESS_LOG.md               # Weekly team progress log with commit references
```

---

## Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git (and optionally Docker)

### 1. Run Locally
```bash
git clone https://github.com/Ahmad-Minhal/FocusQuest.git
cd FocusQuest
dotnet restore FocusQuest.sln
dotnet run --project FocusQuest/FocusQuest.csproj
```
Open **`http://localhost:5219`** in your browser (Swagger UI is live at **`http://localhost:5219/swagger`**).  
EF Core migrations apply automatically on first launch — register a **Student**, **Mentor**, and **Admin** account directly from `/Account/Register` *(the very first Admin account is unlocked automatically for clean setup)*.

### 2. Run Automated Tests (`21 / 21 Passing`)
```bash
dotnet test FocusQuest.sln --configuration Release --verbosity normal
```

### 3. Run with Docker / Deploy to Render
```bash
docker build -t focus-quest:v1.0 .
docker run -p 8080:8080 focus-quest:v1.0
```
To deploy publicly on **Render**, connect this GitHub repository as a **Blueprint (`render.yaml`)** or **Docker Web Service** — Render builds `Dockerfile` automatically and monitors `/api/health`.

---

## Documentation Index

- **[Project Progress Log](PROGRESS_LOG.md)** — Weekly milestones, responsibilities, and PR history (`PR #1` – `PR #11`)
- **[Bug Log (`docs/BUG_LOG.md`)](docs/BUG_LOG.md)** — 5 real verified defects with root causes and exact commit hashes
- **[Automated Test Plan (`docs/TEST_PLAN.md`)](docs/TEST_PLAN.md)** — Full `T01–T15` accountability matrix + regression & API test results
- **[Final Project Report (`docs/FINAL_REPORT.md`)](docs/FINAL_REPORT.md)** — Architecture, OOP refactoring, security, CI/CD, and team contribution matrix
- **[Database Schema (`docs/database.sql`)](docs/database.sql)** | **[SRS](docs/SRS.pdf)** | **[SDS](docs/SDS.pdf)** | **[Prototype](docs/PROTOTYPE.pdf)**

---

## Group Members

| Name | Registration Number | Role |
|---|---|---|
| **Ahmad Minhal** | `09-131242-010` | Backend Architecture, OOP/EF Core, SignalR, REST API/Swagger, xUnit Tests, CI/Docker |
| **Ameer Hamza** | `09-131242-018` | Responsive Layout, Molten Dragon Mentor & Admin UI, Peer Code Reviews, Progress Tracking |

**Course:** Software Construction (`SEL-311`) — **BSE 5B**  
**Department of Software Engineering, Bahria University, H-11 Campus, Islamabad**  
**Instructor:** Engr. Saad Mazhar Khan
