using System;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class StudentRepository
    {
        public DataTable GetAll(
            string search,
            int? programId,
            int? yearLevel,
            string status,
            int instructorId = 0,
            int? studentId = null)
        {
            const string query =
                "SELECT s.StudentId AS Id, s.StudentNo, " +
                "       s.LastName + N', ' + s.FirstName + ISNULL(N' ' + s.MiddleName, N'') AS [Student], " +
                "       ISNULL(p.Code, N'—') AS Program, " +
                "       CASE WHEN s.YearLevel IS NULL THEN N'—' ELSE N'Year ' + CAST(s.YearLevel AS nvarchar(2)) END AS [Year level], " +
                "       s.Status, " +
                "       ISNULL((SELECT SUM(sub.Units) " +
                "               FROM dbo.Enrollments e " +
                "               INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "               INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "               INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "               WHERE e.StudentId = s.StudentId AND e.Status = N'Enrolled' " +
                "                 AND e.TermId = (SELECT TOP 1 TermId FROM dbo.Terms WHERE IsActive = 1)), 0) AS [Units this term] " +
                "FROM dbo.Students s " +
                "LEFT JOIN dbo.Programs p ON p.ProgramId = s.ProgramId " +
                "WHERE (@search = N'' OR s.StudentNo LIKE @pattern OR s.FirstName LIKE @pattern " +
                "       OR s.LastName LIKE @pattern OR s.Email LIKE @pattern) " +
                "  AND (@programId = 0 OR s.ProgramId = @programId) " +
                "  AND (@yearLevel = 0 OR s.YearLevel = @yearLevel) " +
                "  AND (@status = N'' OR s.Status = @status) " +
                "  AND (@studentId IS NULL OR s.StudentId = @studentId) " +
                "  AND (@instructorId = 0 OR EXISTS (SELECT 1 FROM dbo.Enrollments e2 " +
                "         INNER JOIN dbo.EnrollmentDetails ed2 ON ed2.EnrollmentId = e2.EnrollmentId AND ed2.Status = N'Enrolled' " +
                "         INNER JOIN dbo.Sections sec2 ON sec2.SectionId = ed2.SectionId " +
                "         WHERE e2.StudentId = s.StudentId AND e2.Status = N'Enrolled' " +
                "           AND sec2.InstructorId = @instructorId)) " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"),
                SqlHelper.Parameter("@programId", SqlDbType.Int, 0, programId ?? 0),
                SqlHelper.Parameter("@yearLevel", SqlDbType.Int, 0, yearLevel ?? 0),
                SqlHelper.Parameter("@status", SqlDbType.NVarChar, 20, status ?? string.Empty),
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, (object)studentId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId));
        }

        public DataTable GetLookups()
        {
            return SqlHelper.Query(
                "SELECT StudentId AS Id, StudentNo + N' — ' + LastName + N', ' + FirstName AS Label, " +
                "       ProgramId, YearLevel " +
                "FROM dbo.Students WHERE Status = N'Active' ORDER BY LastName, FirstName");
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT StudentId, StudentNo, FirstName, MiddleName, LastName, BirthDate, Gender, Address, " +
                "       ContactNo, Email, ProgramId, YearLevel, Status FROM dbo.Students WHERE StudentId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataRow GetProfile(int studentId)
        {
            DataTable table = SqlHelper.Query(
                "SELECT s.StudentId, s.StudentNo, s.FirstName, s.MiddleName, s.LastName, s.BirthDate, s.Gender, " +
                "       s.Address, s.ContactNo, s.Email, s.YearLevel, s.Status, " +
                "       ISNULL(p.Code + N' — ' + p.Name, N'No program') AS Program, " +
                "       ISNULL((SELECT TOP 1 t.TermId FROM dbo.Terms t WHERE t.IsActive = 1), 0) AS ActiveTermId, " +
                "       ISNULL((SELECT TOP 1 N'AY ' + t.SchoolYear + N' · ' + t.Semester FROM dbo.Terms t WHERE t.IsActive = 1), N'No active term') AS ActiveTerm " +
                "FROM dbo.Students s " +
                "LEFT JOIN dbo.Programs p ON p.ProgramId = s.ProgramId " +
                "WHERE s.StudentId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, studentId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataTable GetAcademicRecord(int studentId)
        {
            const string query =
                "SELECT t.TermId, N'AY ' + t.SchoolYear + N' · ' + t.Semester AS [Term], " +
                "       sub.Code AS [Subject code], sub.Title AS [Subject], sub.Units, " +
                "       g.Midterm, g.Final, g.FinalRating, g.Remarks " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "INNER JOIN dbo.Terms t ON t.TermId = e.TermId " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE e.StudentId = @id AND e.Status = N'Enrolled' " +
                "ORDER BY t.StartDate, sub.Code";

            return SqlHelper.Query(query, SqlHelper.Parameter("@id", SqlDbType.Int, 0, studentId));
        }

        public DataTable GetCurrentEnrollment(int studentId, int termId)
        {
            const string query =
                "SELECT ed.EnrollmentDetailId, sec.SectionId, sub.Code AS [Subject code], sub.Title AS [Subject], " +
                "       sub.Units, ISNULL(i.LastName, N'Unassigned') AS Instructor, sec.SectionCode, sec.Room, " +
                "       ISNULL(STUFF((SELECT N', ' + sc.DayOfWeek + N' ' + " +
                "           CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
                "           CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
                "           FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
                "           ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule') AS [Schedule], " +
                "       g.Midterm, g.Final, g.FinalRating, g.Remarks " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE e.StudentId = @id AND e.TermId = @termId AND e.Status = N'Enrolled' " +
                "ORDER BY sub.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public DataTable GetAttendanceSummary(int studentId, int termId)
        {
            const string query =
                "SELECT sub.Code AS [Subject], " +
                "       SUM(CASE WHEN a.Status = N'Present' THEN 1 ELSE 0 END) AS Present, " +
                "       SUM(CASE WHEN a.Status = N'Late' THEN 1 ELSE 0 END) AS Late, " +
                "       SUM(CASE WHEN a.Status = N'Excused' THEN 1 ELSE 0 END) AS Excused, " +
                "       SUM(CASE WHEN a.Status = N'Absent' THEN 1 ELSE 0 END) AS Absent, " +
                "       COUNT(a.AttendanceId) AS [Sessions] " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Attendance a ON a.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE e.StudentId = @id AND e.TermId = @termId AND e.Status = N'Enrolled' " +
                "GROUP BY sub.Code ORDER BY sub.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public void Save(
            int? id,
            string studentNo,
            string firstName,
            string middleName,
            string lastName,
            DateTime? birthDate,
            string gender,
            string address,
            string contactNo,
            string email,
            int? programId,
            int? yearLevel,
            string status)
        {
            SqlParameter[] parameters =
            {
                SqlHelper.Parameter("@studentNo", SqlDbType.NVarChar, 20, studentNo.Trim()),
                SqlHelper.Parameter("@firstName", SqlDbType.NVarChar, 80, firstName.Trim()),
                SqlHelper.Parameter("@middleName", SqlDbType.NVarChar, 80,
                    string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName.Trim()),
                SqlHelper.Parameter("@lastName", SqlDbType.NVarChar, 80, lastName.Trim()),
                SqlHelper.Parameter("@birthDate", SqlDbType.Date, 0, (object)birthDate ?? DBNull.Value),
                SqlHelper.Parameter("@gender", SqlDbType.NVarChar, 10,
                    string.IsNullOrWhiteSpace(gender) ? (object)DBNull.Value : gender),
                SqlHelper.Parameter("@address", SqlDbType.NVarChar, 255,
                    string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address.Trim()),
                SqlHelper.Parameter("@contactNo", SqlDbType.NVarChar, 30,
                    string.IsNullOrWhiteSpace(contactNo) ? (object)DBNull.Value : contactNo.Trim()),
                SqlHelper.Parameter("@email", SqlDbType.NVarChar, 255,
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email.Trim()),
                SqlHelper.Parameter("@programId", SqlDbType.Int, 0, (object)programId ?? DBNull.Value),
                SqlHelper.Parameter("@yearLevel", SqlDbType.Int, 0, (object)yearLevel ?? DBNull.Value),
                SqlHelper.Parameter("@status", SqlDbType.NVarChar, 20, status)
            };

            if (id.HasValue)
            {
                SqlParameter[] update = new SqlParameter[parameters.Length + 1];
                parameters.CopyTo(update, 0);
                update[update.Length - 1] = SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value);

                SqlHelper.Execute(
                    "UPDATE dbo.Students SET StudentNo = @studentNo, FirstName = @firstName, " +
                    "MiddleName = @middleName, LastName = @lastName, BirthDate = @birthDate, Gender = @gender, " +
                    "Address = @address, ContactNo = @contactNo, Email = @email, ProgramId = @programId, " +
                    "YearLevel = @yearLevel, Status = @status WHERE StudentId = @id",
                    update);
                return;
            }

            SqlHelper.Execute(
                "INSERT INTO dbo.Students (StudentNo, FirstName, MiddleName, LastName, BirthDate, Gender, " +
                "Address, ContactNo, Email, ProgramId, YearLevel, Status) " +
                "VALUES (@studentNo, @firstName, @middleName, @lastName, @birthDate, @gender, " +
                "@address, @contactNo, @email, @programId, @yearLevel, @status)",
                parameters);
        }

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT (SELECT COUNT(*) FROM dbo.Enrollments WHERE StudentId = @id) + " +
                "       (SELECT COUNT(*) FROM dbo.Users WHERE StudentId = @id)",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Students WHERE StudentId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id)) > 0;
        }
    }
}
