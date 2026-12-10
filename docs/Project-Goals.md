# Project Goals

Target: a defensible IT13 final-project submission — a working Student Information System demo, not a finished commercial product. Goals below are scoped to the code and requirements actually present in this repository, and are sized for a small student group working over one term.

Sources: `README.md`, `docs/IT13-Final-Project.md` (scope + general requirements), `AGENTS.md` (repo conventions), and the current source under `StudentInformation/`.

Last reviewed: 2026-12-09 (implementation status updated; see `README.md` for the current feature list).

## 1. Baseline (verified in code)

| Area | Current state |
| --- | --- |
| App shell | `Program.cs` runs `LoginForm`; on success the single-window `MainForm` shell opens with role-aware sidebar navigation, account menu, and sign out. Signing out returns to a fresh login. |
| Authentication | `UserRepository.Authenticate` verifies PBKDF2 hashes in `dbo.Users`; five failed attempts lock the form for 30 seconds; `ChangePasswordForm` verifies the current password before rehashing. |
| Authorization | Three roles (Administrator, Instructor, Student) from `AppSession.Current`. Navigation is role-based, instructors only see their own sections/students, and students only see their own record. |
| Dashboard | `UI/Dashboard/DashboardPage` shows live data: administrator enrollment/assignment/grade gaps, instructor teaching load and pending grade sheets, student subjects and attendance. |
| Data layer | `Microsoft.Data.SqlClient` through `Data/SqlHelper.cs`; repositories under `Data/Repositories`; transactions cover enrollment, attendance, grades, and term activation. |
| Schema | `Database/schema.sql` defines users, students, programs, subjects, instructors, terms, sections, schedules, enrollments, enrollment details, attendance, and grades with keys, constraints, and filtered indexes; `Database/seed.sql` supplies demo data. |
| Reports | `UI/Reports/ReportsPage` previews and prints six live reports through `PrintDocument`/`PrintPreviewDialog`. Crystal Reports is not installed, so the planned `.rpt` files were replaced by this fallback. |
| Quality gates | No tests, lint, or CI; `dotnet build StudentInformation.slnx` is the check. |

## 2. Scope

In scope (the 12 bullets from `docs/IT13-Final-Project.md` §7):

1. Student registration and management
2. Course and program management
3. Subject management
4. Student enrollment
5. Section and class management
6. Class schedule management
7. Instructor assignment
8. Student attendance monitoring
9. Grade recording and computation
10. Academic records management
11. Student academic performance reports
12. Student account and profile management

Plus the general requirements: MSSQL integration, Crystal Report, login/authentication, dashboard, CRUD, validation, search and filtering, navigation, functional transactions, summaries/reports, error handling, usable UI, sound schema design.

Explicitly out of scope (do not start these, even if "easy"):

- Online/self-service enrollment portal, payments/assessments, scholarships, library, payroll/HR, ID printing, SMS/email notifications, mobile or web clients, multi-campus support.
- Dashboard charts, dark mode, Excel export beyond Crystal's own export, audit trail beyond `CreatedAt`/`UpdatedAt`/`UpdatedBy` columns.
- Granular permissions beyond three roles (Admin, Instructor, Student).

## 3. Definition of done

Project-level done means: on a freshly restored database, all three roles can log in, a registrar can enroll a student into scheduled sections, an instructor can record attendance and grades, all of it persists after restart, and printable reports render that live data. The Crystal Reports part of the original plan is implemented with `PrintDocument` because SAP Crystal Reports is not installed in this environment; this is documented in `README.md` and §9. Build is clean, no unhandled exceptions on the demo path.

Per-screen done means:

- Visual Studio Designer layout (per `AGENTS.md`); behavior in the code-behind, never in `*.Designer.cs`.
- Data grid with search/filter, empty state ("No students match this filter"), and sortable columns.
- Add/edit/delete (or equivalent action) with input validation before any SQL runs.
- All SQL parameterized, in a repository under `Data/Repositories`, using `using` for connections/commands.
- Friendly `MessageBox` on failure (no stack traces), success feedback that doesn't require a modal for routine saves.
- Consistent typography, colors, spacing, and button order with the rest of the app (shared theme, see §7).
- Dirty-check prompt before discarding unsaved edits.
- Manual test pass in `dotnet run` against real SQL Server data.

