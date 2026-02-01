using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Repositories;
using EmployeeManagement.Domain.Services;
using EmployeeManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.API.Seed;

public class DbSeeder
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        IEmployeeRepository repository,
        IPasswordHasher passwordHasher,
        ILogger<DbSeeder> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        int maxRetries = 5;
        int delaySeconds = 2;
        int attempt = 0;

        while (attempt < maxRetries)
        {
            try
            {
                attempt++;

                var existingAdmin = await _repository.GetByEmailAsync("admin@empresa.com");

                if (existingAdmin != null)
                {
                    _logger.LogInformation("SEED: O Usuário Admin já existe.");
                    return;
                }

                _logger.LogInformation("SEED: Criando usuário Admin padrão...");

                var email = new Email("admin@empresa.com");
                var doc = new DocNumber("35639859016");
                var phones = new List<Phone> { new Phone("11999999999") };
                var passwordHash = _passwordHasher.Hash("SenhaForte@123");

                var admin = new Employee(
                    firstName: "Admin",
                    lastName: "Sistema",
                    email: email,
                    docNumber: doc,
                    birthDate: new DateTime(1990, 1, 1),
                    role: ERole.Director,
                    passwordHash: passwordHash,
                    phones: phones,
                    managerId: null
                );

                await _repository.CreateAsync(admin);

                _logger.LogInformation("SEED: Usuário Admin criado com sucesso!");
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"SEED: Tentativa {attempt}/{maxRetries} falhou. O banco ainda pode estar indisponível. Erro: {ex.Message}");

                if (attempt == maxRetries)
                {
                    _logger.LogError(ex, "SEED: Falha crítica após todas as tentativas.");
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                }
            }
        }
    }
}