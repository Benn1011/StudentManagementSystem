using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem.Database
{
    internal static class DbConnection
    {
        private static readonly string _connectionString;

        static DbConnection()
        {
            var config = ConfigurationManager.ConnectionStrings["StudentManagementDB"];
            _connectionString = config != null ? config.ConnectionString : @"Data Source=.\SQLEXPRESS;Initial Catalog=StudentManagementDB;Integrated Security=True";
        }

        /// <summary>
        /// Creates and returns a new SqlConnection. Caller is responsible for opening and disposing.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
