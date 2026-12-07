# Student Information System

A C# Windows Forms desktop app for the IT13 final project, built on .NET Framework 4.7.2 with a Microsoft SQL Server (ADO.NET) backend. It is intended to manage student records and academic processes: registration, enrollment, courses, subjects, sections, schedules, attendance, and grades.

## Status

- Login form (`StudentInformation/UI/Auth/LoginForm.cs`) authenticates against the `StudentInformation` table.
- Dashboard (`StudentInformation/UI/Dashboard/DashboardForm.cs`) is still a placeholder.
- All other modules and Crystal Reports are not implemented yet.

## Project layout

```text
StudentInformation/
├── Program.cs                 # Application entry point
├── App.config                 # Connection string and runtime settings
├── Data/
│   ├── Database.cs            # SqlConnection factory
│   └── Repositories/          # Parameterized SQL data access
├── Properties/                # Assembly info, resources, settings
└── UI/
    ├── Auth/                  # LoginForm
    └── Dashboard/             # DashboardForm
```

## Build and run

Requires Visual Studio 2022, the .NET Framework 4.7.2 targeting pack, and SQL Server Express on `.\SQLEXPRESS` with a `StudentInformation` database.

```powershell
dotnet restore
dotnet build StudentInformation.slnx
dotnet run --project StudentInformation\StudentInformation.csproj
```

The connection string lives in `App.config` and is read through `Data/Database.cs`, and the login expects a `StudentInformation` table with `Email` and `Password` columns. Passwords are currently stored in plain text.

## Docs

- [IT13 project instructions and scope](docs/IT13-Final-Project.md)
- [Project goals and forms/screens inventory](docs/Project-Goals.md)
