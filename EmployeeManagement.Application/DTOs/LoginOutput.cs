namespace EmployeeManagement.Application.DTOs;

public class LoginOutput
{
    public string Token { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
}