## 4. Data model goals (prerequisite)

Nothing else can be built reliably until the schema exists. Deliver as a versioned `Database/schema.sql` plus `Database/seed.sql` (sample programs, subjects, sections, and one account per role).

| Table | Key columns | Notes |
| --- | --- | --- |
| `Users` | `UserId`, `Email` (unique), `PasswordHash`, `PasswordSalt`, `Role`, `IsActive`, `StudentId?`, `InstructorId?` | Replaces the plain-text `StudentInformation` table. Keep a one-time migration note for legacy rows. |
| `Students` | `StudentId`, `StudentNo` (unique), name parts, `BirthDate`, `Gender`, `Address`, `ContactNo`, `Email`, `ProgramId`, `YearLevel`, `Status`, `CreatedAt` | Status: Active/Inactive/Graduated/Dropped. |
| `Programs` | `ProgramId`, `Code` (unique), `Name`, `Description`, `IsActive` | |
| `Subjects` | `SubjectId`, `Code` (unique), `Title`, `Units`, `PrerequisiteSubjectId?`, `IsActive` | Prerequisite is the only self-reference allowed. |
| `Instructors` | `InstructorId`, `EmployeeNo` (unique), name parts, `Email`, `IsActive` | |
| `Terms` | `TermId`, `SchoolYear`, `Semester`, `StartDate`, `EndDate`, `IsActive` | Exactly one active term at a time (enforced in app + filtered index). |
| `Sections` | `SectionId`, `TermId`, `SubjectId`, `InstructorId?`, `SectionCode`, `Room`, `Capacity` | Unique `(TermId, SubjectId, SectionCode)`; instructor nullable = unassigned. |
| `Schedules` | `ScheduleId`, `SectionId`, `DayOfWeek`, `StartTime`, `EndTime` | One row per meeting day. |
| `Enrollments` | `EnrollmentId`, `StudentId`, `TermId`, `Status`, `EnrolledOn`, `EnrolledBy` | Status: Enrolled/Dropped/Voided; unique `(StudentId, TermId)`. |
| `EnrollmentDetails` | `EnrollmentDetailId`, `EnrollmentId`, `SectionId`, `Status` | Unique `(EnrollmentId, SectionId)`; status Enrolled/Dropped. |
| `Attendance` | `AttendanceId`, `EnrollmentDetailId`, `Date`, `Status`, `Remarks` | Status: Present/Absent/Late/Excused; unique `(EnrollmentDetailId, Date)`. |
| `Grades` | `GradeId`, `EnrollmentDetailId` (unique), `Midterm`, `Final`, `FinalRating`, `Remarks`, `EncodedBy`, `EncodedOn` | `FinalRating`/`Remarks` computed in one place, not re-derived per screen. |

Rules to centralize in one class (e.g. `Data/AcademicRules.cs`) rather than scattering: passing threshold (75), grade scale/GPA mapping, max units per term, attendance status set, attendance summary formula.

## 5. Forms / Screens / UI inventory

All 18 planned screens are implemented. File names below are updated to the actual pages; the `Est.` column keeps the original estimates for reference.

