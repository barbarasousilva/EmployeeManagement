using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

public class Employee : Entity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public DocNumber DocNumber { get; private set; }
    public DateTime BirthDate { get; private set; }

    protected Employee() { }

    public Employee(string firstName, string lastName, Email email, DocNumber docNumber, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new Exception("Nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new Exception("Sobrenome é obrigatório.");

        if (docNumber is null)
            throw new Exception("Documento é obrigatório.");

        var age = DateTime.Now.Year - birthDate.Year;
        if (birthDate > DateTime.Now.AddYears(-age)) age--;

        if (age < 18)
            throw new Exception("O funcionário deve ser maior de idade.");

        FirstName = firstName;
        LastName = lastName;
        DocNumber = docNumber;
        Email = email;
        BirthDate = birthDate;
    }
}