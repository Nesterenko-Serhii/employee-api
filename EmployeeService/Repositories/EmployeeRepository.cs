using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using EmployeeService.Data;
using EmployeeService.Models;

namespace EmployeeService.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString = DbConnectionString.Get();

        public async Task<Employee> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            const string sql = "SELECT ID, Name, ManagerID, [Enable] FROM Employee WHERE ID = @id";
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (!await reader.ReadAsync(cancellationToken))
                            return null;
                        return Map(reader);
                    }
                }
            }
        }

        public async Task<IReadOnlyList<Employee>> GetSubordinatesAsync(int managerId, CancellationToken cancellationToken)
        {
            const string sql = "SELECT ID, Name, ManagerID, [Enable] FROM Employee WHERE ManagerID = @managerId";
            var list = new List<Employee>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@managerId", managerId);
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                            list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        public async Task SetEnableAsync(int id, bool enable, CancellationToken cancellationToken)
        {
            const string sql = "UPDATE Employee SET [Enable] = @enable WHERE ID = @id";
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync(cancellationToken);
                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@enable", enable);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        private static Employee Map(SqlDataReader reader)
        {
            return new Employee
            {
                ID = reader.GetInt32(0),
                Name = reader.GetString(1),
                ManagerID = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                Enable = reader.GetBoolean(3)
            };
        }
    }
}
