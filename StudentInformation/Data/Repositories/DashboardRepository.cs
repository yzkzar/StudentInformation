using System;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class DashboardRepository
    {
        public int GetActiveTermId()
        {
            return SqlHelper.AsInt(
                SqlHelper.Scalar("SELECT TOP 1 TermId FROM dbo.Terms WHERE IsActive = 1"));
        }

        public string GetActiveTermLabel()
        {
            DataTable table = SqlHelper.Query(
                "SELECT TOP 1 N'AY ' + SchoolYear + N' · ' + Semester AS Label FROM dbo.Terms WHERE IsActive = 1");

            return table.Rows.Count == 0 ? "No active term" : SqlHelper.AsString(table.Rows[0]["Label"]);
        }

        public DataRow GetAdministratorSummary(int termId)
        {
            const string query =
                "SELECT " +
                "  (SELECT COUNT(*) FROM dbo.Students WHERE Status = N'Active') AS [Active students], " +
                "  (SELECT COUNT(*) FROM dbo.Students s WHERE s.Status = N'Active' " +
                "     AND NOT EXISTS (SELECT 1 FROM dbo.Enrollments e WHERE e.StudentId = s.StudentId " +
                "                     AND e.TermId = @termId AND e.Status = N'Enrolled')) AS [Without enrollment], " +
                "  (SELECT COUNT(*) FROM dbo.Sections sec WHERE sec.TermId = @termId AND sec.InstructorId IS NULL) AS [Without instructor], " +
                "  (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed " +
                "     INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId AND e.Status = N'Enrolled' " +
                "     INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "     LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "     WHERE sec.TermId = @termId AND ed.Status = N'Enrolled' " +
                "       AND (g.GradeId IS NULL OR g.FinalRating IS NULL)) AS [Grades pending]";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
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
                "SELECT sub.Code + N' · ' + sec.SectionCode AS Section, " +
                "       ISNULL(sub.Title, N'') AS Subject, " +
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

        public DataTable GetPendingGradeSections(int termId, int? instructorId)
        {
            const string query =
                "SELECT sub.Code + N' · ' + sec.SectionCode AS Section, " +
                "       COUNT(ed.EnrollmentDetailId) AS [Students awaiting grades], " +
                "       ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE sec.TermId = @termId AND (g.GradeId IS NULL OR g.FinalRating IS NULL) " +
                "  AND (@instructorId = 0 OR sec.InstructorId = @instructorId) " +
                "GROUP BY sub.Code, sec.SectionCode, i.LastName, i.FirstName " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId ?? 0));
        }

        public DataRow GetInstructorSummary(int instructorId, int termId)
        {
            const string query =
                "SELECT " +
                "  (SELECT COUNT(*) FROM dbo.Sections WHERE InstructorId = @instructorId AND TermId = @termId) AS [My sections], " +
                "  (SELECT COUNT(DISTINCT e.StudentId) FROM dbo.Sections sec " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "     INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId AND e.Status = N'Enrolled' " +
                "     WHERE sec.InstructorId = @instructorId AND sec.TermId = @termId) AS [My students], " +
                "  (SELECT COUNT(ed.EnrollmentDetailId) FROM dbo.Sections sec " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "     LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "     WHERE sec.InstructorId = @instructorId AND sec.TermId = @termId " +
                "       AND (g.GradeId IS NULL OR g.FinalRating IS NULL)) AS [Grades pending], " +
                "  (SELECT COUNT(g.GradeId) FROM dbo.Sections sec " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled' " +
                "     INNER JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "     WHERE sec.InstructorId = @instructorId AND sec.TermId = @termId " +
                "       AND g.FinalRating IS NOT NULL) AS [Ratings encoded]";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataTable GetInstructorSections(int instructorId, int termId)
        {
            const string query =
                "SELECT sub.Code + N' · ' + sec.SectionCode AS Section, sub.Title AS Subject, " +
                "       ISNULL(sec.Room, N'—') AS Room, " +
                "       ISNULL(STUFF((SELECT N'; ' + sc.DayOfWeek + N' ' + " +
                "           CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
                "           CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
                "           FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
                "           ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule') AS [Schedule], " +
                "       (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed WHERE ed.SectionId = sec.SectionId AND ed.Status = N'Enrolled') AS [Students] " +
                "FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "WHERE sec.InstructorId = @instructorId AND sec.TermId = @termId " +
                "ORDER BY sub.Code, sec.SectionCode";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, instructorId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));
        }

        public DataRow GetStudentSummary(int studentId, int termId)
        {
            const string query =
                "SELECT " +
                "  (SELECT COUNT(*) FROM dbo.Enrollments e " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "     WHERE e.StudentId = @studentId AND e.TermId = @termId AND e.Status = N'Enrolled') AS [Subjects], " +
                "  ISNULL((SELECT SUM(sub.Units) FROM dbo.Enrollments e " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "     INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "     INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "     WHERE e.StudentId = @studentId AND e.TermId = @termId AND e.Status = N'Enrolled'), 0) AS [Units], " +
                "  (SELECT COUNT(*) FROM dbo.Grades g " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "     INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId " +
                "     WHERE e.StudentId = @studentId AND e.TermId = @termId AND g.FinalRating IS NOT NULL) AS [Grades released], " +
                "  (SELECT COUNT(a.AttendanceId) FROM dbo.Attendance a " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = a.EnrollmentDetailId " +
                "     INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId " +
                "     WHERE e.StudentId = @studentId AND e.TermId = @termId) AS [Sessions], " +
                "  (SELECT COUNT(a.AttendanceId) FROM dbo.Attendance a " +
                "     INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = a.EnrollmentDetailId " +
                "     INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId " +
                "     WHERE e.StudentId = @studentId AND e.TermId = @termId " +
                "       AND a.Status IN (N'Present', N'Late', N'Excused')) AS [Attended]";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }
    }
}
