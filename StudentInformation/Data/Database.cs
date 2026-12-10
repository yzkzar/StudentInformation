using System.Configuration;
using Microsoft.Data.SqlClient;

namespace StudentInformation.Data
{
    /// <summary>
    /// Creates SQL Server connections using the connection string configured in App.config.
    /// </summary>
    internal static class Database
    {
        public const string ConnectionStringName = "StudentInformation";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];

                if (settings == null)
                {
                    throw new ConfigurationErrorsException(
                        string.Format("Connection string '{0}' was not found in App.config.", ConnectionStringName));
                }

                return settings.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
