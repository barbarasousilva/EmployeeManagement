using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.UnitTests.Builders;

public class EmployeeBuilder
{
    private string _firstName = "Barbara";
    private string _lastName = "Silva";
    private Email _email = new Email("barbara@example.com");
    private DocNumber _docNumber = new DocNumber("36337184009");
    private DateTime _birthDate = DateTime.Now.AddYears(-25);
    private ERole _role = ERole.Employee;
    private string _passwordHash = "hash_seguro_123";
    private List<Phone> _phones = new() { new Phone("11999999999") };
    private Guid? _managerId = null;

    public static EmployeeBuilder New() => new EmployeeBuilder();

    public EmployeeBuilder WithName(string first, string last)
    {
        _firstName = first;
        _lastName = last;
        return this;
    }

    public EmployeeBuilder WithRole(ERole role)
    {
        _role = role;
        return this;
    }

    public EmployeeBuilder WithBirthDate(DateTime date)
    {
        _birthDate = date;
        return this;
    }

    public EmployeeBuilder WithPhones(List<Phone> phones)
    {
        _phones = phones;
        return this;
    }

    public Employee Build()
    {
        return new Employee(
            _firstName,
            _lastName,
            _email,
            _docNumber,
            _birthDate,
            _role,
            _passwordHash,
            _phones,
            _managerId
        );
    }
}