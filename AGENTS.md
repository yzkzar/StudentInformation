# Agent instructions

> Update this file automatically if needed.

- This is a single-project C# WinForms app targeting .NET Framework 4.7.2 (`StudentInformation/StudentInformation.csproj`, solution `StudentInformation.slnx`); `Program.cs` starts `UI/Auth/LoginForm`, the login form.
- Build/run with `dotnet restore`, `dotnet build StudentInformation.slnx`, and `dotnet run --project StudentInformation\StudentInformation.csproj`; there are no test, lint, formatter, migration, or code-generation commands configured.
- Only the login form (`UI/Auth/LoginForm`) and a placeholder dashboard (`UI/Dashboard/DashboardForm`) exist; the enrollment/attendance/grading/reporting layers are not implemented yet.
- Project layout: forms and other presentation code live under `UI/<Feature>`; data-access types live under `Data` (with SQL repositories in `Data/Repositories`); shared connection setup is `Data/Database.cs`; project-wide resources/settings remain in `Properties`. Add new features to `UI/<Feature>` and `Data/Repositories` rather than to the project root.
- Use `docs/IT13-Final-Project.md` as the project scope reference. Keep the core focus on student registration, courses/programs, subjects, enrollment, sections/classes, schedules, instructor assignment, attendance, grades, academic records, student accounts, and Crystal Reports; do not add unrelated modules without explicit scope.
- Prefer the WinForms Visual Studio Designer for form layout, control placement, and sizing; keep behavior and event handling in the corresponding `.cs` files, not in `*.Designer.cs` files.
- Keep presentation separate from data access; the backend is MSSQL via ADO.NET with parameterized SQL. The connection string is configured in `App.config` and read through `Data/Database.cs`; passwords are plain text, and `Microsoft.Data.SqlClient` is installed even though the login code uses `System.Data.SqlClient` — improve these as related work is done.
- Verify changes with `dotnet build`; close `bin\Debug\StudentInformation.exe` first if the build reports that the executable is locked.

## UI/UX guidance

Apply this only to UI-related tasks. Before building, changing, or reviewing interface elements, read [ai-ui-ux-practices-to-avoid-list.md](docs/.angel/ui-ux/ai-ui-ux-practices-to-avoid-list.md) and avoid the patterns it lists. Do not consult it for non-UI tasks.
