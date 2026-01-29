using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.DTOs;

public class EmployeeOutput
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string DocNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public int Role { get; set; }
    public List<string> Phones { get; set; } = new();

    public EmployeeOutput(Employee employee)
    {
        Id = employee.Id;
        FirstName = employee.FirstName;
        LastName = employee.LastName;
        Email = employee.Email.Address;
        DocNumber = employee.DocNumber.Value;
        BirthDate = employee.BirthDate;
        Role = (int)employee.Role;
        Phones = employee.Phones.Select(p => p.Number).ToList();
    }
}