| # | Form (path) | Area | Status | Prio | Est. |
| --- | --- | --- | --- | --- | --- |
| 1 | `UI/Auth/LoginForm` | Auth | Done — PBKDF2, lockout, session | P0 | 3 |
| 2 | `UI/Dashboard/DashboardPage` with `UI/Shell/MainForm` | Shell | Done — role-aware shell, live dashboard | P0 | 8 |
| 3 | `UI/Account/ChangePasswordForm` | Auth | Done | P1 | 2 |
| 4 | `UI/Setup/ProgramsPage` | Reference data | Done | P0 | 3 |
| 5 | `UI/Setup/SubjectsPage` | Reference data | Done | P0 | 4 |
| 6 | `UI/Setup/InstructorsPage` | Reference data | Done | P0 | 4 |
| 7 | `UI/Setup/TermsPage` | Reference data | Done — single active term in a transaction | P0 | 3 |
| 8 | `UI/Setup/SectionsPage` | Scheduling | Done | P0 | 5 |
| 9 | `UI/Setup/ScheduleEditorDialog` | Scheduling | Done — overlap and time checks | P0 | 6 |
| 10 | `UI/Students/StudentsPage` | Students | Done | P0 | 6 |
| 11 | `UI/Common/RecordEditorDialog` (student editor) | Students | Done | P0 | 5 |
| 12 | `UI/Records/StudentRecordsPage` + `StudentRecordDialog` | Academic records | Done | P1 | 4 |
| 13 | `UI/Enrollment/EnrollmentsPage` | Enrollment | Done | P0 | 4 |
| 14 | `UI/Enrollment/EnrollmentEntryDialog` | Enrollment | Done — transactional, capacity/unit guards | P0 | 10 |
| 15 | `UI/Attendance/AttendancePage` | Attendance | Done — transactional sheet, live summary | P0 | 6 |
| 16 | `UI/Grades/GradesPage` | Grades | Done — shared formula, submit/reopen lock | P0 | 7 |
| 17 | `UI/Administration/UserAccountsPage` | Accounts | Done — role/link management, last-admin guard | P1 | 5 |
| 18 | `UI/Reports/ReportsPage` | Reports | Done — six reports, `PrintDocument` (no Crystal) | P0 | 4 + 8 |

### Shell and sign-in

**1. LoginForm** (`UI/Auth`)
- Email + password, show-password toggle (exists), Enter key submits, focus starts in email.
- Empty-field and bad-credentials messages distinguish "required" from "invalid" without revealing which field was wrong.
- On success: open the dashboard as the single main window, close login; on failure: clear password, keep email.
- Brute-force friction: after 5 failures, disable the button for 30 seconds (simple, in-memory).
- Session object (`AppSession.Current` with user id, display name, role, linked student/instructor id) populated before the dashboard opens.

**2. DashboardForm** (`UI/Dashboard`) — becomes the app shell
- Header: app name, signed-in name + role, Sign out.
- Left navigation listing only what the role can open; text labels, no icon-only rail; one active-item treatment.
- Content panel hosting child forms (see §7 navigation rules).
- Home content uses real queries, not decorative metrics: counts of active students by program, sections this term without an instructor, students with no enrollment in the active term, grades still unencoded. Present as a short labeled list/table, not a KPI card wall.
- Quick actions: New student, New enrollment, Record attendance (role-permitting).
- Sign out closes the shell and shows a fresh `LoginForm`; app exits when that closes.

**3. ChangePasswordForm** (`UI/Account`)
- Current password, new password, confirm; verify current against the hash, reject short/mismatched input, update hash+salt.
- Reachable from the dashboard header; forces re-login after success.

### Reference data and scheduling

**4. ProgramsForm** — sortable grid (code, name, active), add/edit/delete, deactivate instead of delete when students exist.
**5. SubjectsForm** — subject code/title/units/prerequisite picker; prerequisite cycle check; block deleting subjects referenced by sections.
**6. InstructorsForm** — instructor records, search by name/employee no., active flag; show current section load.
**7. TermsForm** — create/edit terms; exactly one active; activating a term deactivates the previous one in a single transaction.
**8. SectionsForm** — sections for a selected term grouped by subject; capacity, room, assigned instructor; filter to "unassigned" and "full"; open editor.
**9. SectionEditForm** — section header fields plus a schedule grid (day, start, end, room) with add/remove rows; validation blocks end ≤ start and overlapping room/instructor bookings within the same term; enrollment count vs. capacity is shown before saving a capacity reduction.

### Students

