using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    /// <summary>
    /// Read-only queries behind the printable reports. Each method returns a
    /// flat table that the report page can preview and print directly.
    /// </summary>
    internal sealed class ReportRepository
    {
        public DataRow GetTerm(int termId)
        {
            DataTable table = SqlHelper.Query(
                "SELECT TermId, SchoolYear, Semester, StartDate, EndDate, IsActive FROM dbo.Terms WHERE TermId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataTable GetEnrollmentSummary(int termId, int instructorId)
        {
            const string query =
                "SELECT sub.Code AS [Subject code], sub.Title AS Subject, sec.SectionCode AS Section, " +
                "       ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor, " +
                "       (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed WHERE ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled') AS Enrolled, " +
                "       sec.Capacity, sub.Units " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "WHERE sec.TermId = @termId " +
                "  AND (@instructorId = -1 OR sec.InstructorId = @instructorId) " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId));
        }

        public DataTable GetGradeSummary(int termId, int instructorId)
        {
            const string query =
                "SELECT sub.Code AS [Subject code], sec.SectionCode AS Section, " +
                "       ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor, " +
                "       COUNT(g.FinalRating) AS [Ratings encoded], " +
                "       CAST(ISNULL(AVG(g.FinalRating), 0) AS DECIMAL(5,2)) AS [Class average], " +
                "       SUM(CASE WHEN g.FinalRating >= 75 THEN 1 ELSE 0 END) AS Passed, " +
                "       SUM(CASE WHEN g.FinalRating IS NOT NULL AND g.FinalRating < 75 THEN 1 ELSE 0 END) AS Failed " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "LEFT JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE sec.TermId = @termId " +
                "  AND (@instructorId = -1 OR sec.InstructorId = @instructorId) " +
                "GROUP BY sub.Code, sec.SectionCode, i.LastName, i.FirstName " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId));
        }

        public DataTable GetAttendanceSummary(int termId, int instructorId)
        {
            const string query =
                "SELECT sub.Code AS [Subject code], sec.SectionCode AS Section, " +
                "       COUNT(a.AttendanceId) AS Sessions, " +
                "       SUM(CASE WHEN a.Status = N'Present' THEN 1 ELSE 0 END) AS Present, " +
                "       SUM(CASE WHEN a.Status = N'Late' THEN 1 ELSE 0 END) AS Late, " +
                "       SUM(CASE WHEN a.Status = N'Excused' THEN 1 ELSE 0 END) AS Excused, " +
                "       SUM(CASE WHEN a.Status = N'Absent' THEN 1 ELSE 0 END) AS Absent " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "LEFT JOIN dbo.Attendance a ON a.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE sec.TermId = @termId " +
                "  AND (@instructorId = -1 OR sec.InstructorId = @instructorId) " +
                "GROUP BY sub.Code, sec.SectionCode " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId));
        }

        public DataTable GetStudentsWithoutEnrollment(int termId)
        {
            const string query =
                "SELECT s.StudentNo AS [Student no.], " +
                "       s.LastName + N', ' + s.FirstName AS Student, " +
                "       ISNULL(p.Code, N'—') AS Program, " +
                "       CASE WHEN s.YearLevel IS NULL THEN N'—' ELSE N'Year ' + CAST(s.YearLevel AS nvarchar(2)) END AS [Year] " +
                "FROM dbo.Students s " +
                "LEFT JOIN dbo.Programs p ON p.ProgramId = s.ProgramId " +
                "WHERE s.Status = N'Active' " +
                "  AND NOT EXISTS (SELECT 1 FROM dbo.Enrollments e WHERE e.StudentId = s.StudentId " +
                "                  AND e.TermId = @termId AND e.Status = N'Enrolled') " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(query, SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public DataTable GetSectionsWithoutInstructor(int termId)
        {
            const string query =
                "SELECT sub.Code AS [Subject code], sec.SectionCode AS Section, sub.Title AS Subject, " +
                "       ISNULL(sec.Room, N'—') AS Room, " +
                "       ISNULL(STUFF((SELECT N'; ' + sc.DayOfWeek + N' ' + " +
                "           CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
                "           CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
                "           FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
                "           ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule') AS [Schedule] " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "WHERE sec.TermId = @termId AND sec.InstructorId IS NULL " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(query, SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public DataTable GetStudentRecord(int studentId)
        {
            const string query =
                "SELECT N'AY ' + t.SchoolYear + N' · ' + t.Semester AS [Term], " +
                "       sub.Code AS [Subject code], sub.Title AS Subject, sub.Units, " +
                "       g.Midterm, g.Final, g.FinalRating, g.Remarks " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "INNER JOIN dbo.Terms t ON t.TermId = e.TermId " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE e.StudentId = @studentId AND e.Status = N'Enrolled' " +
                "ORDER BY t.StartDate, sub.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId));
        }
    }
}
