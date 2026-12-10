using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class AttendanceRepository
    {
        public DataTable GetSheet(int sectionId, DateTime date)
        {
            const string query =
                "SELECT ed.EnrollmentDetailId, s.StudentNo, " +
                "       s.LastName + N', ' + s.FirstName AS [Student], " +
                "       ISNULL(a.Status, N'Present') AS Status, ISNULL(a.Remarks, N'') AS Remarks " +
                "FROM dbo.EnrollmentDetails ed " +
                "INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId AND e.Status = N'Enrolled' " +
                "INNER JOIN dbo.Students s ON s.StudentId = e.StudentId " +
                "LEFT JOIN dbo.Attendance a ON a.EnrollmentDetailId = ed.EnrollmentDetailId AND a.[Date] = @date " +
                "WHERE ed.SectionId = @sectionId AND ed.Status = N'Enrolled' " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId),
                SqlHelper.Parameter("@date", SqlDbType.Date, 0, date.Date));
        }

        public void SaveSheet(int sectionId, DateTime date, IList<AttendanceEntry> entries)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (AttendanceEntry entry in entries)
                        {
                            object exists = SqlHelper.Query(
                                connection,
                                transaction,
                                "SELECT COUNT(*) FROM dbo.Attendance WHERE EnrollmentDetailId = @id AND [Date] = @date",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId),
                                SqlHelper.Parameter("@date", SqlDbType.Date, 0, date.Date)).Rows[0][0];

                            if (SqlHelper.AsInt(exists) > 0)
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "UPDATE dbo.Attendance SET Status = @status, Remarks = @remarks " +
                                    "WHERE EnrollmentDetailId = @id AND [Date] = @date",
                                    SqlHelper.Parameter("@status", SqlDbType.NVarChar, 20, entry.Status),
                                    SqlHelper.Parameter("@remarks", SqlDbType.NVarChar, 200,
                                        string.IsNullOrWhiteSpace(entry.Remarks) ? (object)DBNull.Value : entry.Remarks.Trim()),
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId),
                                    SqlHelper.Parameter("@date", SqlDbType.Date, 0, date.Date));
                            }
                            else
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "INSERT INTO dbo.Attendance (EnrollmentDetailId, [Date], Status, Remarks) " +
                                    "VALUES (@id, @date, @status, @remarks)",
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId),
                                    SqlHelper.Parameter("@date", SqlDbType.Date, 0, date.Date),
                                    SqlHelper.Parameter("@status", SqlDbType.NVarChar, 20, entry.Status),
                                    SqlHelper.Parameter("@remarks", SqlDbType.NVarChar, 200,
                                        string.IsNullOrWhiteSpace(entry.Remarks) ? (object)DBNull.Value : entry.Remarks.Trim()));
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GetSummary(int sectionId)
        {
            const string query =
                "SELECT s.StudentNo, s.LastName + N', ' + s.FirstName AS [Student], " +
                "       SUM(CASE WHEN a.Status = N'Present' THEN 1 ELSE 0 END) AS Present, " +
                "       SUM(CASE WHEN a.Status = N'Late' THEN 1 ELSE 0 END) AS Late, " +
                "       SUM(CASE WHEN a.Status = N'Excused' THEN 1 ELSE 0 END) AS Excused, " +
                "       SUM(CASE WHEN a.Status = N'Absent' THEN 1 ELSE 0 END) AS Absent, " +
                "       COUNT(a.AttendanceId) AS [Sessions recorded] " +
                "FROM dbo.EnrollmentDetails ed " +
                "INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId " +
                "INNER JOIN dbo.Students s ON s.StudentId = e.StudentId " +
                "LEFT JOIN dbo.Attendance a ON a.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId AND ed.Status = N'Enrolled' " +
                "GROUP BY s.StudentNo, s.LastName, s.FirstName " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(query, SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public DataRow GetStudentRate(int studentId, int termId)
        {
            const string query =
                "SELECT COUNT(a.AttendanceId) AS Sessions, " +
                "       SUM(CASE WHEN a.Status IN (N'Present', N'Late', N'Excused') THEN 1 ELSE 0 END) AS Attended " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled' " +
                "INNER JOIN dbo.Attendance a ON a.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE e.StudentId = @studentId AND e.TermId = @termId AND e.Status = N'Enrolled'";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }
    }
}
