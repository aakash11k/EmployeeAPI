using Dapper;
using EmployeeAPI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
namespace EmployeeAPI.Data
{
    public class EmployeeRepository
    {
        private readonly EmployeeDbContext _context;
        private readonly string _connectionString;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public EmployeeRepository(EmployeeDbContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<Employee>("SELECT * FROM Employees");
        }

        public async Task<int> CreateEmployeesAsync(Employee employee)
        {
            await _semaphore.WaitAsync();
            try
            {
                var query = @"INSERT INTO EMPLOYEES(NAME,EMAIL,DEPARTMENT) VALUES(@Name,@Email,@Department);SELECT CAST(SCOPE_IDENTITY() as int)";
                using var connection = CreateConnection();
                return await connection.ExecuteScalarAsync<int>(query, employee);
            }
            finally
            {
                _semaphore.Release();
            }
        }
        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _semaphore.WaitAsync();
            try
            {
                var query = @"UPDATE Employees SET Name=@Name,Email=@Email,Department=@Department WHERE Id=@Id";
                using var connection = CreateConnection();
                await connection.ExecuteAsync(query, employee);
            }
            finally
            {
                _semaphore.Release();
            }
        }
        public async Task DeleteEmployeeAsync(int id)
        {
            await _semaphore.WaitAsync();
            try
            {
                var query = "DELETE FROM Employees WHERE Id=@Id";
                using var connection = CreateConnection();
                await connection.ExecuteAsync(query, new { Id = id });
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
