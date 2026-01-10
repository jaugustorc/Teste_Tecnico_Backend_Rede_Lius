namespace StudentManagement.API.Application.DTOs;

/// <summary>
/// DTO para entrada de dados ao criar um novo aluno
/// </summary>
public sealed record CreateStudentInputModel
{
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
}
