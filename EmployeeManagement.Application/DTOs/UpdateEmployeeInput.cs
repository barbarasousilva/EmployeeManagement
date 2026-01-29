using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs;

public class UpdateEmployeeInput
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DocNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public ERole Role { get; set; }
    public Guid? ManagerId { get; set; }
    public List<string> Phones { get; set; } = new();
}