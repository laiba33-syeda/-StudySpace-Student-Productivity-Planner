
# StudySpace – Student Productivity Planner

## 1. Project Description

StudySpace is a web-based Student Productivity and Study Planner application developed to help students manage their academic activities efficiently.

The application provides a centralized platform where students can organize their tasks, plan weekly schedules, manage study sessions, and monitor their academic productivity.

The main goal of StudySpace is to improve students' time management, organization, consistency, and study performance.

## 2. Main Features

### Dashboard
Provides an overview of the student's productivity and academic activities.

### Task Management
- Add new tasks.
- Edit existing tasks.
- Delete tasks.
- Mark tasks as completed.
- Set task priorities and due dates.
- Track upcoming and overdue tasks.

### Weekly Planner
- Organize tasks according to dates.
- View scheduled tasks.
- Add and manage weekly study activities.

### Study Timer
- Start, pause, resume, and reset study sessions.
- Track focused study time.
- Record study session information.

### Progress Tracking
- Monitor completed and pending tasks.
- Track daily and weekly study time.
- View productivity and consistency reports.
- Analyze study performance.

## 3. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| Blazor | Web application framework |
| .NET 8 | Application platform |
| HTML | Page structure |
| CSS | User interface styling |
| Entity Framework Core | Database operations |
| LINQ | Data querying and filtering |
| SQL Server | Database management |
| SQL Server Management Studio | Database administration |
| Visual Studio 2022 | Development environment |

## 4. Project Architecture

StudySpace follows a layered application structure:

- **Components/Pages:** Contains the application's user interface and pages.
- **Models:** Contains the data models and entity classes.
- **Services:** Contains application logic and database operations.
- **Data:** Contains the Entity Framework Core DbContext.
- **wwwroot:** Contains CSS and other static resources.
- **Program.cs:** Configures application services and database connectivity.
- **appsettings.json:** Contains application configuration and connection string settings.

## 5. Database Configuration

Database Name: StudentProductivityDB

Database Server: BIBA\SQLEXPRESS02

Database Management System: Microsoft SQL Server

Authentication: Windows Authentication

Entity Framework Core is used to connect the application with SQL Server.

### Database Tables

1. Tasks
2. PlannerTasks
3. StudySessions

### Connection String Configuration

Update the connection string in `appsettings.json` according to your local SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=BIBA\\SQLEXPRESS02;Database=StudentProductivityDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```


## 6. Setup Instructions

### Prerequisites

Install the following software:

- Visual Studio 2022
- .NET 8 SDK
- SQL Server
- SQL Server Management Studio (SSMS)

### Steps to Run the Project

1. Clone or download the GitHub repository.
2. Open the solution file (`.sln`) in Visual Studio 2022.
3. Configure the SQL Server connection string in `appsettings.json`.
4. Open Package Manager Console in Visual Studio.
5. Select the project containing `AppDbContext` as the Default Project.
6. Run the following command to apply database migrations:

   Update-Database

7. Build the solution.
8. Run the application using Visual Studio.

## 7. Entity Framework Core and LINQ

Entity Framework Core is used for database connectivity and CRUD operations.

LINQ is used to retrieve, filter, sort, and analyze application data.

The application uses services such as:

- TaskService
- PlannerService
- StudySessionService

These services communicate with the database through AppDbContext.

## 8. Project Purpose

StudySpace aims to provide students with a simple and organized environment for managing academic responsibilities, maintaining study consistency, and improving productivity.

## 9. Developed By

Group Members:

- Member 1: [SYEDA LAIBA TASSAWAR BUKHARI] – [241101 ] 
- Member 2: [AQSA MALIK] – [241149] 
- Member 3: [MANAL ZAHRA] – [241063]

## 10. Future Improvements

- Enhanced study reminders and notifications.
- Additional productivity reports.
- Improved study session analytics.
- More personalized study planning features.
