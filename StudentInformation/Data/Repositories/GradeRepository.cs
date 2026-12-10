using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class GradeRepository
    {
        public DataTable GetSheet(int sectionId)
        {
            const string query =
                "SELECT ed.EnrollmentDetailId, s.StudentNo, s.LastName + N', ' + s.FirstName AS [Student], " +
                "       g.Midterm, g.Final, g.FinalRating, g.Remarks, " +
                "       ISNULL(g.EncodedBy, N'') AS EncodedBy, g.EncodedOn, " +
                "       ISNULL(g.IsSubmitted, 0) AS IsSubmitted " +
                "FROM dbo.EnrollmentDetails ed " +
                "INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId AND e.Status = N'Enrolled' " +
                "INNER JOIN dbo.Students s ON s.StudentId = e.StudentId " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId AND ed.Status = N'Enrolled' " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(query, SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public bool IsLocked(int sectionId)
        {
            const string query =
                "SELECT COUNT(*) FROM dbo.Grades g " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId AND g.IsSubmitted = 1";

            object value = SqlHelper.Scalar(
                query,
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

            return SqlHelper.AsInt(value) > 0;
        }

        public void SaveSheet(int sectionId, IList<GradeEntry> entries, string encodedBy)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (GradeEntry entry in entries)
                        {
                            if (entry.Midterm.HasValue && (entry.Midterm.Value < 0m || entry.Midterm.Value > 100m))
                            {
                                throw new ArgumentException("Midterm ratings must be between 0 and 100.");
                            }

                            if (entry.Final.HasValue && (entry.Final.Value < 0m || entry.Final.Value > 100m))
                            {
                                throw new ArgumentException("Final ratings must be between 0 and 100.");
                            }

                            decimal? rating = AcademicRules.ComputeFinalRating(entry.Midterm, entry.Final);
                            string remarks = AcademicRules.GradeRemarks(rating);

                            object exists = SqlHelper.Query(
                                connection,
                                transaction,
                                "SELECT COUNT(*) FROM dbo.Grades WHERE EnrollmentDetailId = @id",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId)).Rows[0][0];

                            if (SqlHelper.AsInt(exists) > 0)
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "UPDATE dbo.Grades SET Midterm = @midterm, Final = @final, FinalRating = @rating, " +
                                    "Remarks = @remarks, EncodedBy = @encodedBy, EncodedOn = SYSDATETIME(), IsSubmitted = 0 " +
                                    "WHERE EnrollmentDetailId = @id",
                                    SqlHelper.Parameter("@midterm", SqlDbType.Decimal, 0, (object)entry.Midterm ?? DBNull.Value),
                                    SqlHelper.Parameter("@final", SqlDbType.Decimal, 0, (object)entry.Final ?? DBNull.Value),
                                    SqlHelper.Parameter("@rating", SqlDbType.Decimal, 0, (object)rating ?? DBNull.Value),
                                    SqlHelper.Parameter("@remarks", SqlDbType.NVarChar, 40, (object)remarks ?? DBNull.Value),
                                    SqlHelper.Parameter("@encodedBy", SqlDbType.NVarChar, 120, encodedBy),
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId));
                            }
                            else
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "INSERT INTO dbo.Grades (EnrollmentDetailId, Midterm, Final, FinalRating, Remarks, EncodedBy, EncodedOn, IsSubmitted) " +
                                    "VALUES (@id, @midterm, @final, @rating, @remarks, @encodedBy, SYSDATETIME(), 0)",
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, entry.EnrollmentDetailId),
                                    SqlHelper.Parameter("@midterm", SqlDbType.Decimal, 0, (object)entry.Midterm ?? DBNull.Value),
                                    SqlHelper.Parameter("@final", SqlDbType.Decimal, 0, (object)entry.Final ?? DBNull.Value),
                                    SqlHelper.Parameter("@rating", SqlDbType.Decimal, 0, (object)rating ?? DBNull.Value),
                                    SqlHelper.Parameter("@remarks", SqlDbType.NVarChar, 40, (object)remarks ?? DBNull.Value),
                                    SqlHelper.Parameter("@encodedBy", SqlDbType.NVarChar, 120, encodedBy));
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

        public void Submit(int sectionId, string encodedBy)
        {
            SqlHelper.Execute(
                "UPDATE g SET g.IsSubmitted = 1, g.EncodedBy = @encodedBy, g.EncodedOn = SYSDATETIME() " +
                "FROM dbo.Grades g INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId",
                SqlHelper.Parameter("@encodedBy", SqlDbType.NVarChar, 120, encodedBy),
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public void Reopen(int sectionId)
        {
            SqlHelper.Execute(
                "UPDATE g SET g.IsSubmitted = 0 " +
                "FROM dbo.Grades g INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId",
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public DataRow GetClassSummary(int sectionId)
        {
            const string query =
                "SELECT COUNT(g.FinalRating) AS [Ratings encoded], " +
                "       CAST(ISNULL(AVG(g.FinalRating), 0) AS DECIMAL(5,2)) AS [Class average], " +
                "       SUM(CASE WHEN g.FinalRating >= 75 THEN 1 ELSE 0 END) AS [Passed], " +
                "       SUM(CASE WHEN g.FinalRating IS NOT NULL AND g.FinalRating < 75 THEN 1 ELSE 0 END) AS [Failed] " +
                "FROM dbo.Grades g " +
                "INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }
    }
}
