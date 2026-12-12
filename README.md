# CampusConnect – University Internship & Job Placement Portal

CampusConnect is a university-managed web application developed to simplify the internship and job placement process. It connects students with employment opportunities through a centralized platform where students can explore opportunities, check eligibility, apply, and track their application progress.

The University Placement Office manages company information, job postings, applications, candidate shortlisting, and recruitment outcomes.

## Overview

The system has two main roles:

- **Student:** Manages academic profile, uploads CV, browses opportunities, checks eligibility, applies, and tracks applications.
- **Admin (Placement Office):** Manages companies, publishes opportunities, defines eligibility criteria, reviews applications, shortlists candidates, and updates recruitment outcomes.

Companies do not have separate login accounts. Their information and opportunities are managed by the Placement Office.

## Features

### Student Module
- Student registration and login.
- Student profile management.
- CV upload and management.
- Browse internship and full-time opportunities.
- Dynamic eligibility checking.
- Eligibility failure reasons.
- Apply with an optional cover letter.
- View and track applications.
- Withdraw applications when permitted.

### Admin Module
- Admin dashboard with placement statistics.
- Company management (Add, Edit, Delete).
- Opportunity management (Add, Edit, Delete).
- Publish and manage internship and job listings.
- Set individual eligibility criteria for each opportunity.
- Review student applications and CVs.
- Shortlist and forward candidates to companies.
- Update application statuses.
- Record recruitment outcomes and notes.
- Manage student and placement records.

## Dynamic Eligibility System

CampusConnect includes a dynamic eligibility checking mechanism that evaluates student profiles against the requirements of individual opportunities.

The system checks:

- Minimum CGPA
- Minimum semester
- Department requirements
- Required skills

Students can see whether they are eligible or not eligible, along with the reasons for ineligibility.

Eligibility does not guarantee selection. Final shortlisting decisions are made by the Admin.

## Application Workflow

The application process follows these stages:

`Submitted → Under Review → Shortlisted → Forwarded → Interview → Selected / Rejected`

Students can withdraw applications during the permitted early stages.

The Placement Office forwards shortlisted candidates' profiles to companies through external communication channels and records the recruitment outcomes in the portal.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC (.NET 8) | Web application framework |
| SQL Server LocalDB | Database |
| Entity Framework Core | Database operations |
| Razor Views (CSHTML) | Dynamic frontend pages |
| HTML5 & CSS3 | Web structure and styling |
| Bootstrap 5 | Responsive UI |
| JavaScript | Client-side functionality |
| Fetch API & AJAX | Asynchronous operations |
| Visual Studio 2022 | Development environment |

## Database Design

The project uses SQL Server with Entity Framework Core (Database-First Approach).

Main database entities:

1. **Login** – User authentication and roles.
2. **StudentProfile** – Student academic information, skills, and CV.
3. **Company** – Company information.
4. **Opportunity** – Internship and job listings with eligibility criteria.
5. **Application** – Student applications and current status.
6. **ApplicationStatusHistory** – Application status changes and Admin notes.

## Project Architecture

The application follows the Model-View-Controller (MVC) architecture.

- **Models:** Database entities and data structures.
- **Views:** Razor/CSHTML pages for the user interface.
- **Controllers:** Handle requests, application logic, and navigation.
- **ViewModels:** Manage data passed between controllers and views.
- **Services:** Handle reusable business logic, including eligibility checking.
- **Data:** Contains the database context and Entity Framework configuration.

## Installation & Setup

### Prerequisites
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB
- SQL Server Object Explorer

### Steps

**1. Clone the repository**

```bash
git clone https://github.com/FizzaFaisal07/CampusConnect.git
```

**2. Open the project**

Open the `.sln` file in Visual Studio 2022.

**3. Configure the database**

Update the connection string in `appsettings.json` according to your SQL Server LocalDB configuration.

**4. Database setup**

Ensure that the CampusConnect database and required tables are available. The project uses the Entity Framework Core Database-First approach.

**5. Restore dependencies**

```bash
dotnet restore
```

**6. Build the project**

```bash
dotnet build
```

**7. Run the application**

```bash
dotnet run
```

Alternatively, press `F5` in Visual Studio to run the project.

## Project Scope

- Two roles: Student and Admin.
- Company management is handled by the Placement Office.
- No separate company login or dashboard.
- No AI-based CV parsing or automated candidate scoring.
- Interviews and tests are conducted externally.
- Recruitment outcomes are recorded by the Admin.

## Future Improvements

- Email notifications for application status updates.
- Advanced placement analytics and reports.
- Opportunity bookmarking.
- Improved application tracking and reporting.

## Author

**Fizza Faisal**

GitHub: [@FizzaFaisal07](https://github.com/FizzaFaisal07)

---

*CampusConnect – Connecting Students with Career Opportunities.*
