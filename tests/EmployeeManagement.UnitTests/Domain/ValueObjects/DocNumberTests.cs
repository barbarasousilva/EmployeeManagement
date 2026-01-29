using Xunit;
using EmployeeManagement.Domain.ValueObjects;
using FluentAssertions;

namespace EmployeeManagement.UnitTests.Domain.ValueObjects;

public class DocNumberTests
{
    [Theory]
    [InlineData("36337184009")]
    [InlineData("123.456.789-09")]
    public void Should_Create_DocNumber_When_CPF_Is_Valid(string validCpf)
    {
        var docNumber = new DocNumber(validCpf);
        docNumber.Should().NotBeNull();
        docNumber.Value.Should().HaveLength(11);
        docNumber.Value.Should().NotContain(".");
    }

    [Fact]
    public void Should_Throw_Exception_When_CPF_Is_Empty()
    {
        Action action = () => new DocNumber("");

        action.Should().Throw<Exception>()
            .WithMessage("*vazio*");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("111.111.111-11")]
    [InlineData("123.456.789-00")]
    public void Should_Throw_Exception_When_CPF_Is_Invalid_Format(string invalidCpf)
    {
        Action action = () => new DocNumber(invalidCpf);

        action.Should().Throw<Exception>()
            .WithMessage("*inválido*");
    }
}