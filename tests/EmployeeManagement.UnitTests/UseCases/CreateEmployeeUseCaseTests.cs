using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.UseCases;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EmployeeManagement.UnitTests.UseCases;

public class CreateEmployeeUseCaseTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ILogger<CreateEmployeeUseCase>> _loggerMock;
    private readonly CreateEmployeeUseCase _useCase;

    public CreateEmployeeUseCaseTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _loggerMock = new Mock<ILogger<CreateEmployeeUseCase>>();

        _useCase = new CreateEmployeeUseCase(
            _repositoryMock.Object,
            _passwordHasherMock.Object,
            _loggerMock.Object
        );
    }

    [Fact(DisplayName = "Deve BLOQUEAR criação se o cargo do novo usuário for maior que o do solicitante")]
    public async Task ExecuteAsync_ShouldThrowException_WhenHierarchyIsViolated()
    {

        var currentUserRole = ERole.Manager;
        var input = new CreateEmployeeInput
        {
            Role = ERole.Director,
            FirstName = "Teste",
            LastName = "Hierarquia",
            Email = "teste@email.com",
            DocNumber = "93369350033",
            Phones = new List<string> { "11999999999" },
            Password = "Senha123"
        };

        await _useCase.Invoking(x => x.ExecuteAsync(input, currentUserRole))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*não pode criar um perfil*");

        _repositoryMock.Verify(x => x.CreateAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact(DisplayName = "Deve BLOQUEAR criação se o CPF já existir no banco")]
    public async Task ExecuteAsync_ShouldThrowException_WhenDocNumberExists()
    {
        var currentUserRole = ERole.Director;
        var input = new CreateEmployeeInput
        {
            Role = ERole.Employee,
            DocNumber = "93369350033",
            FirstName = "Teste",
            LastName = "Duplicado",
            Email = "teste@email.com",
            Phones = new List<string> { "11999999999" },
            Password = "Senha123"
        };

        _repositoryMock.Setup(x => x.ExistsAsync(input.DocNumber)).ReturnsAsync(true);

        await _useCase.Invoking(x => x.ExecuteAsync(input, currentUserRole))
            .Should().ThrowAsync<BusinessException>()
            .WithMessage("*Já existe um colaborador cadastrado com este número de documento*");

        _repositoryMock.Verify(x => x.CreateAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact(DisplayName = "Deve BLOQUEAR criação se a lista de telefones estiver vazia")]
    public async Task ExecuteAsync_ShouldThrowException_WhenPhonesAreMissing()
    {
        var currentUserRole = ERole.Director;
        var input = new CreateEmployeeInput
        {
            Role = ERole.Employee,
            Phones = new List<string>(),
            FirstName = "Sem",
            LastName = "Telefone",
            Email = "sem@fone.com",
            DocNumber = "12345678900",
            Password = "123"
        };

        await _useCase.Invoking(x => x.ExecuteAsync(input, currentUserRole))
            .Should().ThrowAsync<BusinessException>()
            .WithMessage("*obrigatório informar pelo menos um número de telefone*");
    }

    [Fact(DisplayName = "Deve CRIAR colaborador com sucesso quando todas as regras forem atendidas")]
    public async Task ExecuteAsync_ShouldCreateEmployee_WhenDataIsValid()
    {
        var currentUserRole = ERole.Director;
        var input = new CreateEmployeeInput
        {
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria@empresa.com",
            DocNumber = "46628694046",
            BirthDate = new DateTime(1990, 1, 1),
            Role = ERole.Manager,
            Password = "SenhaForte123!",
            Phones = new List<string> { "11987654321" },
            ManagerId = Guid.NewGuid()
        };

        _repositoryMock.Setup(x => x.ExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _passwordHasherMock.Setup(x => x.Hash(input.Password)).Returns("hashed_password");

        var result = await _useCase.ExecuteAsync(input, currentUserRole);

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();

        _repositoryMock.Verify(x => x.CreateAsync(It.Is<Employee>(e =>
            e.FirstName == input.FirstName &&
            e.Email.Address == input.Email &&
            e.PasswordHash == "hashed_password"
        )), Times.Once);
    }
}