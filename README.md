# \# FOCUS QUEST

# \### A Rule-Driven Study Accountability and Exam Preparation Platform

# 

# \## 1. Project Overview

# 

# Focus Quest is a web-based study accountability and examination preparation platform designed to help university students organize their academic work and maintain consistent study habits.

# 

# The platform allows students to manage courses, divide subjects into topics and quests, complete focused study sessions, and monitor their examination preparation progress.

# 

# Focus Quest uses gamification concepts such as XP, coins, badges, study streaks, and an examination Boss system to make study progress measurable and engaging.

# 

# \## 2. Project Objectives

# 

# \- Help students organize their examination preparation.

# \- Divide courses into manageable topics and quests.

# \- Encourage focused study through validated focus sessions.

# \- Track student progress and study consistency.

# \- Introduce rewards and achievements for completed study activities.

# \- Allow mentors to publish challenges and monitor preparation progress.

# 

# \## 3. Main Features

# 

# \### Student Features

# \- Account registration and login.

# \- Course and topic management.

# \- Study quest creation and tracking.

# \- Focus session timer.

# \- XP and coin rewards.

# \- Examination Boss progress.

# \- Study streaks and achievement badges.

# 

# \### Mentor Features

# \- Create study challenges.

# \- Monitor student preparation progress.

# \- View class-level progress information.

# 

# \### Administrator Features

# \- Manage user accounts.

# \- Manage application rules.

# \- Maintain system-level controls.

# 

# \## 4. Technology Stack

# 

# | Component | Technology |

# |---|---|

# | Frontend | HTML, CSS, JavaScript |

# | Backend | C# and ASP.NET Core MVC |

# | Database | SQLite |

# | ORM | Entity Framework Core |

# | Charts | Chart.js |

# | Real-Time Communication | SignalR |

# | IDE | Visual Studio 2022 |

# | Version Control | Git and GitHub |

# | Testing | xUnit |

# 

# \## 5. System Architecture

# 

# The proposed system follows a layered architecture:

# 

# 1\. Presentation Layer

# 2\. Controller Layer

# 3\. Business Logic Layer

# 4\. Data Access Layer

# 5\. Database Layer

# 

# This structure separates user interface operations, application rules, and database responsibilities.

# 

# \## 6. Project Structure

# 

# ```text

# FocusQuest/

# │

# ├── Controllers/

# ├── Models/

# ├── Views/

# ├── Services/

# ├── Repositories/

# ├── Data/

# ├── wwwroot/

# │   ├── css/

# │   ├── js/

# │   └── images/

# │

# ├── docs/

# │   ├── FocusQuest\_SRS.docx

# │   ├── FocusQuest\_SDS.docx

# │   └── FocusQuest\_Low\_Fidelity\_Prototype.docx

# │

# ├── Tests/

# ├── README.md

# └── PROGRESS\_LOG.md

# ```

# 

# \*Note: This is the planned project structure. Some folders and files will be added as development progresses.\*

# 

# \## 7. Business Rules

# 

# The application is designed around defined study accountability rules:

# 

# \- Email addresses must be unique.

# \- Quest deadlines cannot be in the past.

# \- Focus sessions must be between 15 and 60 minutes.

# \- A session counts only after at least 80% completion.

# \- Overlapping focus sessions are not allowed.

# \- Completed quests cannot be repeated for additional rewards.

# \- Rewards require sufficient coins.

# \- Study streaks are based on valid focus sessions.

# 

# \## 8. Development Setup

# 

# The project is intended to be developed using Visual Studio 2022 and the .NET SDK.

# 

# \### Prerequisites

# \- Windows operating system.

# \- Visual Studio 2022.

# \- Compatible .NET SDK.

# \- Git.

# \- GitHub account.

# 

# \### Setup Instructions

# 

# 1\. Clone the repository from GitHub.

# 2\. Open the project solution in Visual Studio 2022.

# 3\. Restore the required NuGet packages.

# 4\. Apply the required Entity Framework Core database migrations when configured.

# 5\. Build the solution.

# 6\. Run the application through Visual Studio.

# 

# \*Database setup and migration commands will be finalized as the database implementation is completed.\*

# 

# \## 9. Documentation

# 

# The `docs` folder contains the project's documentation:

# 

# \- Software Requirements Specification (SRS)

# \- Software Design Specification (SDS)

# \- Low-Fidelity Prototype

# 

# Additional development and testing documentation will be maintained during implementation.

# 

# \## 10. Group Members

# 

# | Name | Registration Number |

# |---|---|

# | Ahmad Minhal | 09-131242-010 |

# | Ameer Hamza | 09-131242-018 |

# 

# \*\*Course:\*\* Software Construction (SEL-311)  

# \*\*Class:\*\* BSE 5B  

# \*\*Department:\*\* Software Engineering  

# \*\*Institution:\*\* Bahria University, H-11 Campus, Islamabad  

# \*\*Instructor:\*\* Engr. Saad Mazhar Khan

# 

# \## 11. Project Status

# 

# Focus Quest is being developed as a group software construction project. Requirements analysis, system design, and initial interface prototyping are part of the planned development process.

# 

# The implementation, integration, and testing activities will be updated as development progresses.

