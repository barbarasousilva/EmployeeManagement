using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Services;

public interface ITokenService
{
    string GenerateToken(Employee employee);
}