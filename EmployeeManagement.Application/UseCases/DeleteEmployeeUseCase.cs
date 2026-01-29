using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;

namespace EmployeeManagement.Application.UseCases;

public class DeleteEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeUseCase(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Guid id, ERole currentUserRole)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee == null)
        {
            throw new BusinessException("Funcionário não encontrado.");
        }
        if (employee.Role > currentUserRole)
        {
            throw new BusinessException($"Permissão insuficiente: Um perfil {currentUserRole} não pode excluir um perfil {employee.Role}.");
        }

        await _repository.DeleteAsync(id);
    }
}