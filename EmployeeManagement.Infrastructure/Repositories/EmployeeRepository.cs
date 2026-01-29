using Dapper;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Infrastructure.Data;

namespace EmployeeManagement.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DbConnectionFactory _dbConnectionFactory;

    public EmployeeRepository(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<Guid> CreateAsync(Employee employee)
    {
        using var db = _dbConnectionFactory.CreateConnection();
        db.Open();

        using var transaction = db.BeginTransaction();

        try
        {
            var sqlEmployee = @"
                INSERT INTO Employees (
                    Id, FirstName, LastName, Email, DocNumber, 
                    BirthDate, Role, PasswordHash, ManagerId, CreatedAt
                ) VALUES (
                    @Id, @FirstName, @LastName, @Email, @DocNumber, 
                    @BirthDate, @Role, @PasswordHash, @ManagerId, @CreatedAt
                )";

            await db.ExecuteAsync(sqlEmployee, new
            {
                employee.Id,
                employee.FirstName,
                employee.LastName,
                Email = employee.Email.Address,
                DocNumber = employee.DocNumber.Value,
                employee.BirthDate,
                employee.Role,
                employee.PasswordHash,
                employee.ManagerId,
                CreatedAt = DateTime.UtcNow
            }, transaction);

            var sqlPhone = @"INSERT INTO EmployeePhones (EmployeeId, PhoneNumber) VALUES (@EmployeeId, @PhoneNumber)";

            foreach (var phone in employee.Phones)
            {
                await db.ExecuteAsync(sqlPhone, new
                {
                    EmployeeId = employee.Id,
                    PhoneNumber = phone.Number
                }, transaction);
            }

            transaction.Commit();

            return employee.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> ExistsAsync(string docNumber)
    {
        using var db = _dbConnectionFactory.CreateConnection();
        var exists = await db.ExecuteScalarAsync<bool>(
            "SELECT COUNT(1) FROM Employees WHERE DocNumber = @DocNumber",
            new { DocNumber = docNumber });

        return exists;
    }

    public Task<Employee?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Employee>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
}