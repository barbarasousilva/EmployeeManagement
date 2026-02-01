using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.UseCases;

public class DeleteEmployeeUseCase
{
    private readonly IEmployeeRepository _repository;
    private readonly ILogger<DeleteEmployeeUseCase> _logger;

    public DeleteEmployeeUseCase(IEmployeeRepository repository, ILogger<DeleteEmployeeUseCase> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid id, ERole currentUserRole)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
        {
            throw new KeyNotFoundException("Colaborador não encontrado.");
        }

        if (employee.Role > currentUserRole)
        {
            _logger.LogWarning("Tentativa de EXCLUSÃO negada: {UserRole} tentou deletar {TargetRole}", currentUserRole, employee.Role);
            throw new UnauthorizedAccessException($"ACESSO NEGADO: Um perfil {currentUserRole} não pode excluir um perfil {employee.Role}.");
        }

        await _repository.DeleteAsync(id);
        _logger.LogInformation("Colaborador {Id} ({Role}) EXCLUÍDO por {UserRole}", id, employee.Role, currentUserRole);
    }
}