using System.Text.RegularExpressions;

namespace EmployeeManagement.Domain.ValueObjects;

public record Phone
{
    public string Number { get; }

    private const string Pattern = @"^\+?[1-9]\d{1,14}$";

    public Phone(string number)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new Exception("Telefone obrigatório.");

        if (!Regex.IsMatch(number, @"^\d+$") || number.Length < 8)
            throw new Exception("Telefone inválido.");

        Number = number;
    }

    public static implicit operator string(Phone phone) => phone.Number;
}