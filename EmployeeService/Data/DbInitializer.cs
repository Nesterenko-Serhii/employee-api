using System;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeService.Data
{
    public static class DbInitializer
    {
        private static bool _initialized;
        private static readonly object _lock = new object();

        public static void EnsureInitialized()
        {
            if (_initialized)
                return;
            lock (_lock)
            {
                if (_initialized)
                    return;
                EnsureDatabase();
                using (var connection = new SqlConnection(DbConnectionString.Get()))
                {
                    connection.Open();
                    EnsureTable(connection);
                    if (IsEmpty(connection))
                        Seed(connection);
                }
                _initialized = true;
            }
        }

        private static void EnsureDatabase()
        {
            var cs = DbConnectionString.Get();
            var builder = new SqlConnectionStringBuilder(cs);
            var dbName = builder.InitialCatalog;
            if (string.IsNullOrEmpty(dbName) || dbName.Equals("master", StringComparison.OrdinalIgnoreCase))
                return;
            builder.InitialCatalog = "master";
            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(
                    $"IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'{dbName.Replace("'", "''")}') CREATE DATABASE [{dbName.Replace("]", "]]")}]",
                    connection))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void EnsureTable(SqlConnection connection)
        {
            const string sql = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employee')
CREATE TABLE Employee (
    ID int PRIMARY KEY,
    Name varchar(100) NOT NULL,
    ManagerID int NULL,
    [Enable] bit NOT NULL DEFAULT 1
)";
            using (var cmd = new SqlCommand(sql, connection))
                cmd.ExecuteNonQuery();
        }

        private static bool IsEmpty(SqlConnection connection)
        {
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Employee", connection))
            {
                var count = (int)cmd.ExecuteScalar();
                return count == 0;
            }
        }

        private static void Seed(SqlConnection connection)
        {
            const string sql = @"
INSERT INTO Employee (ID, Name, ManagerID, [Enable]) VALUES
(1, 'Andrey', NULL, 1),
(2, 'Alexey', 1, 1),
(3, 'Roman', 2, 1),
(4, 'Sergey', 2, 1),
(5, 'Dmitry', 1, 1),
(6, 'Olga', 5, 1),
(7, 'Ivan', 5, 0),
(8, 'Maria', 3, 1),
(9, 'Pavel', 3, 1)";
            using (var cmd = new SqlCommand(sql, connection))
                cmd.ExecuteNonQuery();
        }
    }
}
