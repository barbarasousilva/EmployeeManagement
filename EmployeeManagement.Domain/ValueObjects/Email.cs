namespace EmployeeManagement.Domain.ValueObjects;

public record Email
{
    public string Address { get; }
    public Email(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || !address.Contains("@"))
            throw new ArgumentException("E-mail inválido.", nameof(address));
        Address = address;
    }
    public override string ToString() => Address;
}