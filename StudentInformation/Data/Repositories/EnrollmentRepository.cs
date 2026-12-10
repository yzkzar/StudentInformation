using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class EnrollmentRepository
    {
        public DataTable GetAll(int termId, string search)
        {
            const string query =
                "SELECT e.EnrollmentId AS Id, s.StudentNo, " +
                "       s.LastName + N', ' + s.FirstName AS [Student], ISNULL(p.Code, N'—') AS Program, " +
                "       (SELECT COUNT(*) FROM dbo.EnrollmentDetails ed WHERE ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled') AS [Subjects], " +
                "       ISNULL((SELECT SUM(sub.Units) FROM dbo.EnrollmentDetails ed " +
                "               INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "               INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "               WHERE ed.EnrollmentId = e.EnrollmentId AND ed.Status = N'Enrolled'), 0) AS [Units], " +
                "       e.Status, CONVERT(nvarchar(11), e.EnrolledOn, 107) AS [Enrolled on] " +
                "FROM dbo.Enrollments e " +
                "INNER JOIN dbo.Students s ON s.StudentId = e.StudentId " +
                "LEFT JOIN dbo.Programs p ON p.ProgramId = s.ProgramId " +
                "WHERE e.TermId = @termId " +
                "  AND (@search = N'' OR s.StudentNo LIKE @pattern OR s.FirstName LIKE @pattern OR s.LastName LIKE @pattern) " +
                "ORDER BY s.LastName, s.FirstName";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataRow GetById(int enrollmentId)
        {
            DataTable table = SqlHelper.Query(
                "SELECT EnrollmentId, StudentId, TermId, Status FROM dbo.Enrollments WHERE EnrollmentId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, enrollmentId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataRow GetByStudentTerm(int studentId, int termId)
        {
            DataTable table = SqlHelper.Query(
                "SELECT EnrollmentId, StudentId, TermId, Status FROM dbo.Enrollments " +
                "WHERE StudentId = @studentId AND TermId = @termId",
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataTable GetDetails(int enrollmentId)
        {
            const string query =
                "SELECT ed.EnrollmentDetailId, ed.SectionId, sub.Code AS [Subject code], sub.Title AS Subject, " +
                "       sub.Units, sec.SectionCode AS Section, ISNULL(i.LastName + N', ' + i.FirstName, N'Unassigned') AS Instructor, " +
                "       ISNULL(STUFF((SELECT N'; ' + sc.DayOfWeek + N' ' + " +
                "           CONVERT(nvarchar(8), CAST(sc.StartTime AS datetime), 100) + N'–' + " +
                "           CONVERT(nvarchar(8), CAST(sc.EndTime AS datetime), 100) " +
                "           FROM dbo.Schedules sc WHERE sc.SectionId = sec.SectionId " +
                "           ORDER BY sc.DayOfWeek, sc.StartTime FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), 1, 2, N''), N'No schedule') AS [Schedule], " +
                "       ed.Status, g.FinalRating, g.Remarks " +
                "FROM dbo.EnrollmentDetails ed " +
                "INNER JOIN dbo.Sections sec ON sec.SectionId = ed.SectionId " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = sec.InstructorId " +
                "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                "WHERE ed.EnrollmentId = @enrollmentId " +
                "ORDER BY sub.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@enrollmentId", SqlDbType.Int, 0, enrollmentId));
        }

        public decimal GetUnits(int termId, IList<int> sectionIds)
        {
            if (sectionIds == null || sectionIds.Count == 0)
            {
                return 0m;
            }

            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

            StringBuilder list = new StringBuilder();

            for (int i = 0; i < sectionIds.Count; i++)
            {
                string name = "@p" + i.ToString(CultureInfo.InvariantCulture);

                if (list.Length > 0)
                {
                    list.Append(", ");
                }

                list.Append(name);
                parameters.Add(SqlHelper.Parameter(name, SqlDbType.Int, 0, sectionIds[i]));
            }

            object value = SqlHelper.Scalar(
                "SELECT ISNULL(SUM(sub.Units), 0) FROM dbo.Sections sec " +
                "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                "WHERE sec.TermId = @termId AND sec.SectionId IN (" + list + ")",
                parameters.ToArray());

            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        public int SaveEnrollment(
            int studentId,
            int termId,
            IList<int> sectionIds,
            string enrolledBy,
            int? enrollmentId = null)
        {
            EnsureAdministrator("Only an administrator can save enrollments.");

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int targetId = enrollmentId ?? 0;

                        if (targetId == 0)
                        {
                            DataTable existing = SqlHelper.Query(
                                connection,
                                transaction,
                                "SELECT EnrollmentId FROM dbo.Enrollments WHERE StudentId = @studentId AND TermId = @termId",
                                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                                SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

                            if (existing.Rows.Count > 0)
                            {
                                targetId = SqlHelper.AsInt(existing.Rows[0]["EnrollmentId"]);
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "UPDATE dbo.Enrollments SET Status = N'Enrolled' WHERE EnrollmentId = @id",
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId));
                            }
                            else
                            {
                                object inserted = SqlHelper.Query(
                                    connection,
                                    transaction,
                                    "INSERT INTO dbo.Enrollments (StudentId, TermId, Status, EnrolledOn, EnrolledBy) " +
                                    "OUTPUT INSERTED.EnrollmentId VALUES (@studentId, @termId, N'Enrolled', SYSDATETIME(), @enrolledBy)",
                                    SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, studentId),
                                    SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId),
                                    SqlHelper.Parameter("@enrolledBy", SqlDbType.NVarChar, 120, enrolledBy)).Rows[0][0];

                                targetId = SqlHelper.AsInt(inserted);
                            }
                        }
                        else
                        {
                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "UPDATE dbo.Enrollments SET Status = N'Enrolled' WHERE EnrollmentId = @id",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId));
                        }

                        // Re-check the rules against live data inside the transaction
                        // so two registrars cannot both take the last slot.
                        ValidateEnrollment(connection, transaction, termId, sectionIds, targetId);

                        // Remove subjects that are no longer selected, but never
                        // remove a row that already carries an encoded grade.
                        DataTable current = SqlHelper.Query(
                            connection,
                            transaction,
                            "SELECT ed.EnrollmentDetailId, ed.SectionId, g.GradeId " +
                            "FROM dbo.EnrollmentDetails ed " +
                            "LEFT JOIN dbo.Grades g ON g.EnrollmentDetailId = ed.EnrollmentDetailId " +
                            "WHERE ed.EnrollmentId = @id",
                            SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId));

                        foreach (DataRow row in current.Rows)
                        {
                            int sectionId = SqlHelper.AsInt(row["SectionId"]);

                            if (sectionIds.Contains(sectionId))
                            {
                                continue;
                            }

                            if (row["GradeId"] != DBNull.Value)
                            {
                                throw new InvalidOperationException(
                                    "A subject with an encoded grade cannot be removed from the enrollment.");
                            }

                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "DELETE FROM dbo.EnrollmentDetails WHERE EnrollmentDetailId = @id",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, SqlHelper.AsInt(row["EnrollmentDetailId"])));
                        }

                        foreach (int sectionId in sectionIds)
                        {
                            object exists = SqlHelper.Query(
                                connection,
                                transaction,
                                "SELECT COUNT(*) FROM dbo.EnrollmentDetails WHERE EnrollmentId = @id AND SectionId = @sectionId",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId),
                                SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId)).Rows[0][0];

                            if (SqlHelper.AsInt(exists) == 0)
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "INSERT INTO dbo.EnrollmentDetails (EnrollmentId, SectionId, Status) VALUES (@id, @sectionId, N'Enrolled')",
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId),
                                    SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
                            }
                            else
                            {
                                SqlHelper.Execute(
                                    connection,
                                    transaction,
                                    "UPDATE dbo.EnrollmentDetails SET Status = N'Enrolled' WHERE EnrollmentId = @id AND SectionId = @sectionId",
                                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, targetId),
                                    SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));
                            }
                        }

                        transaction.Commit();
                        return targetId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void SetStatus(int enrollmentId, string status)
        {
            EnsureAdministrator("Only an administrator can change an enrollment status.");

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        SqlHelper.Execute(
                            connection,
                            transaction,
                            "UPDATE dbo.Enrollments SET Status = @status WHERE EnrollmentId = @id",
                            SqlHelper.Parameter("@status", SqlDbType.NVarChar, 20, status),
                            SqlHelper.Parameter("@id", SqlDbType.Int, 0, enrollmentId));

                        if (status != "Enrolled")
                        {
                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "UPDATE dbo.EnrollmentDetails SET Status = N'Dropped' WHERE EnrollmentId = @id",
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, enrollmentId));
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

        /// <summary>
        /// Null sessions are treated as administrators, matching the rest of
        /// the application.
        /// </summary>
        private static void EnsureAdministrator(string message)
        {
            AppSession session = AppSession.Current;

            if (session != null && !session.IsAdministrator)
            {
                throw new UnauthorizedAccessException(message);
            }
        }

        /// <summary>
        /// Re-validates an enrollment against live data using the caller's
        /// connection and transaction. The detail rows of the enrollment being
        /// saved are excluded from the capacity count so editing does not count
        /// the same enrollment twice.
        /// </summary>
        private static void ValidateEnrollment(
            SqlConnection connection,
            SqlTransaction transaction,
            int termId,
            IList<int> sectionIds,
            int enrollmentId)
        {
            if (sectionIds == null || sectionIds.Count == 0)
            {
                return;
            }

            List<int> subjectIds = new List<int>();
            decimal totalUnits = 0m;

            foreach (int sectionId in sectionIds)
            {
                DataTable table = SqlHelper.Query(
                    connection,
                    transaction,
                    "SELECT sec.SectionId, sec.TermId, sec.Capacity, sec.SectionCode, sec.SubjectId, " +
                    "       ISNULL(sub.Units, 0) AS Units " +
                    "FROM dbo.Sections sec " +
                    "INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                    "WHERE sec.SectionId = @sectionId",
                    SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId));

                if (table.Rows.Count == 0)
                {
                    throw new InvalidOperationException(
                        "One of the selected class sections no longer exists. Refresh the list and try again.");
                }

                DataRow row = table.Rows[0];

                if (SqlHelper.AsInt(row["TermId"]) != termId)
                {
                    throw new InvalidOperationException(
                        "A selected class section does not belong to the current term. Refresh the list and try again.");
                }

                int subjectId = SqlHelper.AsInt(row["SubjectId"]);

                if (subjectIds.Contains(subjectId))
                {
                    throw new InvalidOperationException(
                        "The same subject cannot be selected more than once in an enrollment.");
                }

                subjectIds.Add(subjectId);

                object enrolledValue = SqlHelper.Query(
                    connection,
                    transaction,
                    "SELECT COUNT(*) FROM dbo.EnrollmentDetails " +
                    "WHERE SectionId = @sectionId AND Status = N'Enrolled' AND EnrollmentId <> @enrollmentId",
                    SqlHelper.Parameter("@sectionId", SqlDbType.Int, 0, sectionId),
                    SqlHelper.Parameter("@enrollmentId", SqlDbType.Int, 0, enrollmentId)).Rows[0][0];

                int capacity = SqlHelper.AsInt(row["Capacity"]);

                if (SqlHelper.AsInt(enrolledValue) >= capacity)
                {
                    throw new InvalidOperationException(
                        "Section " + SqlHelper.AsString(row["SectionCode"]) +
                        " is already full. Choose another section or remove it from the enrollment.");
                }

                totalUnits += Convert.ToDecimal(row["Units"]);
            }

            if (totalUnits > AcademicRules.MaxUnitsPerTerm)
            {
                throw new InvalidOperationException(
                    "The selected subjects total " + totalUnits + " units, which exceeds the " +
                    AcademicRules.MaxUnitsPerTerm + "-unit limit for a term.");
            }
        }
    }
}
