using Microsoft.Data.SqlClient;

namespace StudentCRM.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        // Constructor: gets connection string from appsettings.json
        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // Opens and returns a SQL connection
        public SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        // For SELECT queries - returns rows
        public SqlDataReader ExecuteReader(string sql, List<SqlParameter>? parameters = null)
        {
            SqlConnection conn = GetConnection();
            SqlCommand cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters.ToArray());

            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }

        // For INSERT, UPDATE, DELETE queries
        public int ExecuteNonQuery(string sql, List<SqlParameter>? parameters = null)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters.ToArray());

            return cmd.ExecuteNonQuery();
        }
    }
}