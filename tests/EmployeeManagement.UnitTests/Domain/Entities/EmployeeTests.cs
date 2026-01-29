using Xunit;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using FluentAssertions;

namespace EmployeeManagement.UnitTests.Domain.Entities;

public class EmployeeTests
{
    private readonly string _validDoc = "36337184009";
    private readonly string _validEmail = "teste@empresa.com";

    [Fact]
    public void Should_Create_Employee_When_Age_Is_18()
    {
        var birthDate = DateTime.Now.AddYears(-18);
        var email = new Email(_validEmail);
        var doc = new DocNumber(_validDoc);

        var employee = new Employee("Barbara", "Silva", email, doc, birthDate);

        employee.Should().NotBeNull();
        employee.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Should_Throw_Exception_When_Employee_Is_Minor()
    {
        var birthDate = DateTime.Now.AddYears(-17).AddDays(1);
        var email = new Email(_validEmail);
        var doc = new DocNumber(_validDoc);

        Action action = () => new Employee("Junior", "Dev", email, doc, birthDate);

        action.Should().Throw<Exception>()
            .WithMessage("*maior de idade*");
    }
}