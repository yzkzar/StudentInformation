using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentInformation.Data
{
    /// <summary>
    /// Small ADO.NET helper so repositories do not repeat connection and
    /// command boilerplate. Every command uses parameters supplied by callers.
    /// </summary>
    internal static class SqlHelper
    {
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                return Query(connection, null, sql, parameters);
            }
        }

        public static DataTable Query(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                AddParameters(command, parameters);

                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                return Execute(connection, null, sql, parameters);
            }
        }

        public static int Execute(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                AddParameters(command, parameters);

                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                return command.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        public static SqlParameter Parameter(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter Parameter(string name, SqlDbType type, int size, object value)
        {
            SqlParameter parameter = new SqlParameter(name, type, size);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        public static int AsInt(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        public static int? AsNullableInt(object value)
        {
            return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
        }

        public static decimal? AsNullableDecimal(object value)
        {
            return value == null || value == DBNull.Value ? (decimal?)null : Convert.ToDecimal(value);
        }

        public static DateTime? AsNullableDate(object value)
        {
            return value == null || value == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(value);
        }

        public static string AsString(object value)
        {
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        public static DataTable EmptyTable()
        {
            return new DataTable();
        }

        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (SqlParameter parameter in parameters)
            {
                if (parameter != null)
                {
                    command.Parameters.Add(parameter);
                }
            }
        }
    }
}
