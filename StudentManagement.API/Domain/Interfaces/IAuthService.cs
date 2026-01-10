namespace StudentManagement.API.Domain.Interfaces;

/// <summary>
/// Contrato para o serviço de autenticação.
/// Define operações relacionadas à geração e validação de tokens JWT.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Gera um token JWT para o usuário autenticado
    /// </summary>
    /// <param name="username">Nome de usuário</param>
    /// <param name="role">Papel/perfil do usuário (opcional)</param>
    /// <returns>Token JWT como string</returns>
    string GenerateToken(string username, string? role = null);

    /// <summary>
    /// Valida as credenciais do usuário
    /// </summary>
    /// <param name="username">Nome de usuário</param>
    /// <param name="password">Senha do usuário</param>
    /// <returns>True se as credenciais são válidas, False caso contrário</returns>
    Task<bool> ValidateCredentialsAsync(string username, string password);

    /// <summary>
    /// Valida um token JWT
    /// </summary>
    /// <param name="token">Token JWT a ser validado</param>
    /// <returns>True se o token é válido, False caso contrário</returns>
    bool ValidateToken(string token);
}
