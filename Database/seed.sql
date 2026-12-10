/*
    Student Information System - demonstration data
    Run after schema.sql. Safe to run repeatedly: each block is skipped when
    the target table already contains rows.

    Demo accounts (passwords are PBKDF2-hashed, never stored in plain text):
      admin      / admin             Administrator (kept from the first build)
      registrar  / Admin@2026        Administrator
      r.salazar  / Instructor@2026   Instructor (Ramon L. Salazar)
      alyssa.santos / Student@2026   Student (Alyssa Marie D. Santos)

    You can sign in with the username or the e-mail address.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Programs)
BEGIN
    SET IDENTITY_INSERT dbo.Programs ON;
    INSERT INTO dbo.Programs (ProgramId, Code, Name, Description, IsActive) VALUES
        (1, N'BSIT', N'Bachelor of Science in Information Technology', N'Software development, networking, and systems administration.', 1),
        (2, N'BSCS', N'Bachelor of Science in Computer Science', N'Algorithms, theory of computation, and software engineering.', 1),
        (3, N'BSIS', N'Bachelor of Science in Information Systems', N'Business process analysis and information systems design.', 1);
    SET IDENTITY_INSERT dbo.Programs OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Subjects)
BEGIN
    SET IDENTITY_INSERT dbo.Subjects ON;
    INSERT INTO dbo.Subjects (SubjectId, Code, Title, Units, PrerequisiteSubjectId, IsActive) VALUES
        (1,  N'IT101',   N'Introduction to Computing',             3, NULL, 1),
        (2,  N'IT102',   N'Computer Programming 1',                3, NULL, 1),
        (3,  N'IT201',   N'Data Structures and Algorithms',        3, 2,    1),
        (4,  N'IT210',   N'Web Systems and Technologies',          3, 2,    1),
        (5,  N'IT301',   N'Database Management Systems',           3, 3,    1),
        (6,  N'IT302',   N'Capstone Project',                      3, 5,    1),
        (7,  N'CS101',   N'Introduction to Computer Science',      3, NULL, 1),
        (8,  N'CS201',   N'Discrete Structures',                   3, 7,    1),
        (9,  N'IS101',   N'Foundations of Information Systems',    3, NULL, 1),
        (10, N'GE101',   N'Understanding the Self',                3, NULL, 1),
        (11, N'GE102',   N'Purposive Communication',               3, NULL, 1),
        (12, N'MATH101', N'College Algebra',                       3, NULL, 1);
    SET IDENTITY_INSERT dbo.Subjects OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Instructors)
BEGIN
    SET IDENTITY_INSERT dbo.Instructors ON;
    INSERT INTO dbo.Instructors (InstructorId, EmployeeNo, FirstName, MiddleName, LastName, Email, IsActive) VALUES
        (1, N'INS-014', N'Ramon',    N'L.',    N'Salazar',   N'r.salazar@northbridge.edu.ph', 1),
        (2, N'INS-021', N'Maria Elena', N'C.', N'Cruz',      N'm.cruz@northbridge.edu.ph',    1),
        (3, N'INS-033', N'Joel',     N'M.',    N'Marquez',   N'j.marquez@northbridge.edu.ph', 1),
        (4, N'INS-040', N'Aileen',   N'S.',    N'Fernandez', N'a.fernandez@northbridge.edu.ph', 1);
    SET IDENTITY_INSERT dbo.Instructors OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Terms)
BEGIN
    SET IDENTITY_INSERT dbo.Terms ON;
    INSERT INTO dbo.Terms (TermId, SchoolYear, Semester, StartDate, EndDate, IsActive) VALUES
        (1, N'2025-2026', N'First Semester',  '2025-08-04', '2025-12-12', 0),
        (2, N'2026-2027', N'First Semester',  '2026-08-03', '2026-12-11', 1),
        (3, N'2026-2027', N'Second Semester', '2027-01-11', '2027-05-21', 0);
    SET IDENTITY_INSERT dbo.Terms OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    SET IDENTITY_INSERT dbo.Students ON;
    INSERT INTO dbo.Students
        (StudentId, StudentNo, FirstName, MiddleName, LastName, BirthDate, Gender, Address, ContactNo, Email, ProgramId, YearLevel, Status) VALUES
        (1, N'2025-0117', N'Alyssa Marie', N'D.', N'Santos',   '2006-02-14', N'Female', N'12 Mabini Street, Quezon City',      N'0917-555-0117', N'alyssa.santos@student.northbridge.edu.ph', 1, 2, N'Active'),
        (2, N'2025-0032', N'Rafael Antonio', N'D.', N'Pascual', '2005-11-03', N'Male',   N'88 Rizal Avenue, Quezon City',       N'0917-555-0032', N'rafael.pascual@student.northbridge.edu.ph', 1, 2, N'Active'),
        (3, N'2026-0045', N'Maria Clara', N'L.', N'Bautista',  '2007-06-21', N'Female', N'5 Bonifacio Street, Caloocan City',  N'0917-555-0045', N'maria.bautista@student.northbridge.edu.ph', 2, 1, N'Active'),
        (4, N'2024-0091', N'John Paolo', N'R.', N'Reyes',      '2004-09-30', N'Male',   N'31 Katipunan Road, Marikina City',   N'0917-555-0091', N'john.reyes@student.northbridge.edu.ph',     3, 3, N'Active'),
        (5, N'2026-0058', N'Angela Marie', N'P.', N'Lim',     '2007-01-19', N'Female', N'19 Aurora Boulevard, Pasig City',    N'0917-555-0058', N'angela.lim@student.northbridge.edu.ph',     1, 1, N'Active'),
        (6, N'2023-0074', N'Mark Joseph', N'T.', N'Tan',      '2003-04-08', N'Male',   N'7 Shaw Boulevard, Mandaluyong City', N'0917-555-0074', N'mark.tan@student.northbridge.edu.ph',       2, 4, N'Inactive');
    SET IDENTITY_INSERT dbo.Students OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Sections)
BEGIN
    SET IDENTITY_INSERT dbo.Sections ON;
    INSERT INTO dbo.Sections (SectionId, TermId, SubjectId, InstructorId, SectionCode, Room, Capacity) VALUES
        (1,  2, 1,  1,    N'IT101-A',   N'Room 201',  40),
        (2,  2, 2,  2,    N'IT102-A',   N'Lab 1',     35),
        (3,  2, 3,  1,    N'IT201-A',   N'Room 205',  30),
        (4,  2, 4,  3,    N'IT210-A',   N'Lab 3',     30),
        (5,  2, 5,  2,    N'IT301-A',   N'Lab 2',     30),
        (6,  2, 10, 4,    N'GE101-A',   N'Room 101',  45),
        (7,  2, 11, 4,    N'GE102-A',   N'Room 102',  45),
        (8,  2, 7,  3,    N'CS101-A',   N'Room 203',  35),
        (9,  2, 8,  2,    N'CS201-A',   N'Room 204',  30),
        (10, 2, 9,  NULL, N'IS101-A',   N'Room 206',  30),
        (11, 2, 12, NULL, N'MATH101-A', N'Room 207',  40),
        (12, 2, 6,  1,    N'IT302-A',   N'Room 208',  20),
        (13, 1, 1,  1,    N'IT101-A',   N'Room 201',  40),
        (14, 1, 2,  2,    N'IT102-A',   N'Lab 1',     35),
        (15, 1, 10, 4,    N'GE101-A',   N'Room 101',  45),
        (16, 1, 12, 3,    N'MATH101-A', N'Room 207',  40);
    SET IDENTITY_INSERT dbo.Sections OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Schedules)
BEGIN
    SET IDENTITY_INSERT dbo.Schedules ON;
    INSERT INTO dbo.Schedules (ScheduleId, SectionId, DayOfWeek, StartTime, EndTime, Room) VALUES
        (1,  1,  N'Monday',    '08:00', '09:30', N'Room 201'),
        (2,  1,  N'Wednesday', '08:00', '09:30', N'Room 201'),
        (3,  2,  N'Tuesday',   '10:00', '11:30', N'Lab 1'),
        (4,  2,  N'Thursday',  '10:00', '11:30', N'Lab 1'),
        (5,  3,  N'Friday',    '13:00', '16:00', N'Room 205'),
        (6,  4,  N'Tuesday',   '10:00', '11:30', N'Lab 3'),
        (7,  5,  N'Monday',    '13:00', '14:30', N'Lab 2'),
        (8,  5,  N'Wednesday', '13:00', '14:30', N'Lab 2'),
        (9,  6,  N'Tuesday',   '08:00', '09:30', N'Room 101'),
        (10, 6,  N'Thursday',  '08:00', '09:30', N'Room 101'),
        (11, 7,  N'Monday',    '09:30', '11:00', N'Room 102'),
        (12, 7,  N'Wednesday', '09:30', '11:00', N'Room 102'),
        (13, 8,  N'Monday',    '10:00', '11:30', N'Room 203'),
        (14, 8,  N'Wednesday', '10:00', '11:30', N'Room 203'),
        (15, 9,  N'Friday',    '08:00', '11:00', N'Room 204'),
        (16, 10, N'Tuesday',   '13:00', '14:30', N'Room 206'),
        (17, 10, N'Thursday',  '13:00', '14:30', N'Room 206'),
        (18, 11, N'Monday',    '14:30', '16:00', N'Room 207'),
        (19, 11, N'Wednesday', '14:30', '16:00', N'Room 207'),
        (20, 12, N'Friday',    '13:00', '16:00', N'Room 208'),
        (21, 13, N'Monday',    '08:00', '09:30', N'Room 201'),
        (22, 13, N'Wednesday', '08:00', '09:30', N'Room 201'),
        (23, 14, N'Tuesday',   '10:00', '11:30', N'Lab 1'),
        (24, 14, N'Thursday',  '10:00', '11:30', N'Lab 1'),
        (25, 15, N'Tuesday',   '08:00', '09:30', N'Room 101'),
        (26, 15, N'Thursday',  '08:00', '09:30', N'Room 101'),
        (27, 16, N'Monday',    '14:30', '16:00', N'Room 207'),
        (28, 16, N'Wednesday', '14:30', '16:00', N'Room 207');
    SET IDENTITY_INSERT dbo.Schedules OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Enrollments)
BEGIN
    SET IDENTITY_INSERT dbo.Enrollments ON;
    INSERT INTO dbo.Enrollments (EnrollmentId, StudentId, TermId, Status, EnrolledOn, EnrolledBy) VALUES
        (1, 1, 2, N'Enrolled', '2026-07-28 09:15:00', N'registrar'),
        (2, 2, 2, N'Enrolled', '2026-07-28 09:40:00', N'registrar'),
        (3, 4, 2, N'Enrolled', '2026-07-29 10:05:00', N'registrar'),
        (4, 1, 1, N'Enrolled', '2025-07-21 08:30:00', N'registrar'),
        (5, 2, 1, N'Enrolled', '2025-07-21 08:45:00', N'registrar');
    SET IDENTITY_INSERT dbo.Enrollments OFF;

    SET IDENTITY_INSERT dbo.EnrollmentDetails ON;
    INSERT INTO dbo.EnrollmentDetails (EnrollmentDetailId, EnrollmentId, SectionId, Status) VALUES
        (1,  1, 1,  N'Enrolled'),
        (2,  1, 3,  N'Enrolled'),
        (3,  1, 4,  N'Enrolled'),
        (4,  1, 5,  N'Enrolled'),
        (5,  1, 6,  N'Enrolled'),
        (6,  2, 2,  N'Enrolled'),
        (7,  2, 6,  N'Enrolled'),
        (8,  2, 7,  N'Enrolled'),
        (9,  3, 5,  N'Enrolled'),
        (10, 3, 7,  N'Enrolled'),
        (11, 3, 10, N'Enrolled'),
        (12, 4, 13, N'Enrolled'),
        (13, 4, 15, N'Enrolled'),
        (14, 4, 16, N'Enrolled'),
        (15, 5, 13, N'Enrolled'),
        (16, 5, 14, N'Enrolled'),
        (17, 5, 16, N'Enrolled');
    SET IDENTITY_INSERT dbo.EnrollmentDetails OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Attendance)
BEGIN
    SET IDENTITY_INSERT dbo.Attendance ON;
    INSERT INTO dbo.Attendance (AttendanceId, EnrollmentDetailId, [Date], Status, Remarks) VALUES
        (1, 12, '2025-08-04', N'Present', NULL),
        (2, 12, '2025-08-06', N'Present', NULL),
        (3, 12, '2025-08-11', N'Late',    N'Arrived after the first 15 minutes.'),
        (4, 12, '2025-08-13', N'Absent',  NULL),
        (5, 13, '2025-08-05', N'Present', NULL),
        (6, 13, '2025-08-07', N'Present', NULL),
        (7, 15, '2025-08-04', N'Present', NULL),
        (8, 15, '2025-08-06', N'Absent',  N'No excuse letter submitted.'),
        (9, 1,  '2026-12-07', N'Present', NULL),
        (10, 1, '2026-12-09', N'Present', NULL),
        (11, 5, '2026-12-08', N'Present', NULL),
        (12, 7, '2026-12-08', N'Late',    N'Traffic along Aurora Boulevard.'),
        (13, 6, '2026-12-08', N'Present', NULL),
        (14, 9, '2026-12-07', N'Present', NULL);
    SET IDENTITY_INSERT dbo.Attendance OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Grades)
BEGIN
    INSERT INTO dbo.Grades (EnrollmentDetailId, Midterm, Final, FinalRating, Remarks, EncodedBy, EncodedOn, IsSubmitted) VALUES
        (1,  90.00, NULL,  NULL,  NULL,     N'r.salazar', '2026-12-09 10:00:00', 0),
        (2,  86.00, 89.00, 87.50, N'Passed', N'r.salazar', '2026-12-09 10:05:00', 1),
        (3,  88.00, NULL,  NULL,  NULL,     N'r.salazar', '2026-12-09 10:10:00', 0),
        (4,  84.00, 90.00, 87.00, N'Passed', N'm.cruz',    '2026-12-09 10:15:00', 1),
        (5,  91.00, 93.00, 92.00, N'Passed', N'a.fernandez', '2026-12-09 10:20:00', 1),
        (6,  79.00, NULL,  NULL,  NULL,     N'm.cruz',    '2026-12-09 10:25:00', 0),
        (9,  83.00, 86.00, 84.50, N'Passed', N'm.cruz',    '2026-12-09 10:30:00', 1),
        (12, 88.00, 91.00, 89.50, N'Passed', N'r.salazar', '2025-12-10 09:00:00', 1),
        (13, 92.00, 94.00, 93.00, N'Passed', N'a.fernandez', '2025-12-10 09:05:00', 1),
        (14, 85.00, 87.00, 86.00, N'Passed', N'j.marquez', '2025-12-10 09:10:00', 1),
        (15, 78.00, 82.00, 80.00, N'Passed', N'r.salazar', '2025-12-10 09:15:00', 1),
        (16, 74.00, 79.00, 76.50, N'Passed', N'm.cruz',    '2025-12-10 09:20:00', 1),
        (17, 70.00, 68.00, 69.00, N'Failed', N'j.marquez', '2025-12-10 09:25:00', 1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    SET IDENTITY_INSERT dbo.Users ON;
    INSERT INTO dbo.Users (UserId, Username, Email, PasswordHash, Role, IsActive, StudentId, InstructorId) VALUES
        (1, N'admin', N'admin@northbridge.edu.ph', N'100000.VcYacFjLpOpVJ4nq8lSXDg==.dxRv1xW5oL0psTUEu0ABE5jkisL4nY4w4NKRmz/fiwU=', N'Administrator', 1, NULL, NULL),
        (2, N'registrar', N'registrar@northbridge.edu.ph', N'100000.dB4iodb43FO3aOKYYhf68w==.9FAaB+fxcffSpQ2ZrdJGCWTPMHp2neBpPkyYUcA37aM=', N'Administrator', 1, NULL, NULL),
        (3, N'r.salazar', N'r.salazar@northbridge.edu.ph', N'100000.gDnKBVkhJhgMB1Y1Vu/DVw==.7HHIbqHkbT6F0xrw8nGa1vDjCJo8h12wrSDQavb1SUE=', N'Instructor', 1, NULL, 1),
        (4, N'alyssa.santos', N'alyssa.santos@student.northbridge.edu.ph', N'100000.inbtkr2bozzRXXkyS8lI2w==.C3kl2g3U7O4+qyCxtV3VbHqhaTHLFq1c4rVTlDtkFdc=', N'Student', 1, 1, NULL),
        (5, N'm.cruz', N'm.cruz@northbridge.edu.ph', N'100000.gDnKBVkhJhgMB1Y1Vu/DVw==.7HHIbqHkbT6F0xrw8nGa1vDjCJo8h12wrSDQavb1SUE=', N'Instructor', 1, NULL, 2);
    SET IDENTITY_INSERT dbo.Users OFF;
END;
GO
