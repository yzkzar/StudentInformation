using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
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
            if (IsLocked(sectionId))
            {
                throw new InvalidOperationException(
                    "This grade sheet has been submitted. Only an administrator can reopen it before editing.");
            }

            EnsureCanEdit(sectionId);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Every entry must belong to this section so a caller cannot
                        // write grades into another instructor's sheet.
                        EnsureEntriesBelongToSection(connection, transaction, sectionId, entries);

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
            EnsureCanEdit(sectionId);

            // Rows are only updated when they already exist, so count the whole
            // section instead of trusting the grade rows that happen to be there.
            object incompleteValue = SqlHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.EnrollmentDetails ed " +
                "INNER JOIN dbo.Enrollments e ON e.EnrollmentId = ed.EnrollmentId AND e.Status = N'Enrolled' " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId AND ed.Status = N'Enrolled' " +
                "  AND (g.GradeId IS NULL OR g.Midterm IS NULL OR g.Final IS NULL)",
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

            int incomplete = SqlHelper.AsInt(incompleteValue);

            if (incomplete > 0)
            {
                throw new InvalidOperationException(
                    incomplete + (incomplete == 1 ? " student is" : " students are") +
                    " still missing a midterm or final rating. Encode every rating before submitting.");
            }

            SqlHelper.Execute(
                "UPDATE g SET g.IsSubmitted = 1, g.EncodedBy = @encodedBy, g.EncodedOn = SYSDATETIME() " +
                "FROM dbo.Grades g INNER JOIN dbo.EnrollmentDetails ed ON ed.EnrollmentDetailId = g.EnrollmentDetailId " +
                "WHERE ed.SectionId = @sectionId",
                SqlHelper.Parameter("@encodedBy", SqlDbType.NVarChar, 120, encodedBy),
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
        }

        public void Reopen(int sectionId)
        {
            AppSession session = AppSession.Current;

            if (session != null && !session.IsAdministrator)
            {
                throw new UnauthorizedAccessException(
                    "Only an administrator can reopen a submitted grade sheet.");
            }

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

        /// <summary>Reads the instructor assigned to a section, if any.</summary>
        private static int? GetSectionInstructorId(int sectionId)
        {
            object value = SqlHelper.Scalar(
                "SELECT InstructorId FROM dbo.Sections WHERE SectionId = @sectionId",
                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

            return SqlHelper.AsNullableInt(value);
        }

        /// <summary>
        /// Administrators (and the no-session case the app treats as an
        /// administrator) may edit any sheet. An instructor may only edit a
        /// section assigned to them.
        /// </summary>
        private static void EnsureCanEdit(int sectionId)
        {
            AppSession session = AppSession.Current;

            if (session == null || session.IsAdministrator)
            {
                return;
            }

            if (session.IsInstructor)
            {
                int? sectionInstructorId = GetSectionInstructorId(sectionId);

                if (session.InstructorId.HasValue &&
                    sectionInstructorId.HasValue &&
                    sectionInstructorId.Value == session.InstructorId.Value)
                {
                    return;
                }

                throw new UnauthorizedAccessException(
                    "Only the instructor assigned to this section can edit its grades.");
            }

            throw new UnauthorizedAccessException(
                "Only an administrator or the assigned instructor can edit grades.");
        }

        /// <summary>
        /// Confirms every entry's EnrollmentDetailId belongs to the section.
        /// The IN list is built only from the integer ids in the entries.
        /// </summary>
        private static void EnsureEntriesBelongToSection(
            SqlConnection connection,
            SqlTransaction transaction,
            int sectionId,
            IList<GradeEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            List<int> ids = new List<int>();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

            StringBuilder list = new StringBuilder();

            foreach (GradeEntry entry in entries)
            {
                if (ids.Contains(entry.EnrollmentDetailId))
                {
                    continue;
                }

                ids.Add(entry.EnrollmentDetailId);

                string name = "@p" + ids.Count.ToString(CultureInfo.InvariantCulture);

                if (list.Length > 0)
                {
                    list.Append(", ");
                }

                list.Append(name);
                parameters.Add(SqlHelper.Parameter(name, SqlDbType.Int, 0, entry.EnrollmentDetailId));
            }

            if (list.Length == 0)
            {
                return;
            }

            object value = SqlHelper.Query(
                connection,
                transaction,
                "SELECT COUNT(*) FROM dbo.EnrollmentDetails " +
                "WHERE SectionId = @sectionId AND EnrollmentDetailId IN (" + list + ")",
                parameters.ToArray()).Rows[0][0];

            if (SqlHelper.AsInt(value) != ids.Count)
            {
                throw new ArgumentException(
                    "One or more grade entries do not belong to the selected class section.");
            }
        }
    }
}
