using StudentManagement.API.Domain.Entities;

namespace StudentManagement.API.Domain.Interfaces;

/// <summary>
/// Contrato para o repositório de alunos.
/// Define as operações de acesso a dados para a entidade Student.
/// </summary>
public interface IStudentRepository
{
    /// <summary>
    /// Retorna todos os alunos cadastrados
    /// </summary>
    /// <returns>Coleção enumerável de alunos</returns>
    Task<IEnumerable<Student>> GetAllAsync();

    /// <summary>
    /// Busca um aluno por seu identificador único
    /// </summary>
    /// <param name="id">ID do aluno</param>
    /// <returns>Aluno encontrado ou null se não existir</returns>
    Task<Student?> GetByIdAsync(Guid id);

    /// <summary>
    /// Busca um aluno por e-mail
    /// </summary>
    /// <param name="email">E-mail do aluno</param>
    /// <returns>Aluno encontrado ou null se não existir</returns>
    Task<Student?> GetByEmailAsync(string email);

    /// <summary>
    /// Adiciona um novo aluno ao repositório
    /// </summary>
    /// <param name="student">Entidade do aluno a ser adicionada</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task AddAsync(Student student);

    /// <summary>
    /// Atualiza os dados de um aluno existente
    /// </summary>
    /// <param name="student">Entidade do aluno com dados atualizados</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task UpdateAsync(Student student);

    /// <summary>
    /// Remove um aluno do repositório
    /// </summary>
    /// <param name="student">Entidade do aluno a ser removida</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task DeleteAsync(Student student);

    /// <summary>
    /// Verifica se existe um aluno com o e-mail especificado
    /// </summary>
    /// <param name="email">E-mail a ser verificado</param>
    /// <returns>True se existir, False caso contrário</returns>
    Task<bool> ExistsByEmailAsync(string email);

    /// <summary>
    /// Persiste as mudanças no banco de dados
    /// </summary>
    /// <returns>Número de registros afetados</returns>
    Task<int> SaveChangesAsync();
}
