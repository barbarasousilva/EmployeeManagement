using System.Data;
using Dapper;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Infrastructure.Data.TypeHandlers;

public class EmailTypeHandler : SqlMapper.TypeHandler<Email>
{
    public override void SetValue(IDbDataParameter parameter, Email value)
    {
        parameter.Value = value.Address;
    }

    public override Email Parse(object value)
    {
        return new Email(value.ToString());
    }
}

public class DocNumberTypeHandler : SqlMapper.TypeHandler<DocNumber>
{
    public override void SetValue(IDbDataParameter parameter, DocNumber value)
    {
        parameter.Value = value.Value;
    }

    public override DocNumber Parse(object value)
    {
        return new DocNumber(value.ToString());
    }
}