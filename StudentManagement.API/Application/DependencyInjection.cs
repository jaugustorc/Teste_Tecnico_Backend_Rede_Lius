using FluentValidation;
using StudentManagement.API.Application.Services;

namespace StudentManagement.API.Application;

/// <summary>
/// Classe responsável por configurar a injeção de dependências da camada de aplicação
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da camada de aplicação ao container de DI
    /// </summary>
    /// <param name="services">Coleção de serviços</param>
    /// <returns>Coleção de serviços atualizada</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registro dos serviços de aplicação
        services.AddScoped<AddStudentService>();
        services.AddScoped<GetAllStudentsService>();
        services.AddScoped<GetStudentByIdService>();
        services.AddScoped<DeleteStudentService>();

        // Registro dos validadores do FluentValidation
        services.AddValidatorsFromAssemblyContaining<AddStudentService>();

        return services;
    }
}
