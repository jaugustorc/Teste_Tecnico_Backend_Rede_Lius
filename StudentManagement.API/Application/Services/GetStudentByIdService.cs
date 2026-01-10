using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.Application.Services;

/// <summary>
/// Serviço de aplicação responsável por buscar um aluno por ID
/// </summary>
public sealed class GetStudentByIdService
{
    private readonly IStudentRepository _studentRepository;

    /// <summary>
    /// Construtor com injeção de dependência do repositório
    /// </summary>
    /// <param name="studentRepository">Repositório de alunos</param>
    public GetStudentByIdService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    /// <summary>
    /// Busca um aluno por seu identificador único
    /// </summary>
    /// <param name="id">ID do aluno</param>
    /// <returns>Resultado da operação contendo os dados do aluno</returns>
    public async Task<Result<StudentViewModel>> ExecuteAsync(Guid id)
    {
        // Busca o aluno pelo ID
        Student? student = await _studentRepository.GetByIdAsync(id);

        if (student is null)
        {
            return Result<StudentViewModel>.Failure($"Não foi encontrado nenhum aluno com o ID '{id}'.");
        }

        // Mapeia para ViewModel
        StudentViewModel viewModel = new StudentViewModel
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Grade = student.Grade,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt
        };

        return Result<StudentViewModel>.Success(viewModel);
    }
}
