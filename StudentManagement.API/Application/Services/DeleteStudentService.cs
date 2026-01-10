using StudentManagement.API.Application.Common;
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
    /// <returns>Resultado da operação</returns>
    public async Task<Result> ExecuteAsync(Guid id)
    {
        // Busca o aluno pelo ID
        Student? student = await _studentRepository.GetByIdAsync(id);

        if (student is null)
        {
            return Result.Failure($"Não foi encontrado nenhum aluno com o ID '{id}'.");
        }

        // Remove o aluno
        await _studentRepository.DeleteAsync(student);
        await _studentRepository.SaveChangesAsync();

        return Result.Success();
    }
}
