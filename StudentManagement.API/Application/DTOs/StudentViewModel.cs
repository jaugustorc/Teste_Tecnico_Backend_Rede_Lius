namespace StudentManagement.API.Application.DTOs;

/// <summary>
/// DTO para retorno de dados de um aluno
/// </summary>
public sealed record StudentViewModel
{
    /// <summary>
    /// Identificador único do aluno
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Nome do aluno
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// E-mail do aluno
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Série do aluno
    /// </summary>
    public string Grade { get; init; } = string.Empty;

    /// <summary>
    /// Data de criação do registro
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Data da última atualização
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}
