using System;
using System.Collections.Generic;
using System.Data;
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
                "       e.Status, FORMAT(e.EnrolledOn, 'MMM d, yyyy') AS [Enrolled on] " +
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

            decimal total = 0m;

            foreach (int sectionId in sectionIds)
            {
                object value = SqlHelper.Scalar(
                    "SELECT sub.Units FROM dbo.Sections sec INNER JOIN dbo.Subjects sub ON sub.SubjectId = sec.SubjectId " +
                    "WHERE sec.SectionId = @id AND sec.TermId = @termId",
                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, sectionId),
                    SqlHelper.Parameter("@termId", SqlDbType.Int, 0, termId));

                total += Convert.ToDecimal(value == null || value == DBNull.Value ? 0 : value);
            }

            return total;
        }

        public int SaveEnrollment(
            int studentId,
            int termId,
            IList<int> sectionIds,
            string enrolledBy,
            int? enrollmentId = null)
        {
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
    }
}
