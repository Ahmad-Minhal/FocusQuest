# Focus Quest — Project Progress Log

This file tracks weekly development progress, responsibilities, issues encountered, next steps, and GitHub commit references for **Focus Quest** (SEL-311 Software Construction, Bahria University H-11 Islamabad).

- **Group Members:** Ahmad Minhal (`09-131242-010`) & Ameer Hamza (`09-131242-018`)
- **Instructor:** Engr. Saad Mazhar Khan
- **Repository:** https://github.com/Ahmad-Minhal/FocusQuest

---

## Weekly Progress Table

| Date | What Was Done | Who Did It | Problems Met | Next Step | Commit Reference |
|---|---|---|---|---|---|
| 2026-11-22 | Initialized repository, created ASP.NET Core 9.0 MVC skeleton, configured `global.json` and `.gitignore`. | Ahmad Minhal | Ensured matching .NET 9.0 SDK version between team laptops. | Prepare SRS, SDS, low-fidelity prototype, and detailed README. | [`5841feb`](https://github.com/Ahmad-Minhal/FocusQuest/commit/5841feb) |
| 2026-11-28 | Added `docs/SRS.pdf`, `docs/SDS.pdf`, `docs/PROTOTYPE.pdf`, updated `README.md`, and cleaned repository files. | Ahmad Minhal & Ameer Hamza | Minor formatting escapes appeared in initial `PROGRESS_LOG.md`. | Implement core OOP domain models, EF Core SQLite database, and authentication. | [`5170933`](https://github.com/Ahmad-Minhal/FocusQuest/commit/5170933) |
| 2026-12-05 | Implemented custom exceptions, `ExceptionHandlingMiddleware`, OOP domain models (`User` & `StudyQuest` inheritance/polymorphism, encapsulated XP/Coins/Boss HP), `AppDbContext` with SQLite migration + `docs/database.sql`, repository layer, and `AuthService` with salted hashing & 15-min lockout (PR #1 & PR #2). | Ahmad Minhal (reviewed & merged by Ameer Hamza) | Resolved ambiguous `ValidationException` clash between custom exception and `System.ComponentModel.DataAnnotations`. | Build Courses, Topics, Quests, refactoring demo, Exam Boss, and Pomodoro Focus Session services. | PR #1 & PR #2 on `main` |
| 2026-12-05 | Built responsive mobile-first layout (`_Layout.cshtml`), Focus Quest CSS theme (`site.css`), Landing/Rules pages, styled Auth screens with password strength indicator, and cleaned `PROGRESS_LOG.md` table format. | Ameer Hamza (reviewed & merged by Ahmad Minhal) | Needed clean role-aware navigation that adapts on mobile screens without breaking existing MVC routes. | Build Student Dashboard, Courses/Quests UI, Focus Timer UI, Chart.js Analytics, and xUnit automated tests. | PR #3 & PR #4 on `main` |
