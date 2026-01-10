using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace StudentManagement.API.API.Middlewares;

/// <summary>
/// Middleware responsável por capturar e tratar exceções globalmente
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    /// <summary>
    /// Construtor com injeção de dependências
    /// </summary>
    /// <param name="next">Próximo middleware no pipeline</param>
    /// <param name="logger">Logger para registrar erros</param>
    /// <param name="environment">Ambiente da aplicação</param>
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Método invocado pelo pipeline de requisição
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Trata a exceção e retorna uma resposta HTTP apropriada
    /// </summary>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Log da exceção
        _logger.LogError(exception, "Ocorreu uma exceção não tratada: {Message}", exception.Message);

        // Determina o status code e detalhes baseado no tipo de exceção
        HttpStatusCode statusCode;
        string title;
        string detail = exception.Message;

        switch (exception)
        {
            case InvalidOperationException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Erro de validação de negócio";
                break;

            case ArgumentException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Erro de validação de domínio";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                title = "Erro interno do servidor";
                // Em produção, não expõe detalhes internos
                if (!_environment.IsDevelopment())
                {
                    detail = "Ocorreu um erro inesperado. Por favor, tente novamente mais tarde.";
                }
                break;
        }

        // Cria o ProblemDetails
        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        // Adiciona stack trace em desenvolvimento
        if (_environment.IsDevelopment())
        {
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
        }

        // Configura a resposta
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        // Serializa e envia a resposta
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(problemDetails, options);
        await context.Response.WriteAsync(json);
    }
}
