# Student Information System

A C# Windows Forms desktop app for the IT13 final project, built on .NET Framework 4.7.2 with a Microsoft SQL Server (ADO.NET) backend. It manages student registration, programs, subjects, sections and schedules, enrollment, instructor assignment, attendance, grades, academic records, student accounts, and printable reports.

## Status

The WinForms app is feature-complete for the IT13 scope:

- Login (`UI/Auth/LoginForm`) authenticates against `dbo.Users` with PBKDF2 password hashes and a short lockout after repeated failures.
- Role-aware shell (`UI/Shell/MainForm`) with a live, data-driven dashboard for administrators, instructors, and students.
- Academic setup: programs, subjects, instructors, terms, class sections, and meeting schedules.
- Student management: student records, enrollment with unit/overlap checks, attendance sheets, and grade encoding with submit/reopen locking.
- Student records with current enrollment, completed subjects, weighted average, and units earned.
- User accounts for administrators, instructors, and students.
- Printable reports (enrollment, grade, and attendance summaries, students without enrollment, sections without an instructor, and individual student records) rendered with `System.Drawing.Printing` — Crystal Reports is not installed in this environment.
- A separate static front-end prototype of the full system lives in
  [`StudentInformation-UI/`](StudentInformation-UI/README.md). It is not connected to the WinForms app or
  SQL Server; open `StudentInformation-UI/index.html` to run it.

Academic rules (grade weights, passing mark, unit cap, roles, and statuses) are defined once in
`StudentInformation/Data/AcademicRules.cs`.

## Demo accounts

| Role | Username | Password |
| --- | --- | --- |
| Administrator | `admin` | `admin` |
| Administrator (registrar persona) | `registrar` | `Admin@2026` |
| Instructor | `r.salazar` | `Instructor@2026` |
| Instructor | `m.cruz` | `Instructor@2026` |
| Student | `alyssa.santos` | `Student@2026` |

`admin` is kept for backward compatibility. Everything else comes from `Database/seed.sql`.

## Project layout

```text
StudentInformation/
├── Program.cs                 # Application entry point
├── App.config                 # Connection string and runtime settings
├── Data/
│   ├── AcademicRules.cs       # Roles, statuses, grade rules
│   ├── Database.cs            # SqlConnection factory
│   ├── PasswordHasher.cs      # PBKDF2 hashing and verification
│   ├── SqlHelper.cs           # Parameterized query/execute/scalar helpers
│   └── Repositories/          # Parameterized SQL data access
├── Properties/                # Assembly info, resources, settings
└── UI/
    ├── Auth/                  # LoginForm
    ├── Account/               # ChangePasswordForm
    ├── Shell/                 # MainForm shell and navigation
    ├── Common/                # ModulePage, RecordEditorDialog, FormField, Ui
    ├── Dashboard/             # Role-aware DashboardPage
    ├── Students/              # Student registration
    ├── Records/               # Student academic records
    ├── Setup/                 # Programs, subjects, instructors, terms, sections
    ├── Enrollment/            # Enrollment entry
    ├── Attendance/            # Attendance sheets
    ├── Grades/                # Grade encoding and submission
    ├── Administration/        # User accounts
    ├── Reports/               # Printable reports
    └── Theme/                 # Colors, fonts, custom controls
Database/
├── schema.sql                 # Tables, indexes, constraints
└── seed.sql                   # Demo programs, subjects, students, accounts
```

## Database setup

Requires SQL Server Express on `.\SQLEXPRESS` and a `StudentInformation` database. Create the database,
then run the scripts in order:

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -Q "CREATE DATABASE StudentInformation"
sqlcmd -S .\SQLEXPRESS -E -C -d StudentInformation -i "Database\schema.sql"
sqlcmd -S .\SQLEXPRESS -E -C -d StudentInformation -i "Database\seed.sql"
```

Both scripts are re-runnable where it matters: schema objects are created only when missing, and seed
data is inserted only when a table is empty. The scripts set `QUOTED_IDENTIFIER ON` because the schema
uses filtered indexes.

The connection string lives in `App.config` and is read through `Data/Database.cs`.

## Build and run

Requires Visual Studio 2022, the .NET Framework 4.7.2 targeting pack, and SQL Server Express.

```powershell
dotnet restore
dotnet build StudentInformation.slnx
dotnet run --project StudentInformation\StudentInformation.csproj
```

The project uses `packages.config`, so the `packages` folder is restored locally and is not committed; restore
before building. CI (`.github/workflows/build.yml`) does the same on `windows-latest` for pushes and pull
requests to `master`: it restores packages with `nuget.exe` into the repository-root `packages` folder, then
builds with MSBuild.

## Docs

- [IT13 project instructions and scope](docs/IT13-Final-Project.md)
- [Project goals and forms/screens inventory](docs/Project-Goals.md)
- [Manual test checklist](docs/Test-Checklist.md)
