# Northbridge College — Student Information System front-end prototype

A complete, static front-end prototype for the IT13 Student Information System. It covers the
Registrar, Instructor, and Student experiences with realistic sample records, role-based navigation,
working forms, attendance and grade encoding, and printable report previews.

This is a **front-end prototype only**. It does not connect to SQL Server, does not call a backend,
and does not use Crystal Reports. All records are fictional and stored in the browser.

## Run it

No build step or dependencies are required.

1. Open `index.html` in a modern browser (Edge, Chrome, or Firefox). Opening the file directly
   works because the app uses classic scripts rather than ES modules.
2. Optionally serve the folder locally:

   ```powershell
   # from this folder
   python -m http.server 8080
   # then open http://localhost:8080/
   ```

The entry point is `index.html`. Use the demo buttons on the sign-in card, or the credentials below.

## Demo accounts

| Role | Email | Password |
| --- | --- | --- |
| Administrator / Registrar | `admin@northbridge.edu.ph` | `Admin@2026` |
| Instructor | `r.salazar@northbridge.edu.ph` | `Instructor@2026` |
| Student | `alyssa.santos@student.northbridge.edu.ph` | `Student@2026` |

The demo buttons sign in with these accounts. Password changes are saved in the browser, so after
changing a password use the new one or reset the demo data (link below the sign-in card).

## What each role can do

**Administrator**

- Dashboard with term overview, students without enrollment, unassigned sections, and pending grades.
- Students: search/filter, create, edit, deactivate, and open academic records.
- Academic records: transcript view with term GPA and subject history.
- Programs, Subjects, Instructors, and Academic terms: create, edit, and activate/deactivate.
- Sections and schedules: create/edit sections, assign instructors and rooms, add time slots, validate
  code uniqueness, capacity, and instructor/room conflicts.
- Enrollments: browse enrollment records and open enrollment entry.
- Enrollment entry: build a student's schedule from eligible sections with prerequisite, capacity,
  conflict, and unit-limit checks. Submitted-grade subjects cannot be removed.
- Attendance and Grades: record per-meeting attendance and encode/submit/reopen grades.
- User accounts: create accounts, link student/instructor records, reset passwords, activate/deactivate.
- Reports: Enrollment Summary by Term, Class List per Section, Attendance Summary per Section, and
  Grade Sheet per Section, with parameters, preview, print, and CSV download.
- Change password and sign out.

**Instructor**

- Dashboard limited to the instructor's own sections, today's classes, and pending grade entries.
- My sections and class schedules, restricted to assigned sections.
- Attendance and grade encoding for own sections only; submitted grades become read-only.
- Change password and sign out.

**Student**

- Dashboard with enrolled subjects, today's classes, released grades, and attendance rate.
- My profile, my enrollment, my schedule, my attendance (with per-session detail), my grades, and
  academic records.
- Read-only views of the signed-in student's own records; no self-service enrollment.
- Change password and sign out.

Every page is guarded by role. Opening an admin page while signed in as an instructor or student
redirects to that role's dashboard, and signed-out visitors are returned to the sign-in page.

## Sample data

- Institution: Northbridge College, Office of the Registrar, Quezon City.
- Sample date: Tuesday, December 8, 2026; active term: First Semester, AY 2026–2027.
- Demo student: Alyssa Marie D. Santos, `2025-0117`, BSIT 2nd Year, with five enrolled subjects
  (14 units) and historical records for AY 2025–2026.
- Demo instructor: Ramon L. Salazar, `INS-014`, assigned to `SEC-IT210-A`, `SEC-IT201-A`, and
  `SEC-IT301-A`.
- Data includes programs, subjects and prerequisites, instructors, terms, 27 sections (16 in the active
  term), enrollments, attendance sessions, and grade records.

Data is stored in `localStorage` under `sis.prototype.database.v2`; the session is kept in
`sessionStorage`. Use **Reset demo data** on the sign-in page to restore the seeded records.

## Implementation notes

- HTML5, CSS3, and vanilla JavaScript only. No frameworks, no build tools, no external assets.
- Shared design tokens live in `css/variables.css`; layout, components, and responsive rules are split
  across the remaining CSS files.
- `js/mock-data.js` is the single source of sample records and data helpers.
- `js/navigation.js` renders the role-aware sidebar, header, account menu, and sign-out behavior.
- `js/components.js` provides tables, modals, toasts, inline validation, empty states, and status tags.
- `js/admin.js`, `js/instructor.js`, and `js/student.js` implement each role's pages; shared attendance
  and grade behavior lives in `js/classwork.js`.
- Reports are simulated: the Print action opens the browser print dialog for the preview, and CSV
  download uses a client-side Blob. No Crystal Reports or server export is involved.
- Passwords in the prototype are stored as plain text in the sample data. This is intentional for the
  demo and must not be carried into a production implementation.

## Project structure

```text
StudentInformation-UI/
├── index.html              # Sign-in page (entry point)
├── assets/images/          # Brand mark and favicon
├── css/                    # Tokens, global styles, shell, components, responsive rules
├── js/                     # Mock data, app bootstrap, navigation, components, role modules
└── pages/
    ├── account/            # Change password
    ├── admin/              # Registrar modules and reports
    ├── instructor/         # Instructor modules
    └── student/            # Student modules
```

## Accessibility and responsiveness

- Keyboard-usable forms, visible focus styles, labeled controls, and live status regions.
- Validation messages are text-based, not color-only; statuses pair color with a label.
- Loading, empty, and confirmation states are provided for data operations.
- Layouts adapt to desktop, tablet, and mobile widths; the sidebar becomes an overlay menu on small
  screens, and wide tables scroll horizontally within their panels.
