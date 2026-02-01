using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.UseCases;

public class UpdateEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly ILogger<UpdateEmployeeUseCase> _logger;

    public UpdateEmployeeUseCase(IEmployeeRepository repository, ILogger<UpdateEmployeeUseCase> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task ExecuteAsync(UpdateEmployeeInput input, ERole currentUserRole)
    {
        var employee = await _repository.GetByIdAsync(input.Id);

        if (employee == null)
        {
            throw new KeyNotFoundException("Colaborador não encontrado.");
        }

        if (employee.Role > currentUserRole)
        {
            _logger.LogWarning("Tentativa de edição negada: {UserRole} tentou editar superior {TargetRole}", currentUserRole, employee.Role);
            throw new UnauthorizedAccessException("ACESSO NEGADO: Você não tem permissão para editar um colaborador de nível superior.");
        }

        if (input.Role > currentUserRole)
        {
            _logger.LogWarning("Tentativa de edição negada: {UserRole} tentou editar {TargetRole}", currentUserRole, employee.Role);
            throw new UnauthorizedAccessException($"ACESSO NEGADO: Um perfil {currentUserRole} não pode promover alguém para {input.Role}.");
        }

        if (input.DocNumber != employee.DocNumber.Value)
        {
            var docExists = await _repository.ExistsAsync(input.DocNumber);
            if (docExists)
                throw new BusinessException("Já existe outro colaborador com este CPF.");
        }

        var email = new Email(input.Email);
        var docNumber = new DocNumber(input.DocNumber);
        var phones = input.Phones.Select(p => new Phone(p)).ToList();

        employee.Update(
            input.FirstName,
            input.LastName,
            email,
            docNumber,
            input.BirthDate,
            input.Role,
            input.ManagerId,
            phones
        );

        await _repository.UpdateAsync(employee);
        _logger.LogInformation("Colaborador {Id} atualizado por {UserRole}", input.Id, currentUserRole);
    }
}