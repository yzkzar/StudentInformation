using System;
using System.Data;
using Microsoft.Data.SqlClient;
using StudentInformation.Data;

namespace StudentInformation.Data.Repositories
{
    /// <summary>
    /// Account records and authentication against dbo.Users.
    /// </summary>
    internal sealed class UserRepository
    {
        public AppSession Authenticate(string account, string password)
        {
            const string query =
                "SELECT u.UserId, u.Username, u.Email, u.PasswordHash, u.Role, u.StudentId, u.InstructorId, " +
                "       COALESCE(" +
                "           NULLIF(LTRIM(RTRIM(ISNULL(s.FirstName, N'') + N' ' + ISNULL(s.LastName, N''))), N''), " +
                "           NULLIF(LTRIM(RTRIM(ISNULL(i.FirstName, N'') + N' ' + ISNULL(i.LastName, N''))), N''), " +
                "           u.Username) AS DisplayName " +
                "FROM dbo.Users u " +
                "LEFT JOIN dbo.Students s ON s.StudentId = u.StudentId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = u.InstructorId " +
                "WHERE u.IsActive = 1 AND (u.Username = @account OR u.Email = @account)";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@account", SqlDbType.NVarChar, 255, (account ?? string.Empty).Trim()));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = table.Rows[0];
            string storedHash = SqlHelper.AsString(row["PasswordHash"]);

            if (!PasswordHasher.Verify(password, storedHash))
            {
                return null;
            }

            return new AppSession
            {
                UserId = SqlHelper.AsInt(row["UserId"]),
                Username = SqlHelper.AsString(row["Username"]),
                Email = SqlHelper.AsString(row["Email"]),
                DisplayName = SqlHelper.AsString(row["DisplayName"]),
                Role = SqlHelper.AsString(row["Role"]),
                StudentId = SqlHelper.AsNullableInt(row["StudentId"]),
                InstructorId = SqlHelper.AsNullableInt(row["InstructorId"])
            };
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            const string query = "SELECT PasswordHash FROM dbo.Users WHERE UserId = @userId AND IsActive = 1";

            DataTable table = SqlHelper.Query(
                query,
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId));

            if (table.Rows.Count == 0)
            {
                return false;
            }

            if (!PasswordHasher.Verify(currentPassword, SqlHelper.AsString(table.Rows[0]["PasswordHash"])))
            {
                return false;
            }

            return SetPassword(userId, newPassword);
        }

        public bool ResetPassword(int userId, string newPassword)
        {
            return SetPassword(userId, newPassword);
        }

