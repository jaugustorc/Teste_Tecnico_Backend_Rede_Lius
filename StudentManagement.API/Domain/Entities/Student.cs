namespace StudentManagement.API.Domain.Entities;

/// <summary>
/// Entidade de domínio representando um aluno.
/// Contém validações internas para garantir consistência dos dados.
/// </summary>
public sealed class Student
{
    /// <summary>
    /// Identificador único do aluno
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nome completo do aluno
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Endereço de e-mail do aluno
    /// </summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// Série/ano escolar do aluno
    /// </summary>
    public string Grade { get; private set; } = string.Empty;

    /// <summary>
    /// Data de criação do registro
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Data da última atualização do registro
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    // Construtor privado para uso do EF Core
    private Student() { }

    /// <summary>
    /// Construtor para criação de um novo aluno
    /// </summary>
    /// <param name="name">Nome do aluno</param>
    /// <param name="email">E-mail do aluno</param>
    /// <param name="grade">Série do aluno</param>
    public Student(string name, string email, string grade)
    {
        Id = Guid.NewGuid();
        ValidateAndSetName(name);
        ValidateAndSetEmail(email);
        ValidateAndSetGrade(grade);
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Atualiza os dados do aluno
    /// </summary>
    /// <param name="name">Novo nome</param>
    /// <param name="email">Novo e-mail</param>
    /// <param name="grade">Nova série</param>
    public void Update(string name, string email, string grade)
    {
        ValidateAndSetName(name);
        ValidateAndSetEmail(email);
        ValidateAndSetGrade(grade);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Valida e define o nome do aluno
    /// </summary>
    private void ValidateAndSetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome não pode ser vazio.", nameof(name));

        if (name.Length < 3)
            throw new ArgumentException("O nome deve ter pelo menos 3 caracteres.", nameof(name));

        if (name.Length > 200)
            throw new ArgumentException("O nome deve ter no máximo 200 caracteres.", nameof(name));

        Name = name.Trim();
    }

    /// <summary>
    /// Valida e define o e-mail do aluno
    /// </summary>
    private void ValidateAndSetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O e-mail não pode ser vazio.", nameof(email));

        if (!email.Contains("@"))
            throw new ArgumentException("O e-mail deve ser válido.", nameof(email));

        if (email.Length > 150)
            throw new ArgumentException("O e-mail deve ter no máximo 150 caracteres.", nameof(email));

        Email = email.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Valida e define a série do aluno
    /// </summary>
    private void ValidateAndSetGrade(string grade)
    {
        if (string.IsNullOrWhiteSpace(grade))
            throw new ArgumentException("A série não pode ser vazia.", nameof(grade));

        if (grade.Length > 50)
            throw new ArgumentException("A série deve ter no máximo 50 caracteres.", nameof(grade));

        Grade = grade.Trim();
    }
}