**10. StudentsForm** — grid of students with search (student no., name) and filters (program, year level, status); add/edit/delete, open record, open edit; shows enrollment status for the active term.
**11. StudentEditForm** — personal details + program/year/status; duplicate student-number check; optional "create student account" that provisions a `Users` row linked to the student with a generated initial password shown once.
**12. StudentRecordForm** — read-only academic record: enrollments and grades per term, units earned, GPA using the shared grade scale; printable via the report viewer.

### Enrollment

**13. EnrollmentsForm** — enrollments for the active term with search by student; status (Enrolled/Dropped/Voided), units, date; actions: new enrollment, view/edit, drop, void (registrar only).
**14. EnrollmentEntryForm** — the core transaction:
- Pick student (searchable), confirm program/year and current enrollment.
- List open sections for the active term (subject, schedule, instructor, slots left), filtered to the student's program/year and not-yet-taken subjects.
- Add/drop sections in a working list; running total of units; capacity and duplicate checks happen on add, not only on save.
- Prerequisite warning when a prerequisite is not passed; block save unless overridden by an admin with a recorded reason.
- Max-units guard from `AcademicRules`.
- Save writes `Enrollments` + `EnrollmentDetails` in one `SqlTransaction`; any failure rolls back with a clear message.
- Print certificate of enrollment from the saved result (report viewer).

### Attendance and grades

**15. AttendanceForm** — pick section (own sections for instructors) and date; grid of officially enrolled students pre-filled with Present/blank; mark Present/Absent/Late/Excused; save whole sheet in one transaction; per-date summary and term-to-date counts per student; block edits for dates before the term start or in the future.
**16. GradesForm** — pick section, encode midterm and final per enrolled student, live final-rating preview, 0–100 validation, remarks derived from the threshold; save in one transaction; submitted grades become read-only (registrar can reopen); shows class average and pass rate as a plain summary row.

### Accounts and reports

**17. AccountsForm** — user grid (email, role, linked person, active), create/reset password, activate/deactivate, change role; cannot deactivate the last active admin; self-deactivation blocked.
**18. ReportViewerForm** — one host form with a report picker and parameter panel (term, section, student), rendering `.rpt` files from `StudentInformation/Reports/`. Ship four reports: enrollment summary by term, class list per section, attendance summary per section, grade sheet per section; transcript of records is P2. Crystal Reports for Visual Studio must be installed and the runtime architecture (x86/x64) matches the build.

## 6. Delivery phases

All phases below are implemented in the current build. Each phase ended with a build plus the manual checks described in §3.

| Phase | Focus | Deliverables | Exit criteria |
| --- | --- | --- | --- |
| 0 | Foundation | `schema.sql` + `seed.sql`; `Users` table + PBKDF2 hashing; `AppSession`; one SQL client (`Microsoft.Data.SqlClient`) used everywhere; `UI/Common` theme, navigator, validation, error dialog; repository base patterns | App builds; seed script recreates the DB; login works against `Users` with hashed passwords |
| 1 | Shell + auth | Screens 1–2 (and 3 if time), role-aware navigation, sign out, real home counts | Admin/Instructor/Student each sign in and see only their allowed navigation |
| 2 | Reference data | Screens 4–7 | CRUD with search + validation; cannot deactivate an entity still in use |
| 3 | Students + accounts | Screens 10–11 (+12, 17) | Student with provisioned account can sign in and see their own record |
| 4 | Scheduling + enrollment | Screens 8–9, 13–14 | End-to-end enrollment honors capacity, duplicates, prerequisites, max units, and rolls back on failure |
| 5 | Attendance + grades | Screens 15–16 (+12) | Instructor records both for their sections; registrar sees the results in the student record |
| 6 | Reports | Screen 18 + 4 reports | Each report renders live data with parameters and prints |
| 7 | QA + demo | Validation pass, error paths, demo seed data, docs, 10-minute demo script | Demo script passes on a clean database on a machine that did not build it |

