namespace StudentManagement.API.Domain.Entities;

/// <summary>
/// Entidade de domínio representando um usuário do sistema
/// </summary>
public sealed class User
{
    /// <summary>
    /// Identificador único do usuário
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nome de usuário (username)
    /// </summary>
    public string Username { get; private set; } = string.Empty;

    /// <summary>
    /// Hash da senha
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// Data de criação do registro
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    // Construtor privado para uso do EF Core
    private User() { }

    /// <summary>
    /// Construtor para criação de um novo usuário
    /// </summary>
    /// <param name="username">Nome de usuário</param>
    /// <param name="passwordHash">Hash da senha</param>
    public User(string username, string passwordHash)
    {
        Id = Guid.NewGuid();
        ValidateAndSetUsername(username);
        ValidateAndSetPasswordHash(passwordHash);
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Valida e define o username
    /// </summary>
    private void ValidateAndSetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("O username não pode ser vazio.", nameof(username));

        if (username.Length < 3)
            throw new ArgumentException("O username deve ter pelo menos 3 caracteres.", nameof(username));

        if (username.Length > 50)
            throw new ArgumentException("O username deve ter no máximo 50 caracteres.", nameof(username));

        Username = username.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Valida e define o hash da senha
    /// </summary>
    private void ValidateAndSetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("O hash da senha não pode ser vazio.", nameof(passwordHash));

        PasswordHash = passwordHash;
    }
}
