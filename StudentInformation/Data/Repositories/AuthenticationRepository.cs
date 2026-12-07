using System.Data;
using System.Data.SqlClient;

namespace StudentInformation.Data.Repositories
{
    /// <summary>
    /// Handles authentication queries against the StudentInformation table.
    /// </summary>
    internal sealed class AuthenticationRepository
    {
        public bool ValidateCredentials(string email, string password)
        {
            const string query =
                "SELECT COUNT(*) FROM StudentInformation WHERE Email = @email AND Password = @password";

            using (SqlConnection connection = Database.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@email", SqlDbType.NVarChar, 255).Value = email ?? string.Empty;
                command.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = password ?? string.Empty;

                connection.Open();
                int matchCount = (int)command.ExecuteScalar();

                return matchCount > 0;
            }
        }
    }
}
