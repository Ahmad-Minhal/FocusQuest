# FOCUS QUEST
### A Rule-Driven Study Accountability and Exam Preparation Platform

---

## 1. Project Overview

Focus Quest is a web-based study accountability and examination preparation platform designed to help university students organize their academic activities and maintain consistent study habits.

The platform allows students to manage their courses, divide subjects into topics and study quests, complete focused study sessions, and monitor their examination preparation progress.

Focus Quest introduces gamification features such as XP points, coins, badges, study streaks, and an examination Boss system to make academic progress measurable and engaging.

## 2. Project Objectives

The main objectives of Focus Quest are:

- Help university students organize their examination preparation.
- Divide courses into manageable topics and study quests.
- Encourage focused study through validated focus sessions.
- Track academic progress and study consistency.
- Introduce rewards and achievements for completed study activities.
- Allow mentors to publish challenges and monitor student preparation.

## 3. Main Features

### 3.1 Student Features

- User registration and login.
- Course and topic management.
- Study quest creation and tracking.
- Focus session timer.
- XP and coin rewards.
- Examination Boss progress.
- Study streaks and achievement badges.
- Personal study progress overview.

### 3.2 Mentor Features

- Create and publish study challenges.
- Monitor student preparation progress.
- View class-level progress information.

### 3.3 Administrator Features

- Manage user accounts.
- Manage application rules.
- Maintain system-level controls.

## 4. Technology Stack

| Component | Technology |
|---|---|
| Frontend | HTML, CSS, JavaScript |
| Backend | C# and ASP.NET Core MVC |
| Database | SQLite |
| ORM | Entity Framework Core |
| Charts | Chart.js |
| Real-Time Communication | SignalR |
| IDE | Visual Studio 2022 |
| Version Control | Git and GitHub |
| Testing Framework | xUnit |

## 5. System Architecture

Focus Quest follows a layered architecture to separate different responsibilities of the application.

The proposed layers are:

1. Presentation Layer
2. Controller Layer
3. Business Logic Layer
4. Data Access Layer
5. Database Layer

This architecture improves code organization, maintainability, and testing.

## 6. Project Structure

```text
FocusQuest/
│
├── Controllers/
├── Models/
├── Views/
├── Services/
├── Repositories/
├── Data/
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── images/
│
├── docs/
│   ├── SRS.pdf
│   ├── SDS.pdf
│   └── PROTOTYPE.pdf
│
├── Tests/
├── README.md
├── PROGRESS_LOG.md
└── FocusQuest.sln
```

Note: This represents the planned project structure. Additional folders and files will be added as development progresses.

## 7. Business Rules

The application is designed around the following study accountability rules:

- Email addresses must be unique.
- Quest deadlines cannot be in the past.
- Focus sessions must be between 15 and 60 minutes.
- A focus session counts only after at least 80% completion.
- Overlapping focus sessions are not allowed.
- Completed quests cannot be repeated for additional rewards.
- Rewards can only be redeemed when sufficient coins are available.
- Study streaks are based on valid focus sessions.
- Users can only access features permitted by their assigned roles.

## 8. Development Environment

The project is intended to be developed using Visual Studio 2022 and the .NET SDK.

### 8.1 Prerequisites

- Windows operating system.
- Visual Studio 2022.
- Compatible .NET SDK.
- Git.
- GitHub account.

### 8.2 Setup Instructions

1. Clone the Focus Quest repository from GitHub.
2. Open the solution file in Visual Studio 2022.
3. Restore the required NuGet packages.
4. Configure the database and apply migrations when database setup is implemented.
5. Build the solution.
6. Run the application through Visual Studio.

Database configuration and migration instructions will be updated as development progresses.

## 9. Project Documentation

The `docs` folder contains the main project documentation:

- **SRS.pdf:** Software Requirements Specification.
- **SDS.pdf:** Software Design Specification.
- **PROTOTYPE.pdf:** Low-Fidelity Prototype.

The documentation describes the project requirements, software design, architecture, database structure, and initial user interface layouts.

## 10. Group Members

| Name | Registration Number |
|---|---|
| Ahmad Minhal | 09-131242-010 |
| Ameer Hamza | 09-131242-018 |

**Course:** Software Construction (SEL-311)  
**Class:** BSE 5B  
**Department:** Software Engineering  
**Institution:** Bahria University, H-11 Campus, Islamabad  
**Instructor:** Engr. Saad Mazhar Khan

## 11. Project Status

Focus Quest is being developed as a group software construction project.

The requirements specification, software design documentation, and initial low-fidelity interface prototype have been prepared as part of the project documentation process.

Application implementation, database integration, testing, and additional features will be developed and documented as the project progresses.

## 12. Repository

The source code and project documentation are maintained in the Focus Quest GitHub repository.

Development updates, implementation changes, and testing progress will be recorded through Git commits and the project progress log.