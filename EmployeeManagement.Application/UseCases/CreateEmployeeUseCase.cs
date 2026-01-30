using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.UseCases;

public class CreateEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateEmployeeUseCase(IEmployeeRepository repository, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<CreateEmployeeOutput> ExecuteAsync(CreateEmployeeInput input, ERole currentUserRole)
    {
        if (input.Role > currentUserRole)
        {
            throw new BusinessException($"Permissão insuficiente: Um perfil {currentUserRole} não pode criar um perfil {input.Role}.");
        }

        var docExists = await _repository.ExistsAsync(input.DocNumber);
        if (docExists)
        {
            throw new BusinessException("Já existe um funcionário cadastrado com este número de documento (CPF).");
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

        return new CreateEmployeeOutput
        {
            Id = employee.Id
        };
    }
}