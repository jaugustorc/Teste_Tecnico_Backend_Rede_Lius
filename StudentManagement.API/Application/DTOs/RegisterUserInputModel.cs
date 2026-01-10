namespace StudentManagement.API.Application.DTOs;

/// <summary>
/// DTO para entrada de dados ao registrar um novo usuário
/// </summary>
public sealed record RegisterUserInputModel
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
