using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

public class Employee : Entity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public DocNumber DocNumber { get; private set; }
    public DateTime BirthDate { get; private set; }
    public ERole Role { get; private set; }
    public string PasswordHash { get; private set; }
    public Guid? ManagerId { get; private set; }

    private readonly List<Phone> _phones = new();
    public IReadOnlyCollection<Phone> Phones => _phones.AsReadOnly();

    protected Employee() { }

    public Employee(
        string firstName,
        string lastName,
        Email email,
        DocNumber docNumber,
        DateTime birthDate,
        ERole role,
        string passwordHash,
        List<Phone> phones,
        Guid? managerId = null)
    {
        ValidateDomain(firstName, lastName, docNumber, passwordHash, phones, birthDate);

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DocNumber = docNumber;
        BirthDate = birthDate;
        Role = role;
        PasswordHash = passwordHash;
        ManagerId = managerId;
        _phones = phones;
    }

    private void ValidateDomain(string firstName, string lastName, DocNumber docNumber, string passwordHash, List<Phone> phones, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new Exception("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(lastName)) throw new Exception("Sobrenome é obrigatório.");
        if (docNumber is null) throw new Exception("Documento é obrigatório.");

        if (string.IsNullOrWhiteSpace(passwordHash)) throw new Exception("Hash da senha é obrigatório.");

        if (phones is null || !phones.Any())
            throw new Exception("É necessário informar pelo menos um telefone.");

        var age = DateTime.Now.Year - birthDate.Year;
        if (birthDate > DateTime.Now.AddYears(-age)) age--;
        if (age < 18) throw new Exception("O funcionário deve ser maior de idade.");
    }

    public void AddPhone(Phone phone)
    {
        _phones.Add(phone);
    }
    public void Update(
        string firstName,
        string lastName,
        Email email,
        DocNumber docNumber,
        DateTime birthDate,
        ERole role,
        Guid? managerId,
        List<Phone> phones)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DocNumber = docNumber;
        BirthDate = birthDate;
        Role = role;
        ManagerId = managerId;

        _phones.Clear();
        _phones.AddRange(phones);
    }
}