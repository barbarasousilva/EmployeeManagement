using EmployeeManagement.Application.DTOs;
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

public class UpdateEmployeeUseCaseTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<ILogger<UpdateEmployeeUseCase>> _loggerMock;
    private readonly UpdateEmployeeUseCase _useCase;

    public UpdateEmployeeUseCaseTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _loggerMock = new Mock<ILogger<UpdateEmployeeUseCase>>();
        _useCase = new UpdateEmployeeUseCase(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact(DisplayName = "Deve BLOQUEAR edição se usuário tentar alterar perfil superior ao seu")]
    public async Task ExecuteAsync_ShouldThrowException_WhenUserEditsSuperior()
    {
        var currentUserRole = ERole.Manager;
        var targetId = Guid.NewGuid();

        var existingEmployee = new Employee("Chefe", "Supremo", new Email("chefe@mail.com"), new DocNumber("31180462017"), DateTime.Now.AddYears(-30), ERole.Director, "hash", new List<Phone> { new Phone("11999999999") }, null);

        _repositoryMock.Setup(x => x.GetByIdAsync(targetId)).ReturnsAsync(existingEmployee);

        var input = new UpdateEmployeeInput { Id = targetId, Role = ERole.Director };

        await _useCase.Invoking(x => x.ExecuteAsync(input, currentUserRole))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*nível superior*");
    }

    [Fact(DisplayName = "Deve BLOQUEAR promoção para cargo maior que o do solicitante")]
    public async Task ExecuteAsync_ShouldThrowException_WhenUserPromotesAboveSelf()
    {
        var currentUserRole = ERole.Manager;
        var targetId = Guid.NewGuid();

        var existingEmployee = new Employee("Dev", "Junior", new Email("dev@mail.com"), new DocNumber("70167065084"), DateTime.Now.AddYears(-30), ERole.Employee, "hash", new List<Phone> { new Phone("11999999999") }, null);

        _repositoryMock.Setup(x => x.GetByIdAsync(targetId)).ReturnsAsync(existingEmployee);

        var input = new UpdateEmployeeInput
        {
            Id = targetId,
            Role = ERole.Director,
            FirstName = "Dev",
            LastName = "Promovido",
            Email = "dev@mail.com",
            DocNumber = "70167065084",
            Phones = new List<string> { "11999999999" }
        };

        await _useCase.Invoking(x => x.ExecuteAsync(input, currentUserRole))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*não pode promover alguém para*");
    }

    [Fact(DisplayName = "Deve ATUALIZAR com sucesso se regras forem respeitadas")]
    public async Task ExecuteAsync_ShouldUpdate_WhenRulesAreMet()
    {
        var currentUserRole = ERole.Director;
        var targetId = Guid.NewGuid();

        var existingEmployee = new Employee("Dev", "Junior", new Email("dev@mail.com"), new DocNumber("70167065084"), DateTime.Now.AddYears(-30), ERole.Employee, "hash", new List<Phone> { new Phone("11999999999") }, null);

        _repositoryMock.Setup(x => x.GetByIdAsync(targetId)).ReturnsAsync(existingEmployee);
        _repositoryMock.Setup(x => x.ExistsAsync(It.IsAny<string>())).ReturnsAsync(false);

        var input = new UpdateEmployeeInput
        {
            Id = targetId,
            Role = ERole.Manager,
            FirstName = "Dev",
            LastName = "Senior",
            Email = "dev@mail.com",
            DocNumber = "70167065084",
            Phones = new List<string> { "11999999999" }
        };

        await _useCase.ExecuteAsync(input, currentUserRole);

        _repositoryMock.Verify(x => x.UpdateAsync(It.Is<Employee>(e => e.Role == ERole.Manager)), Times.Once);
    }
}