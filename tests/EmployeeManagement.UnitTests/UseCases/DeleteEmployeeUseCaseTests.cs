using EmployeeManagement.Application.UseCases;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EmployeeManagement.UnitTests.UseCases;

public class DeleteEmployeeUseCaseTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<ILogger<DeleteEmployeeUseCase>> _loggerMock;
    private readonly DeleteEmployeeUseCase _useCase;

    public DeleteEmployeeUseCaseTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _loggerMock = new Mock<ILogger<DeleteEmployeeUseCase>>();
        _useCase = new DeleteEmployeeUseCase(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact(DisplayName = "Deve BLOQUEAR exclusão de perfil superior")]
    public async Task ExecuteAsync_ShouldThrowException_WhenDeletingSuperior()
    {
        var currentUserRole = ERole.Manager;
        var targetId = Guid.NewGuid();

        var targetEmployee = new Employee("Chefe", "Supremo", new Email("a@a.com"), new DocNumber("17213813099"), DateTime.Now.AddYears(-30), ERole.Director, "pw", new List<Phone> { new Phone("11999999999") }, null);

        _repositoryMock.Setup(x => x.GetByIdAsync(targetId)).ReturnsAsync(targetEmployee);

        await _useCase.Invoking(x => x.ExecuteAsync(targetId, currentUserRole))
            .Should().ThrowAsync<BusinessException>()
            .WithMessage("*não pode excluir um perfil*");

        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact(DisplayName = "Deve EXCLUIR com sucesso perfil inferior")]
    public async Task ExecuteAsync_ShouldDelete_WhenTargetIsInferior()
    {
        var currentUserRole = ERole.Manager;
        var targetId = Guid.NewGuid();

        var targetEmployee = new Employee("Dev", "Junior", new Email("a@a.com"), new DocNumber("25892575039"), DateTime.Now.AddYears(-30), ERole.Employee, "pw", new List<Phone> { new Phone("11999999999") }, null);

        _repositoryMock.Setup(x => x.GetByIdAsync(targetId)).ReturnsAsync(targetEmployee);

        await _useCase.ExecuteAsync(targetId, currentUserRole);

        // Assert
        _repositoryMock.Verify(x => x.DeleteAsync(targetId), Times.Once);
    }
}