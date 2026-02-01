using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;
using EmployeeManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.UseCases;

public class CreateEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<CreateEmployeeUseCase> _logger;

    public CreateEmployeeUseCase(IEmployeeRepository repository, IPasswordHasher passwordHasher, ILogger<CreateEmployeeUseCase> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<CreateEmployeeOutput> ExecuteAsync(CreateEmployeeInput input, ERole currentUserRole)
    {
        _logger.LogInformation("Iniciando tentativa de criação de colaborador. Solicitante Role: {UserRole}, Alvo Role: {TargetRole}", currentUserRole, input.Role);

        if (input.Role > currentUserRole)
        {
            _logger.LogWarning("Tentativa de criação BLOQUEADA por hierarquia. Solicitante: {UserRole}, Alvo: {TargetRole}", currentUserRole, input.Role);
            throw new UnauthorizedAccessException($"ACESSO NEGADO: Um perfil {currentUserRole} não pode criar um perfil {input.Role}.");
        }

        var today = DateTime.Today;
        var age = today.Year - input.BirthDate.Year;
        if (input.BirthDate.Date > today.AddYears(-age)) age--;

        if (age < 18)
        {
            throw new BusinessException("O colaborador deve ser maior de idade (18+).");
        }

        var docExists = await _repository.ExistsAsync(input.DocNumber);
        if (docExists)
        {
            throw new BusinessException("Já existe um colaborador cadastrado com este número de documento (CPF).");
        }

        if (input.Phones == null || !input.Phones.Any())
            throw new BusinessException("É obrigatório informar pelo menos um número de telefone.");

        var phoneObjects = new List<Phone>();
        foreach (var phoneStr in input.Phones)
        {
            phoneObjects.Add(new Phone(phoneStr));
        }

        var passwordHash = _passwordHasher.Hash(input.Password);
        var email = new Email(input.Email);
        var docNumber = new DocNumber(input.DocNumber);

        var employee = new Employee(
            input.FirstName,
            input.LastName,
            email,
            docNumber,
            input.BirthDate,
            input.Role,
            passwordHash,
            phoneObjects,
            input.ManagerId
        );

        await _repository.CreateAsync(employee);
        _logger.LogInformation("Colaborador criado com sucesso! ID: {Id}, Email: {Email}", employee.Id, employee.Email.Address);

        return new CreateEmployeeOutput
        {
            Id = employee.Id
        };
    }
}