Cut line if time runs short: Phases 0–5 plus the enrollment summary and grade sheet reports already satisfy the course scope. Screens 3, 12, 17 and the remaining reports are the first things to drop.

Rough effort: ≈95–110 hours of screen work, plus ≈20–25 hours of foundation/QA — about 40 hours per member for a three-person group. If the group is smaller, drop P1 screens immediately rather than compressing the enrollment transaction.

## 7. Cross-cutting engineering goals

- **One SQL client.** `Microsoft.Data.SqlClient` is the only client in use: repositories, `Data/SqlHelper.cs`, `Data/Database.cs`, and the `App.config` provider name all use it.
- **Security basics.** PBKDF2 hash + per-user salt, constant-time comparison, never log credentials, parameterized SQL only, roles checked before opening a screen and again in repositories that mutate data.
- **Navigation.** One pattern: shell hosts child forms in the content panel, one instance at a time, unsaved-changes guard, back to dashboard consistent across screens. Remove the `Instance` singletons or use them deliberately.
- **Error handling.** Repository methods surface a domain result/message; forms catch and show a friendly dialog, log details to a file under `%LOCALAPPDATA%`. Validation happens before SQL, with DB constraints as the backstop.
- **Search/filter.** Server-side `WHERE` clauses with parameters, no client-side filtering of whole tables except for small reference lists.
- **UI consistency.** Shared font/colors from the login screen (Century Gothic, existing palette) via `UI/Common`; consistent grid styling, 8-point spacing rhythm, labeled inputs, keyboard tab order, no decorative dashboards, no fake statistics, no icon-only navigation (see `docs/.angel/ui-ux/ai-ui-ux-practices-to-avoid-list.md`).
- **Accessibility of forms.** Every action reachable by keyboard; password fields masked by default; error messages name the field and the fix.
- **No secrets in code.** Connection string stays in `App.config` (already true); no hard-coded passwords in SQL scripts beyond documented demo seed accounts.

## 8. IT13 requirement coverage

| Course requirement | Satisfied by |
| --- | --- |
| WinForms + MSSQL | All screens; ADO.NET repositories over `Database.CreateConnection()` |
| SAP Crystal Report | `UI/Reports/ReportsPage` previews/prints live report tables with `System.Drawing.Printing`; Crystal Reports is not installed in this environment (§9). |
| Login and user authentication | Screens 1, 3, 17; `Users` + hashing |
| Dashboard | Screen 2 |
| CRUD where applicable | Screens 4–11, 17 |
| Data validation | Per-screen rules + `AcademicRules` + DB constraints |
| Search and filtering | Screens 8, 10, 13, 16, 17 |
| Navigation | Dashboard shell + navigator (§7) |
| Functional transactions | Enrollment (14), attendance (15), grades (16) — multi-row, transactional |
| Reports and summaries | Screen 18; attendance/grade summaries in 15–16 |
| Error handling | Error dialog + file log + transaction rollback (§7) |
| User-friendly interface | Theme, consistent layouts, empty states, keyboard access |
| Database design and relationships | §4 schema with FKs, unique constraints, indexes on FKs and search columns |

## 9. Risks and open decisions

- **Crystal Reports on modern tooling.** SAP Crystal Reports for Visual Studio must be installed separately, and the runtime bitness must match the build. Verify this in Phase 0 rather than Phase 6; if it cannot be made to work, fall back to a documented decision and a simple `PrintDocument` summary — flag it early, not at defense time.
- **Plain-text legacy accounts.** Decide whether to migrate the existing `StudentInformation` rows (hash on first login) or reseed. Recommend reseed plus a short note in `README.md`.
- **No automated tests.** Compensate with a per-phase manual checklist committed under `docs/` (e.g. `docs/Test-Checklist.md`).
- **Scope creep.** 18 screens is already at the top of a term-sized project; P2 items stay out unless P0/P1 are signed off.
- **Local-only SQL Express.** `.\SQLEXPRESS` and `TrustServerCertificate=True` assumptions are fine for class, but the demo machine needs the same instance name, DB, and seeded data.
