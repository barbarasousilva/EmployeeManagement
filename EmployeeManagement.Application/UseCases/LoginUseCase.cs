using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;

namespace EmployeeManagement.Application.UseCases;

public class LoginUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginUseCase(IEmployeeRepository repository, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginOutput> ExecuteAsync(LoginInput input)
    {
        var employee = await _repository.GetByEmailAsync(input.Email);

        if (employee == null)
            throw new BusinessException("Credenciais inválidas (Email ou senha incorretos).");

        if (!_passwordHasher.Verify(input.Password, employee.PasswordHash))
            throw new BusinessException("Credenciais inválidas (Email ou senha incorretos).");

        var token = _tokenService.GenerateToken(employee);

        return new LoginOutput
        {
            Token = token,
            UserRole = employee.Role.ToString()
        };
    }
}