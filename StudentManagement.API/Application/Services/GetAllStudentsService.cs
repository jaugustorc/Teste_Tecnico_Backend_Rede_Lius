using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.Application.Services;

/// <summary>
/// Serviço de aplicação responsável por listar todos os alunos
/// </summary>
public sealed class GetAllStudentsService
{
    private readonly IStudentRepository _studentRepository;

    /// <summary>
    /// Construtor com injeção de dependência do repositório
    /// </summary>
    /// <param name="studentRepository">Repositório de alunos</param>
    public GetAllStudentsService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    /// <summary>
    /// Retorna todos os alunos cadastrados
    /// </summary>
    /// <returns>Resultado da operação contendo a lista de alunos</returns>
    public async Task<Result<IEnumerable<StudentViewModel>>> ExecuteAsync()
    {
        // Busca todos os alunos
        IEnumerable<Student> students = await _studentRepository.GetAllAsync();

        // Mapeia para ViewModel
        IEnumerable<StudentViewModel> viewModels = students.Select(student => new StudentViewModel
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Grade = student.Grade,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt
        });

        return Result<IEnumerable<StudentViewModel>>.Success(viewModels);
    }
}
