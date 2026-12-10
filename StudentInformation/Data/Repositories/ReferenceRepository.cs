using System;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    internal sealed class ProgramRepository
    {
        public DataTable GetAll(string search)
        {
            const string query =
                "SELECT p.ProgramId AS Id, p.Code, p.Name, ISNULL(p.Description, N'') AS Description, " +
                "       CASE WHEN p.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status, " +
                "       (SELECT COUNT(*) FROM dbo.Students s WHERE s.ProgramId = p.ProgramId) AS [Students] " +
                "FROM dbo.Programs p " +
                "WHERE (@search = N'' OR p.Code LIKE @pattern OR p.Name LIKE @pattern) " +
                "ORDER BY p.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataTable GetLookups(bool activeOnly)
        {
            return SqlHelper.Query(
                "SELECT ProgramId AS Id, Code + N' — ' + Name AS Label FROM dbo.Programs " +
                (activeOnly ? "WHERE IsActive = 1 " : string.Empty) +
                "ORDER BY Code");
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT ProgramId, Code, Name, Description, IsActive FROM dbo.Programs WHERE ProgramId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public void Save(int? id, string code, string name, string description, bool isActive)
        {
            if (id.HasValue)
            {
                SqlHelper.Execute(
                    "UPDATE dbo.Programs SET Code = @code, Name = @name, Description = @description, IsActive = @isActive " +
                    "WHERE ProgramId = @id",
                    SqlHelper.Parameter("@code", SqlDbType.NVarChar, 20, code.Trim()),
                    SqlHelper.Parameter("@name", SqlDbType.NVarChar, 120, name.Trim()),
                    SqlHelper.Parameter("@description", SqlDbType.NVarChar, 400,
                        string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()),
                    SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive),
                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value));
                return;
            }

            SqlHelper.Execute(
                "INSERT INTO dbo.Programs (Code, Name, Description, IsActive) VALUES (@code, @name, @description, @isActive)",
                SqlHelper.Parameter("@code", SqlDbType.NVarChar, 20, code.Trim()),
                SqlHelper.Parameter("@name", SqlDbType.NVarChar, 120, name.Trim()),
                SqlHelper.Parameter("@description", SqlDbType.NVarChar, 400,
                    string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()),
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive));
        }

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.Students WHERE ProgramId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Programs WHERE ProgramId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id)) > 0;
        }
    }

    internal sealed class SubjectRepository
    {
        public DataTable GetAll(string search)
        {
            const string query =
                "SELECT s.SubjectId AS Id, s.Code, s.Title, s.Units, " +
                "       ISNULL(p.Code + N' — ' + p.Title, N'None') AS Prerequisite, " +
                "       CASE WHEN s.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status, " +
                "       (SELECT COUNT(*) FROM dbo.Sections x WHERE x.SubjectId = s.SubjectId) AS [Sections] " +
                "FROM dbo.Subjects s " +
                "LEFT JOIN dbo.Subjects p ON p.SubjectId = s.PrerequisiteSubjectId " +
                "WHERE (@search = N'' OR s.Code LIKE @pattern OR s.Title LIKE @pattern) " +
                "ORDER BY s.Code";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataTable GetLookups(bool activeOnly)
        {
            return SqlHelper.Query(
                "SELECT SubjectId AS Id, Code + N' — ' + Title AS Label, Units FROM dbo.Subjects " +
                (activeOnly ? "WHERE IsActive = 1 " : string.Empty) +
                "ORDER BY Code");
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT SubjectId, Code, Title, Units, PrerequisiteSubjectId, IsActive FROM dbo.Subjects WHERE SubjectId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>
        /// True when assigning <paramref name="prerequisiteId"/> to
        /// <paramref name="subjectId"/> would create a prerequisite cycle.
        /// </summary>
        public bool WouldCreateCycle(int subjectId, int? prerequisiteId)
        {
            if (!prerequisiteId.HasValue)
            {
                return false;
            }

            if (prerequisiteId.Value == subjectId)
            {
                return true;
            }

            const string query =
                "WITH Chain AS (" +
                "  SELECT PrerequisiteSubjectId FROM dbo.Subjects WHERE SubjectId = @prerequisiteId " +
                "  UNION ALL " +
                "  SELECT s.PrerequisiteSubjectId FROM dbo.Subjects s " +
                "  INNER JOIN Chain c ON s.SubjectId = c.PrerequisiteSubjectId" +
                ") SELECT COUNT(*) FROM Chain WHERE PrerequisiteSubjectId = @subjectId";

            object value = SqlHelper.Scalar(
                query,
                SqlHelper.Parameter("@subjectId", SqlDbType.Int, 0, subjectId),
                SqlHelper.Parameter("@prerequisiteId", SqlDbType.Int, 0, prerequisiteId.Value));

            return SqlHelper.AsInt(value) > 0;
        }

        public void Save(int? id, string code, string title, int units, int? prerequisiteId, bool isActive)
        {
            if (id.HasValue)
            {
                SqlHelper.Execute(
                    "UPDATE dbo.Subjects SET Code = @code, Title = @title, Units = @units, " +
                    "       PrerequisiteSubjectId = @prerequisiteId, IsActive = @isActive WHERE SubjectId = @id",
                    SqlHelper.Parameter("@code", SqlDbType.NVarChar, 20, code.Trim()),
                    SqlHelper.Parameter("@title", SqlDbType.NVarChar, 160, title.Trim()),
                    SqlHelper.Parameter("@units", SqlDbType.Int, 0, units),
                    SqlHelper.Parameter("@prerequisiteId", SqlDbType.Int, 0, (object)prerequisiteId ?? DBNull.Value),
                    SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive),
                    SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value));
                return;
            }

            SqlHelper.Execute(
                "INSERT INTO dbo.Subjects (Code, Title, Units, PrerequisiteSubjectId, IsActive) " +
                "VALUES (@code, @title, @units, @prerequisiteId, @isActive)",
                SqlHelper.Parameter("@code", SqlDbType.NVarChar, 20, code.Trim()),
                SqlHelper.Parameter("@title", SqlDbType.NVarChar, 160, title.Trim()),
                SqlHelper.Parameter("@units", SqlDbType.Int, 0, units),
                SqlHelper.Parameter("@prerequisiteId", SqlDbType.Int, 0, (object)prerequisiteId ?? DBNull.Value),
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive));
        }

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.Sections WHERE SubjectId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            SqlHelper.Execute(
                "UPDATE dbo.Subjects SET PrerequisiteSubjectId = NULL WHERE PrerequisiteSubjectId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return SqlHelper.Execute(
                "DELETE FROM dbo.Subjects WHERE SubjectId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id)) > 0;
        }
    }

    internal sealed class InstructorRepository
    {
        public DataTable GetAll(string search)
        {
            const string query =
                "SELECT i.InstructorId AS Id, i.EmployeeNo, " +
                "       i.LastName + N', ' + i.FirstName + ISNULL(N' ' + i.MiddleName, N'') AS [Name], " +
                "       ISNULL(i.Email, N'') AS Email, " +
                "       CASE WHEN i.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status, " +
                "       (SELECT COUNT(*) FROM dbo.Sections x WHERE x.InstructorId = i.InstructorId) AS [Section load] " +
                "FROM dbo.Instructors i " +
                "WHERE (@search = N'' OR i.EmployeeNo LIKE @pattern OR i.FirstName LIKE @pattern " +
                "       OR i.LastName LIKE @pattern OR i.Email LIKE @pattern) " +
                "ORDER BY i.LastName, i.FirstName";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataTable GetLookups(bool activeOnly)
        {
            return SqlHelper.Query(
                "SELECT InstructorId AS Id, LastName + N', ' + FirstName AS Label FROM dbo.Instructors " +
                (activeOnly ? "WHERE IsActive = 1 " : string.Empty) +
                "ORDER BY LastName, FirstName");
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT InstructorId, EmployeeNo, FirstName, MiddleName, LastName, Email, IsActive " +
                "FROM dbo.Instructors WHERE InstructorId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public void Save(
            int? id,
            string employeeNo,
            string firstName,
            string middleName,
            string lastName,
            string email,
            bool isActive)
        {
            SqlParameter[] parameters =
            {
                SqlHelper.Parameter("@employeeNo", SqlDbType.NVarChar, 20, employeeNo.Trim()),
                SqlHelper.Parameter("@firstName", SqlDbType.NVarChar, 80, firstName.Trim()),
                SqlHelper.Parameter("@middleName", SqlDbType.NVarChar, 80,
                    string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName.Trim()),
                SqlHelper.Parameter("@lastName", SqlDbType.NVarChar, 80, lastName.Trim()),
                SqlHelper.Parameter("@email", SqlDbType.NVarChar, 255,
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email.Trim()),
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive)
            };

            if (id.HasValue)
            {
                SqlParameter[] update = new SqlParameter[parameters.Length + 1];
                parameters.CopyTo(update, 0);
                update[update.Length - 1] = SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value);

                SqlHelper.Execute(
                    "UPDATE dbo.Instructors SET EmployeeNo = @employeeNo, FirstName = @firstName, " +
                    "MiddleName = @middleName, LastName = @lastName, Email = @email, IsActive = @isActive " +
                    "WHERE InstructorId = @id",
                    update);
                return;
            }

            SqlHelper.Execute(
                "INSERT INTO dbo.Instructors (EmployeeNo, FirstName, MiddleName, LastName, Email, IsActive) " +
                "VALUES (@employeeNo, @firstName, @middleName, @lastName, @email, @isActive)",
                parameters);
        }

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT (SELECT COUNT(*) FROM dbo.Sections WHERE InstructorId = @id) + " +
                "       (SELECT COUNT(*) FROM dbo.Users WHERE InstructorId = @id)",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Instructors WHERE InstructorId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id)) > 0;
        }
    }

    internal sealed class TermRepository
    {
        public DataTable GetAll(string search)
        {
            const string query =
                "SELECT t.TermId AS Id, t.SchoolYear, t.Semester, " +
                "       N'AY ' + t.SchoolYear + N' · ' + t.Semester AS [Academic term], " +
                "       FORMAT(t.StartDate, 'MMM d, yyyy') AS [Starts], " +
                "       FORMAT(t.EndDate, 'MMM d, yyyy') AS [Ends], " +
                "       CASE WHEN t.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status, " +
                "       (SELECT COUNT(*) FROM dbo.Sections x WHERE x.TermId = t.TermId) AS [Sections] " +
                "FROM dbo.Terms t " +
                "WHERE (@search = N'' OR t.SchoolYear LIKE @pattern OR t.Semester LIKE @pattern) " +
                "ORDER BY t.SchoolYear DESC, t.Semester";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataTable GetLookups()
        {
            return SqlHelper.Query(
                "SELECT TermId AS Id, N'AY ' + SchoolYear + N' · ' + Semester AS Label, IsActive " +
                "FROM dbo.Terms ORDER BY SchoolYear DESC, Semester");
        }

        public DataRow GetById(int id)
        {
            DataTable table = SqlHelper.Query(
                "SELECT TermId, SchoolYear, Semester, StartDate, EndDate, IsActive FROM dbo.Terms WHERE TermId = @id",
                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public DataRow GetActive()
        {
            DataTable table = SqlHelper.Query(
                "SELECT TOP 1 TermId, SchoolYear, Semester FROM dbo.Terms WHERE IsActive = 1");

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public int? GetActiveTermId()
        {
            DataRow row = GetActive();
            return row == null ? (int?)null : SqlHelper.AsInt(row["TermId"]);
        }

        public void Save(int? id, string schoolYear, string semester, DateTime start, DateTime end, bool isActive)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        if (isActive)
                        {
                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "UPDATE dbo.Terms SET IsActive = 0 WHERE IsActive = 1" +
                                (id.HasValue ? " AND TermId <> @id" : string.Empty),
                                id.HasValue
                                    ? new[] { SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value) }
                                    : new SqlParameter[0]);
                        }

                        if (id.HasValue)
                        {
                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "UPDATE dbo.Terms SET SchoolYear = @schoolYear, Semester = @semester, " +
                                "StartDate = @start, EndDate = @end, IsActive = @isActive WHERE TermId = @id",
                                SqlHelper.Parameter("@schoolYear", SqlDbType.NVarChar, 20, schoolYear.Trim()),
                                SqlHelper.Parameter("@semester", SqlDbType.NVarChar, 30, semester),
                                SqlHelper.Parameter("@start", SqlDbType.Date, 0, start.Date),
                                SqlHelper.Parameter("@end", SqlDbType.Date, 0, end.Date),
                                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive),
                                SqlHelper.Parameter("@id", SqlDbType.Int, 0, id.Value));
                        }
                        else
                        {
                            SqlHelper.Execute(
                                connection,
                                transaction,
                                "INSERT INTO dbo.Terms (SchoolYear, Semester, StartDate, EndDate, IsActive) " +
                                "VALUES (@schoolYear, @semester, @start, @end, @isActive)",
                                SqlHelper.Parameter("@schoolYear", SqlDbType.NVarChar, 20, schoolYear.Trim()),
                                SqlHelper.Parameter("@semester", SqlDbType.NVarChar, 30, semester),
                                SqlHelper.Parameter("@start", SqlDbType.Date, 0, start.Date),
                                SqlHelper.Parameter("@end", SqlDbType.Date, 0, end.Date),
                                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive));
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

        public bool Delete(int id)
        {
            object inUse = SqlHelper.Scalar(
                "SELECT (SELECT COUNT(*) FROM dbo.Sections WHERE TermId = @id) + " +
                "       (SELECT COUNT(*) FROM dbo.Enrollments WHERE TermId = @id)",
                SqlHelper.Parameter("@id", System.Data.SqlDbType.Int, 0, id));

            if (SqlHelper.AsInt(inUse) > 0)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Terms WHERE TermId = @id",
                SqlHelper.Parameter("@id", System.Data.SqlDbType.Int, 0, id)) > 0;
        }
    }
}
