using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Repositories;

public interface IEmployeeRepository
{
    Task<Guid> CreateAsync(Employee employee);
    Task<Employee?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(string docNumber);
    Task<IEnumerable<Employee>> GetAllAsync();
    Task UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(Guid id);
    Task<Employee?> GetByEmailAsync(string email);
}