        public bool SetPassword(int userId, string newPassword)
        {
            const string query =
                "UPDATE dbo.Users SET PasswordHash = @hash WHERE UserId = @userId";

            return SqlHelper.Execute(
                query,
                SqlHelper.Parameter("@hash", SqlDbType.NVarChar, 400, PasswordHasher.Hash(newPassword)),
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId)) > 0;
        }

        public DataTable GetAll(string search)
        {
            const string query =
                "SELECT u.UserId AS Id, u.Username, ISNULL(u.Email, N'') AS Email, u.Role, " +
                "       COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(s.FirstName, N'') + N' ' + ISNULL(s.LastName, N''))), N''), " +
                "                NULLIF(LTRIM(RTRIM(ISNULL(i.FirstName, N'') + N' ' + ISNULL(i.LastName, N''))), N''), " +
                "                N'—') AS [Linked record], " +
                "       CASE WHEN u.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status " +
                "FROM dbo.Users u " +
                "LEFT JOIN dbo.Students s ON s.StudentId = u.StudentId " +
                "LEFT JOIN dbo.Instructors i ON i.InstructorId = u.InstructorId " +
                "WHERE (@search = N'' OR u.Username LIKE @pattern OR u.Email LIKE @pattern " +
                "       OR s.FirstName LIKE @pattern OR s.LastName LIKE @pattern " +
                "       OR i.FirstName LIKE @pattern OR i.LastName LIKE @pattern) " +
                "ORDER BY u.Role, u.Username";

            return SqlHelper.Query(
                query,
                SqlHelper.Parameter("@search", SqlDbType.NVarChar, 120, search ?? string.Empty),
                SqlHelper.Parameter("@pattern", SqlDbType.NVarChar, 130, "%" + (search ?? string.Empty).Trim() + "%"));
        }

        public DataRow GetById(int userId)
        {
            DataTable table = SqlHelper.Query(
                "SELECT UserId, Username, Email, Role, IsActive, StudentId, InstructorId FROM dbo.Users WHERE UserId = @userId",
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public int CountActiveAdministrators()
        {
            object value = SqlHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Role = N'Administrator' AND IsActive = 1");

            return SqlHelper.AsInt(value);
        }

        public int Create(
            string username,
            string email,
            string password,
            string role,
            int? studentId,
            int? instructorId,
            bool isActive)
        {
            const string query =
                "INSERT INTO dbo.Users (Username, Email, PasswordHash, Role, StudentId, InstructorId, IsActive) " +
                "OUTPUT INSERTED.UserId " +
                "VALUES (@username, @email, @hash, @role, @studentId, @instructorId, @isActive);";

            object value = SqlHelper.Scalar(
                query,
                SqlHelper.Parameter("@username", SqlDbType.NVarChar, 80, username.Trim()),
                SqlHelper.Parameter("@email", SqlDbType.NVarChar, 255,
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email.Trim()),
                SqlHelper.Parameter("@hash", SqlDbType.NVarChar, 400, PasswordHasher.Hash(password)),
                SqlHelper.Parameter("@role", SqlDbType.NVarChar, 20, role),
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, (object)studentId ?? DBNull.Value),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, (object)instructorId ?? DBNull.Value),
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive));

            return SqlHelper.AsInt(value);
        }

        public bool Update(
            int userId,
            string username,
            string email,
            string role,
            int? studentId,
            int? instructorId,
            bool isActive)
        {
            const string query =
                "UPDATE dbo.Users SET Username = @username, Email = @email, Role = @role, " +
                "       StudentId = @studentId, InstructorId = @instructorId, IsActive = @isActive " +
                "WHERE UserId = @userId";

            return SqlHelper.Execute(
                query,
                SqlHelper.Parameter("@username", SqlDbType.NVarChar, 80, username.Trim()),
                SqlHelper.Parameter("@email", SqlDbType.NVarChar, 255,
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email.Trim()),
                SqlHelper.Parameter("@role", SqlDbType.NVarChar, 20, role),
                SqlHelper.Parameter("@studentId", SqlDbType.Int, 0, (object)studentId ?? DBNull.Value),
                SqlHelper.Parameter("@instructorId", SqlDbType.Int, 0, (object)instructorId ?? DBNull.Value),
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive),
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId)) > 0;
        }

        public bool SetActive(int userId, bool isActive)
        {
            if (!isActive)
            {
                DataRow row = GetById(userId);

                if (row != null &&
                    string.Equals(SqlHelper.AsString(row["Role"]), AcademicRules.RoleAdministrator, StringComparison.OrdinalIgnoreCase) &&
                    CountActiveAdministrators() <= 1)
                {
                    return false;
                }
            }

            return SqlHelper.Execute(
                "UPDATE dbo.Users SET IsActive = @isActive WHERE UserId = @userId",
                SqlHelper.Parameter("@isActive", SqlDbType.Bit, 0, isActive),
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId)) > 0;
        }

        public bool Delete(int userId)
        {
            DataRow row = GetById(userId);

            if (row == null)
            {
                return false;
            }

            if (string.Equals(SqlHelper.AsString(row["Role"]), AcademicRules.RoleAdministrator, StringComparison.OrdinalIgnoreCase) &&
                CountActiveAdministrators() <= 1)
            {
                return false;
            }

            return SqlHelper.Execute(
                "DELETE FROM dbo.Users WHERE UserId = @userId",
                SqlHelper.Parameter("@userId", SqlDbType.Int, 0, userId)) > 0;
        }
    }
}
