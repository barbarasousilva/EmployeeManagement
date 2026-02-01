using Dapper;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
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

    public async Task<Employee?> GetByIdAsync(Guid id)
    {
        using var db = _dbConnectionFactory.CreateConnection();

        var sql = @"
            SELECT * FROM Employees WHERE Id = @Id;
            SELECT * FROM EmployeePhones WHERE EmployeeId = @Id;
        ";

        using var multi = await db.QueryMultipleAsync(sql, new { Id = id });

        var employee = await multi.ReadSingleOrDefaultAsync<Employee>();

        if (employee != null)
        {
            var phones = await multi.ReadAsync<dynamic>();
            foreach (var phoneRow in phones)
            {
                string number = phoneRow.phonenumber;
                employee.AddPhone(new Phone(number));
            }
        }

        return employee;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        using var db = _dbConnectionFactory.CreateConnection();

        var sql = @"
        SELECT e.*, p.PhoneNumber
        FROM Employees e
        LEFT JOIN EmployeePhones p ON e.Id = p.EmployeeId
    ";

        var employeeDictionary = new Dictionary<Guid, Employee>();

        var employees = await db.QueryAsync<Employee, string, Employee>(
            sql,
            (employee, phoneNumber) =>
            {
                if (!employeeDictionary.TryGetValue(employee.Id, out var currentEmployee))
                {
                    currentEmployee = employee;
                    employeeDictionary.Add(currentEmployee.Id, currentEmployee);
                }

                if (!string.IsNullOrEmpty(phoneNumber))
                {
                    currentEmployee.AddPhone(new Phone(phoneNumber));
                }

                return currentEmployee;
            },
            splitOn: "PhoneNumber"
        );

        return employeeDictionary.Values;
    }

    public async Task UpdateAsync(Employee employee)
    {
        using var db = _dbConnectionFactory.CreateConnection();
        db.Open();
        using var transaction = db.BeginTransaction();

        try
        {
            var sql = @"
                UPDATE Employees 
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    Email = @Email,
                    DocNumber = @DocNumber,
                    BirthDate = @BirthDate,
                    Role = @Role,
                    ManagerId = @ManagerId
                WHERE Id = @Id";

            await db.ExecuteAsync(sql, new
            {
                employee.Id,
                employee.FirstName,
                employee.LastName,
                Email = employee.Email.Address,
                DocNumber = employee.DocNumber.Value,
                employee.BirthDate,
                employee.Role,
                employee.ManagerId
            }, transaction);

            await db.ExecuteAsync("DELETE FROM EmployeePhones WHERE EmployeeId = @Id", new { employee.Id }, transaction);

            var sqlPhone = @"INSERT INTO EmployeePhones (EmployeeId, PhoneNumber) VALUES (@EmployeeId, @PhoneNumber)";
            foreach (var phone in employee.Phones)
            {
                await db.ExecuteAsync(sqlPhone, new { EmployeeId = employee.Id, PhoneNumber = phone.Number }, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var db = _dbConnectionFactory.CreateConnection();

        var rowsAffected = await db.ExecuteAsync("DELETE FROM Employees WHERE Id = @Id", new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<Employee?> GetByEmailAsync(string email)
    {
        using var db = _dbConnectionFactory.CreateConnection();
        var sql = "SELECT * FROM Employees WHERE Email = @Email";

        var employee = await db.QuerySingleOrDefaultAsync<Employee>(sql, new { Email = email });

        return employee;
    }
}