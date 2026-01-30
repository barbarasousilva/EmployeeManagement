using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.UseCases;

public class LoginUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<LoginUseCase> _logger;

    public LoginUseCase(IEmployeeRepository repository, IPasswordHasher passwordHasher, ITokenService tokenService, ILogger<LoginUseCase> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<LoginOutput> ExecuteAsync(LoginInput input)
    {
        var employee = await _repository.GetByEmailAsync(input.Email);

        if (employee == null)
        {
            _logger.LogWarning("Tentativa de login com e-mail inexistente: {Email}", input.Email);
            throw new BusinessException("Credenciais inválidas (Email ou senha incorretos).");
        }

        if (!_passwordHasher.Verify(input.Password, employee.PasswordHash))
        {
            _logger.LogWarning("Senha incorreta para o usuário: {Email}", input.Email);
            throw new BusinessException("Credenciais inválidas (Email ou senha incorretos).");
        }

        _logger.LogInformation("Usuário autenticado com sucesso: {Email} (Role: {Role})", employee.Email.Address, employee.Role);
        
        var token = _tokenService.GenerateToken(employee);

        return new LoginOutput
        {
            Token = token,
            UserRole = employee.Role.ToString()
        };
    }
}