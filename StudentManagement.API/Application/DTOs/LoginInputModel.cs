namespace StudentManagement.API.Application.DTOs;

/// <summary>
/// DTO para entrada de dados ao fazer login
/// </summary>
public sealed record LoginInputModel
{
    /// <summary>
    /// Nome de usuário
    /// </summary>
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Senha do usuário
    /// </summary>
    public string Password { get; init; } = string.Empty;
}
