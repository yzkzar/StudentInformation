# Agent instructions

> Update this file automatically if needed.

- This is a single-project C# WinForms app targeting .NET Framework 4.7.2 (`StudentInformation/StudentInformation.csproj`, solution `StudentInformation.slnx`); `Program.cs` starts `UI/Auth/LoginForm`, the login form.
- A separate static front-end prototype lives in `StudentInformation-UI/` (entry point `StudentInformation-UI/index.html`, documented in its own `README.md`). It uses HTML/CSS/vanilla JS with mock data only and is not built by the WinForms solution. Keep the two codebases separate.
- Build/run with `dotnet restore`, `dotnet build StudentInformation.slnx`, and `dotnet run --project StudentInformation\StudentInformation.csproj`; there are no test, lint, formatter, migration, or code-generation commands configured.
- The IT13 feature set is now implemented in the WinForms app: role-aware shell (`UI/Shell/MainForm`) with dashboard, students, student records, programs, subjects, instructors, terms, class sections and schedules, enrollments, attendance, grades, user accounts, and printable reports. Crystal Reports is not installed, so `UI/Reports/ReportsPage` prints with `System.Drawing.Printing` instead.
- Database setup: run `Database/schema.sql` and then `Database/seed.sql` against `.\SQLEXPRESS` / `StudentInformation` (`sqlcmd -S .\SQLEXPRESS -E -C -d StudentInformation -i "Database\schema.sql"`). The scripts rely on `SET QUOTED_IDENTIFIER ON`.
- Demo accounts: `admin/admin`, `registrar/Admin@2026`, `r.salazar/Instructor@2026`, `alyssa.santos/Student@2026`, `m.cruz/Instructor@2026`. Accounts live in `dbo.Users` and passwords are PBKDF2 hashes handled by `Data/PasswordHasher.cs`.
- Project layout: forms and other presentation code live under `UI/<Feature>`; data-access types live under `Data` (with SQL repositories in `Data/Repositories`); shared connection setup is `Data/Database.cs`; project-wide resources/settings remain in `Properties`. Add new features to `UI/<Feature>` and `Data/Repositories` rather than to the project root.
- Use `docs/IT13-Final-Project.md` as the project scope reference. Keep the core focus on student registration, courses/programs, subjects, enrollment, sections/classes, schedules, instructor assignment, attendance, grades, academic records, student accounts, and Crystal Reports; do not add unrelated modules without explicit scope.
- Prefer the WinForms Visual Studio Designer for form layout, control placement, and sizing; keep behavior and event handling in the corresponding `.cs` files, not in `*.Designer.cs` files.
- Keep presentation separate from data access; the backend is MSSQL via ADO.NET with parameterized SQL. The connection string is configured in `App.config` and read through `Data/Database.cs`; all data access uses `Microsoft.Data.SqlClient` through `Data/SqlHelper.cs`, and roles/statuses/grade rules live in `Data/AcademicRules.cs`. Use the shared UI pieces (`UI/Common/ModulePage`, `RecordEditorDialog`, `FormField`, `Ui`, and `UI/Theme/AppTheme`) when adding screens so the blue-and-white theme stays consistent.
- Verify changes with `dotnet build`; close `bin\Debug\StudentInformation.exe` first if the build reports that the executable is locked.

## UI/UX guidance

Apply this only to UI-related tasks. Before building, changing, or reviewing interface elements, read [ai-ui-ux-practices-to-avoid-list.md](docs/.angel/ui-ux/ai-ui-ux-practices-to-avoid-list.md) and avoid the patterns it lists. Do not consult it for non-UI tasks.
