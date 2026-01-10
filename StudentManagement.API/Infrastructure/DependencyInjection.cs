using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Domain.Interfaces;
using StudentManagement.API.Infrastructure.Data;
using StudentManagement.API.Infrastructure.Repositories;
using StudentManagement.API.Infrastructure.Services;

namespace StudentManagement.API.Infrastructure;

/// <summary>
/// Classe responsável por configurar a injeção de dependências da camada de infraestrutura
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da camada de infraestrutura ao container de DI
    /// </summary>
    /// <param name="services">Coleção de serviços</param>
    /// <param name="configuration">Configurações da aplicação</param>
    /// <returns>Coleção de serviços atualizada</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Configuração do DbContext com SQL Server
        string connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    // Habilita retry automático em caso de falha transitória
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    
                    // Timeout de comando
                    sqlOptions.CommandTimeout(30);
                }));

        // Registro dos repositórios
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Registro dos serviços
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
