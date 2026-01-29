using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.UseCases;

public class UpdateEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeUseCase(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(UpdateEmployeeInput input, ERole currentUserRole)
    {
        var employee = await _repository.GetByIdAsync(input.Id);
        if (employee == null)
        {
            throw new BusinessException("Funcionário não encontrado.");
        }

        if (input.Role > currentUserRole)
        {
            throw new BusinessException($"Permissão insuficiente: Um perfil {currentUserRole} não pode promover alguém para {input.Role}.");
        }

        if (input.DocNumber != employee.DocNumber.Value)
        {
            var docExists = await _repository.ExistsAsync(input.DocNumber);
            if (docExists)
                throw new BusinessException("Já existe outro funcionário com este CPF.");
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

        // 5. Salva
        await _repository.UpdateAsync(employee);
    }
}