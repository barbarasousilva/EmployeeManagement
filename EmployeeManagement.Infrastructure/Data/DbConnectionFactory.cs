using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace EmployeeManagement.Infrastructure.Data;

public class DbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        return new NpgsqlConnection(connectionString);
    }
}