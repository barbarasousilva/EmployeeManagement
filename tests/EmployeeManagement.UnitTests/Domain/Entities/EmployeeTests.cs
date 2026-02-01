using Xunit;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.UnitTests.Builders;
using FluentAssertions;

namespace EmployeeManagement.UnitTests.Domain.Entities;

public class EmployeeTests
{
    [Fact]
    public void Should_Create_Employee_When_Data_Is_Valid()
    {

        var employee = EmployeeBuilder.New().Build();

        employee.Should().NotBeNull();
        employee.Phones.Should().HaveCount(1);
    }

    [Fact]
    public void Should_Throw_Exception_When_Employee_Is_Minor()
    {
        var minorDate = DateTime.Now.AddYears(-17);

        Action action = () => EmployeeBuilder.New()
            .WithBirthDate(minorDate)
            .Build();

        action.Should().Throw<Exception>()
            .WithMessage("*maior de idade*");
    }

    [Fact]
    public void Should_Throw_Exception_When_Phone_List_Is_Empty()
    {
        Action action = () => EmployeeBuilder.New()
            .WithPhones(new List<Phone>())
            .Build();

        action.Should().Throw<Exception>()
            .WithMessage("*pelo menos um telefone*");
    }

    [Fact]
    public void Should_Add_Phone_Correctly()
    {
        var employee = EmployeeBuilder.New().Build();
        var newPhone = new Phone("11888888888");

        employee.AddPhone(newPhone);

        employee.Phones.Should().HaveCount(2);
        employee.Phones.Should().Contain(p => p.Number == "11888888888");
    }
}