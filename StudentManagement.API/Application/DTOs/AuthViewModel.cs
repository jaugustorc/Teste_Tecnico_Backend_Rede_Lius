namespace StudentManagement.API.Application.DTOs;

/// <summary>
/// DTO para retorno de dados de autenticação
/// </summary>
public sealed record AuthViewModel
{
    /// <summary>
    /// Token JWT gerado
    /// </summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>
    /// Nome de usuário
    /// </summary>
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Data de expiração do token
    /// </summary>
    public DateTime ExpiresAt { get; init; }
}
