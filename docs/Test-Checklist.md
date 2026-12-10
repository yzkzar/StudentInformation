# Test Checklist

Manual pass over the demo path, in the order below. Run it on a machine that did not build the app, against a freshly restored database, before the defense. Tick each box; note the build/commit and the date at the bottom.

## 1. Environment

- [ ] SQL Server Express is running on `.\SQLEXPRESS` and the `StudentInformation` database exists.
- [ ] `Database/schema.sql` and then `Database/seed.sql` run without errors (`sqlcmd -S .\SQLEXPRESS -E -C -d StudentInformation -i "Database\schema.sql"`, then `-i "Database\seed.sql"`).
- [ ] Running both scripts a second time still succeeds and adds no duplicate rows.
- [ ] `App.config` points at `.\SQLEXPRESS` / `StudentInformation` with `Integrated Security=True`; the app starts without a connection error.
- [ ] `packages` folder is restored (`dotnet restore` or `nuget restore`) before the build; `dotnet build StudentInformation.slnx` is clean.
- [ ] `dotnet run --project StudentInformation\StudentInformation.csproj` opens the login form.

## 2. Sign-in and lockout

- [ ] Empty username or password shows a required-field message, not a crash.
- [ ] Wrong password keeps the username and clears the password; the message does not reveal which field was wrong.
- [ ] `admin/admin`, `registrar/Admin@2026`, `r.salazar/Instructor@2026`, `alyssa.santos/Student@2026` each sign in.
- [ ] Five failed attempts lock the button for about 30 seconds; the countdown is visible and the button returns.
- [ ] Enter submits the form; the focus starts in the username field.
- [ ] Sign out returns to a fresh login form, not a stale shell.

## 3. Roles and dashboard

- [ ] Administrator sees every menu item; instructor and student see a reduced menu.
- [ ] Dashboard counts match the database for the signed-in role (active students, sections without an instructor, students without enrollment, unencoded grades).
- [ ] Instructor dashboard lists only their own sections and pending grade sheets.
- [ ] Student dashboard lists only their own subjects, units, and attendance.
- [ ] Changing the active term in Terms changes the dashboard and enrollment lists.

## 4. Reference data and scheduling

- [ ] Programs, subjects, instructors: add, edit, search, and deactivate; invalid input is rejected before saving.
- [ ] Subject prerequisite cannot point at itself and is shown on the subject list.
- [ ] Terms: create/edit; activating a term deactivates the previous one and the list shows a single active term.
- [ ] Term with `EndDate` earlier than `StartDate` is rejected.
- [ ] Sections: create/edit with term, subject, instructor, room, capacity; capacity of 0 or a negative number is rejected.
- [ ] Schedule editor rejects `EndTime` at or before `StartTime` and overlapping room/instructor bookings.
- [ ] Section can be saved without an instructor (unassigned) and then shows in the "sections without an instructor" report.

## 5. Students and accounts

- [ ] Student registration validates required fields and rejects a duplicate student number.
- [ ] Student can be edited and shows program, year level, and status in the list.
- [ ] Search by student number and by name returns the expected rows; an unmatched filter shows an empty state, not a blank grid.
- [ ] User accounts: create an account linked to a student or instructor, reset a password, deactivate it.
- [ ] The last active administrator cannot be deactivated, and the signed-in account cannot deactivate itself.

## 6. Enrollment

- [ ] New enrollment saves `Enrollments` + `EnrollmentDetails` together; the list shows the student, term, units, and status.
- [ ] Enrolling a student who already has a row for the term reuses that enrollment instead of creating a duplicate (one row per student per term).
- [ ] A full section is rejected with "No slots left"; slots-left counts drop after a successful save.
- [ ] Adding a second section of a subject already chosen is rejected with "Duplicate subject".
- [ ] A section whose schedule overlaps an already chosen section is rejected with "Schedule conflict".
- [ ] A load over the 24-unit limit is flagged before saving.
- [ ] A section whose prerequisite is not passed is warned before adding.
- [ ] Drop sets the enrollment (and its subject rows) to Dropped, and the section's slots-left count goes back up.
- [ ] A failed save (for example a section filled after it was added) leaves no partial rows and the list reloads unchanged.

## 7. Attendance

- [ ] Instructor sees only their own sections; administrator can pick any section.
- [ ] The sheet lists officially enrolled students for the chosen date.
- [ ] A date before the term start shows "Attendance can only be recorded inside the term dates".
- [ ] A future date is blocked by the date picker or the "future date" message.
- [ ] Saving with a blank status is rejected ("Status required").
- [ ] Saving the sheet persists Present/Absent/Late/Excused per student and the term-to-date summary updates.
- [ ] Re-opening the same section/date shows the saved statuses; a second save overwrites instead of duplicating rows.

## 8. Grades

- [ ] Instructor sees only their own sections; the sheet lists enrolled students.
- [ ] Midterm and final accept 0–100 only; a value outside the range or a non-number is rejected.
- [ ] Final rating preview matches the shared formula and the remarks follow the 75 passing mark.
- [ ] Save keeps the sheet in draft and the class average / pass rate summary is plausible.
- [ ] Submit asks for confirmation, then the sheet becomes read-only for the instructor.
- [ ] Reopen is offered to administrators only, asks for confirmation, and unlocks the sheet.
- [ ] Attempting to type into a submitted sheet changes nothing.

## 9. Student record and reports

- [ ] Student record shows the current enrollment, completed subjects, weighted average, and units earned for a seeded student.
- [ ] Record for Alyssa Santos (`2025-0117`, `alyssa.santos`) matches the seed: five sections in 2026-2027 (IT101-A, IT201-A, IT210-A, IT301-A, GE101-A), 15 units, and the encoded grades.
- [ ] Every report in the picker previews with live data and prints to PDF or the default printer.
- [ ] Enrollment summary, grade summary, attendance summary, students without enrollment, sections without an instructor, and the individual student record each render without an error.
- [ ] A report with no matching rows shows an empty result instead of throwing.

## 10. Error handling

- [ ] Stopping SQL Server (or pointing `App.config` at a bad instance) gives a friendly data-access message, not a stack trace.
- [ ] Validation errors name the field and the fix.
- [ ] Database errors while saving do not close the form or lose the entered values.
- [ ] Closing the app and reopening shows the saved data (nothing is only in memory).

## 11. Regression checks

- [ ] High-DPI display (125% and 150% scaling): grids, toolbars, and dialogs stay readable, no clipped labels or overlapping buttons.
- [ ] `alyssa.santos` sees only her own record, enrollment, and grades; records and administration screens are not reachable.
- [ ] `r.salazar` sees only their own sections in attendance, grades, and reports; another instructor's section is not listed.
- [ ] Unsaved edits: cancel or close an editor after typing, then reopen it — it shows the stored values. There is no discard prompt yet, so confirm nothing was written and note it as a known gap rather than a defect.
- [ ] Window resize and maximize keep the layout usable on the demo laptop resolution.

---

Build/commit: ____________________  Date: ____________  Tester: ____________________
