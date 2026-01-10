using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.Application.Services;

/// <summary>
/// Serviço de aplicação responsável por excluir um aluno
/// </summary>
public sealed class DeleteStudentService
{
    private readonly IStudentRepository _studentRepository;

    /// <summary>
    /// Construtor com injeção de dependência do repositório
    /// </summary>
    /// <param name="studentRepository">Repositório de alunos</param>
    public DeleteStudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    /// <summary>
    /// Exclui um aluno pelo seu identificador único
    /// </summary>
    /// <param name="id">ID do aluno a ser excluído</param>
    /// <returns>True se o aluno foi excluído, False se não foi encontrado</returns>
    public async Task<bool> ExecuteAsync(Guid id)
    {
        // Busca o aluno pelo ID
        Student? student = await _studentRepository.GetByIdAsync(id);

        if (student is null)
        {
            return false;
        }

        // Remove o aluno
        await _studentRepository.DeleteAsync(student);
        await _studentRepository.SaveChangesAsync();

        return true;
    }
}
