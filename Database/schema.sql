/*
    Student Information System - database schema
    Target: SQL Server Express (.\SQLEXPRESS), database StudentInformation

    The script is idempotent: it creates missing tables, indexes, and
    constraints without dropping existing data. Run it once against a fresh
    database (or against the legacy StudentInformation database) before
    running seed.sql.

    The legacy dbo.StudentInformation(Email, Password) table from the first
    build is intentionally left in place. New sign-ins use dbo.Users.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Programs
    (
        ProgramId   INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Programs PRIMARY KEY,
        Code        NVARCHAR(20)  NOT NULL,
        Name        NVARCHAR(120) NOT NULL,
        Description NVARCHAR(400) NULL,
        IsActive    BIT NOT NULL CONSTRAINT DF_Programs_IsActive DEFAULT (1),
        CreatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_Programs_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Programs_Code UNIQUE (Code)
    );
END;
GO

IF OBJECT_ID(N'dbo.Subjects', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Subjects
    (
        SubjectId             INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Subjects PRIMARY KEY,
        Code                  NVARCHAR(20)  NOT NULL,
        Title                 NVARCHAR(160) NOT NULL,
        Units                 INT NOT NULL CONSTRAINT DF_Subjects_Units DEFAULT (3),
        PrerequisiteSubjectId INT NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Subjects_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(0) NOT NULL CONSTRAINT DF_Subjects_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Subjects_Code UNIQUE (Code),
        CONSTRAINT FK_Subjects_Prerequisite FOREIGN KEY (PrerequisiteSubjectId)
            REFERENCES dbo.Subjects (SubjectId),
        CONSTRAINT CK_Subjects_Units CHECK (Units BETWEEN 1 AND 12)
    );
END;
GO

IF OBJECT_ID(N'dbo.Instructors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Instructors
    (
        InstructorId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Instructors PRIMARY KEY,
        EmployeeNo   NVARCHAR(20)  NOT NULL,
        FirstName    NVARCHAR(80)  NOT NULL,
        MiddleName   NVARCHAR(80)  NULL,
        LastName     NVARCHAR(80)  NOT NULL,
        Email        NVARCHAR(255) NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_Instructors_IsActive DEFAULT (1),
        CreatedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_Instructors_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Instructors_EmployeeNo UNIQUE (EmployeeNo)
    );
END;
GO

IF OBJECT_ID(N'dbo.Terms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Terms
    (
        TermId     INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Terms PRIMARY KEY,
        SchoolYear NVARCHAR(20) NOT NULL,
        Semester   NVARCHAR(30) NOT NULL,
        StartDate  DATE NOT NULL,
        EndDate    DATE NOT NULL,
        IsActive   BIT NOT NULL CONSTRAINT DF_Terms_IsActive DEFAULT (0),
        CONSTRAINT UQ_Terms_Period UNIQUE (SchoolYear, Semester),
        CONSTRAINT CK_Terms_Dates CHECK (EndDate > StartDate)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Terms_OneActive' AND object_id = OBJECT_ID(N'dbo.Terms'))
BEGIN
    CREATE UNIQUE INDEX UX_Terms_OneActive ON dbo.Terms (IsActive) WHERE IsActive = 1;
END;
GO

IF OBJECT_ID(N'dbo.Sections', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sections
    (
        SectionId    INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Sections PRIMARY KEY,
        TermId       INT NOT NULL,
        SubjectId    INT NOT NULL,
        InstructorId INT NULL,
        SectionCode  NVARCHAR(30) NOT NULL,
        Room         NVARCHAR(30) NULL,
        Capacity     INT NOT NULL CONSTRAINT DF_Sections_Capacity DEFAULT (40),
        CONSTRAINT FK_Sections_Term FOREIGN KEY (TermId) REFERENCES dbo.Terms (TermId),
        CONSTRAINT FK_Sections_Subject FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects (SubjectId),
        CONSTRAINT FK_Sections_Instructor FOREIGN KEY (InstructorId) REFERENCES dbo.Instructors (InstructorId),
        CONSTRAINT UQ_Sections_Code UNIQUE (TermId, SubjectId, SectionCode),
        CONSTRAINT CK_Sections_Capacity CHECK (Capacity BETWEEN 1 AND 200)
    );
END;
GO

IF OBJECT_ID(N'dbo.Schedules', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Schedules
    (
        ScheduleId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Schedules PRIMARY KEY,
        SectionId  INT NOT NULL,
        DayOfWeek  NVARCHAR(10) NOT NULL,
        StartTime  TIME(0) NOT NULL,
        EndTime    TIME(0) NOT NULL,
        Room       NVARCHAR(30) NULL,
        CONSTRAINT FK_Schedules_Section FOREIGN KEY (SectionId)
            REFERENCES dbo.Sections (SectionId) ON DELETE CASCADE,
        CONSTRAINT CK_Schedules_Times CHECK (EndTime > StartTime),
        CONSTRAINT CK_Schedules_Day CHECK (DayOfWeek IN
            (N'Monday', N'Tuesday', N'Wednesday', N'Thursday', N'Friday', N'Saturday', N'Sunday'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Schedules_Section' AND object_id = OBJECT_ID(N'dbo.Schedules'))
BEGIN
    CREATE INDEX IX_Schedules_Section ON dbo.Schedules (SectionId);
END;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId  INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        StudentNo  NVARCHAR(20) NOT NULL,
        FirstName  NVARCHAR(80) NOT NULL,
        MiddleName NVARCHAR(80) NULL,
        LastName   NVARCHAR(80) NOT NULL,
        BirthDate  DATE NULL,
        Gender     NVARCHAR(10) NULL,
        Address    NVARCHAR(255) NULL,
        ContactNo  NVARCHAR(30) NULL,
        Email      NVARCHAR(255) NULL,
        ProgramId  INT NULL,
        YearLevel  INT NULL,
        Status     NVARCHAR(20) NOT NULL CONSTRAINT DF_Students_Status DEFAULT (N'Active'),
        CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Students_StudentNo UNIQUE (StudentNo),
        CONSTRAINT FK_Students_Program FOREIGN KEY (ProgramId) REFERENCES dbo.Programs (ProgramId),
        CONSTRAINT CK_Students_Status CHECK (Status IN (N'Active', N'Inactive', N'Graduated', N'Dropped')),
        CONSTRAINT CK_Students_YearLevel CHECK (YearLevel IS NULL OR YearLevel BETWEEN 1 AND 6)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_Name' AND object_id = OBJECT_ID(N'dbo.Students'))
BEGIN
    CREATE INDEX IX_Students_Name ON dbo.Students (LastName, FirstName);
END;
GO

IF OBJECT_ID(N'dbo.Enrollments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enrollments
    (
        EnrollmentId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Enrollments PRIMARY KEY,
        StudentId    INT NOT NULL,
        TermId       INT NOT NULL,
        Status       NVARCHAR(20) NOT NULL CONSTRAINT DF_Enrollments_Status DEFAULT (N'Enrolled'),
        EnrolledOn   DATETIME2(0) NOT NULL CONSTRAINT DF_Enrollments_EnrolledOn DEFAULT (SYSDATETIME()),
        EnrolledBy   NVARCHAR(120) NULL,
        CONSTRAINT FK_Enrollments_Student FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId),
        CONSTRAINT FK_Enrollments_Term FOREIGN KEY (TermId) REFERENCES dbo.Terms (TermId),
        CONSTRAINT UQ_Enrollments_StudentTerm UNIQUE (StudentId, TermId),
        CONSTRAINT CK_Enrollments_Status CHECK (Status IN (N'Enrolled', N'Dropped', N'Voided'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Enrollments_Term' AND object_id = OBJECT_ID(N'dbo.Enrollments'))
BEGIN
    CREATE INDEX IX_Enrollments_Term ON dbo.Enrollments (TermId);
END;
GO

IF OBJECT_ID(N'dbo.EnrollmentDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnrollmentDetails
    (
        EnrollmentDetailId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_EnrollmentDetails PRIMARY KEY,
        EnrollmentId       INT NOT NULL,
        SectionId          INT NOT NULL,
        Status             NVARCHAR(20) NOT NULL CONSTRAINT DF_EnrollmentDetails_Status DEFAULT (N'Enrolled'),
        CONSTRAINT FK_EnrollmentDetails_Enrollment FOREIGN KEY (EnrollmentId)
            REFERENCES dbo.Enrollments (EnrollmentId) ON DELETE CASCADE,
        CONSTRAINT FK_EnrollmentDetails_Section FOREIGN KEY (SectionId)
            REFERENCES dbo.Sections (SectionId),
        CONSTRAINT UQ_EnrollmentDetails UNIQUE (EnrollmentId, SectionId),
        CONSTRAINT CK_EnrollmentDetails_Status CHECK (Status IN (N'Enrolled', N'Dropped'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_EnrollmentDetails_Section' AND object_id = OBJECT_ID(N'dbo.EnrollmentDetails'))
BEGIN
    CREATE INDEX IX_EnrollmentDetails_Section ON dbo.EnrollmentDetails (SectionId);
END;
GO

IF OBJECT_ID(N'dbo.Attendance', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Attendance
    (
        AttendanceId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Attendance PRIMARY KEY,
        EnrollmentDetailId INT NOT NULL,
        [Date]             DATE NOT NULL,
        Status             NVARCHAR(20) NOT NULL,
        Remarks            NVARCHAR(200) NULL,
        CONSTRAINT FK_Attendance_EnrollmentDetail FOREIGN KEY (EnrollmentDetailId)
            REFERENCES dbo.EnrollmentDetails (EnrollmentDetailId) ON DELETE CASCADE,
        CONSTRAINT UQ_Attendance UNIQUE (EnrollmentDetailId, [Date]),
        CONSTRAINT CK_Attendance_Status CHECK (Status IN (N'Present', N'Absent', N'Late', N'Excused'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Attendance_Date' AND object_id = OBJECT_ID(N'dbo.Attendance'))
BEGIN
    CREATE INDEX IX_Attendance_Date ON dbo.Attendance ([Date]);
END;
GO

IF OBJECT_ID(N'dbo.Grades', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Grades
    (
        GradeId            INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Grades PRIMARY KEY,
        EnrollmentDetailId INT NOT NULL,
        Midterm            DECIMAL(5, 2) NULL,
        Final              DECIMAL(5, 2) NULL,
        FinalRating        DECIMAL(5, 2) NULL,
        Remarks            NVARCHAR(40) NULL,
        EncodedBy          NVARCHAR(120) NULL,
        EncodedOn          DATETIME2(0) NOT NULL CONSTRAINT DF_Grades_EncodedOn DEFAULT (SYSDATETIME()),
        IsSubmitted        BIT NOT NULL CONSTRAINT DF_Grades_IsSubmitted DEFAULT (0),
        CONSTRAINT FK_Grades_EnrollmentDetail FOREIGN KEY (EnrollmentDetailId)
            REFERENCES dbo.EnrollmentDetails (EnrollmentDetailId) ON DELETE CASCADE,
        CONSTRAINT UQ_Grades_EnrollmentDetail UNIQUE (EnrollmentDetailId),
        CONSTRAINT CK_Grades_Midterm CHECK (Midterm IS NULL OR Midterm BETWEEN 0 AND 100),
        CONSTRAINT CK_Grades_Final CHECK (Final IS NULL OR Final BETWEEN 0 AND 100)
    );
END;
GO

IF COL_LENGTH(N'dbo.Grades', N'IsSubmitted') IS NULL
BEGIN
    ALTER TABLE dbo.Grades ADD IsSubmitted BIT NOT NULL
        CONSTRAINT DF_Grades_IsSubmitted DEFAULT (0);
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username     NVARCHAR(80)  NOT NULL,
        Email        NVARCHAR(255) NULL,
        PasswordHash NVARCHAR(400) NOT NULL,
        Role         NVARCHAR(20)  NOT NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        StudentId    INT NULL,
        InstructorId INT NULL,
        CreatedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT FK_Users_Student FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId),
        CONSTRAINT FK_Users_Instructor FOREIGN KEY (InstructorId) REFERENCES dbo.Instructors (InstructorId),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'Administrator', N'Instructor', N'Student'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_Email' AND object_id = OBJECT_ID(N'dbo.Users'))
BEGIN
    CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users (Email) WHERE Email IS NOT NULL;
END;
GO

/*
    Constraint backstop
    -------------------
    The app checks statuses and ranges in C# (Data/AcademicRules.cs); these
    constraints keep the same rules in the database. They carry the names of
    the inline CHECK constraints declared with the tables above, so a current
    database already has them and the name guard skips the block, while a
    database created by an earlier version of this script picks them up here.
    Where the inline rule is stricter (Sections.Capacity is between 1 and 200,
    Terms.EndDate is later than StartDate) the inline rule remains in force.
*/

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Attendance_Status')
BEGIN
    ALTER TABLE dbo.Attendance ADD CONSTRAINT CK_Attendance_Status
        CHECK (Status IN (N'Present', N'Absent', N'Late', N'Excused'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Enrollments_Status')
BEGIN
    ALTER TABLE dbo.Enrollments ADD CONSTRAINT CK_Enrollments_Status
        CHECK (Status IN (N'Enrolled', N'Dropped', N'Voided'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_EnrollmentDetails_Status')
BEGIN
    ALTER TABLE dbo.EnrollmentDetails ADD CONSTRAINT CK_EnrollmentDetails_Status
        CHECK (Status IN (N'Enrolled', N'Dropped'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Grades_Midterm')
BEGIN
    ALTER TABLE dbo.Grades ADD CONSTRAINT CK_Grades_Midterm
        CHECK (Midterm IS NULL OR Midterm BETWEEN 0 AND 100);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Grades_Final')
BEGIN
    ALTER TABLE dbo.Grades ADD CONSTRAINT CK_Grades_Final
        CHECK (Final IS NULL OR Final BETWEEN 0 AND 100);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Grades_FinalRating')
BEGIN
    ALTER TABLE dbo.Grades ADD CONSTRAINT CK_Grades_FinalRating
        CHECK (FinalRating IS NULL OR FinalRating BETWEEN 0 AND 100);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Sections_Capacity')
BEGIN
    ALTER TABLE dbo.Sections ADD CONSTRAINT CK_Sections_Capacity
        CHECK (Capacity >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Terms_Dates')
BEGIN
    ALTER TABLE dbo.Terms ADD CONSTRAINT CK_Terms_Dates
        CHECK (EndDate >= StartDate);
END;
GO
