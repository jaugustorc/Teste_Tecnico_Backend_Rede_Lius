using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.Application.Services;

/// <summary>
/// Serviço de aplicação responsável por adicionar novos alunos ao sistema
/// </summary>
public sealed class AddStudentService
{
    private readonly IStudentRepository _studentRepository;

    /// <summary>
    /// Construtor com injeção de dependência do repositório
    /// </summary>
    /// <param name="studentRepository">Repositório de alunos</param>
    public AddStudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    /// <summary>
    /// Adiciona um novo aluno ao sistema
    /// </summary>
    /// <param name="input">Dados do aluno a ser criado</param>
    /// <returns>Resultado da operação contendo os dados do aluno criado</returns>
    public async Task<Result<StudentViewModel>> AddStudentAsync(CreateStudentInputModel input)
    {
        // Verifica se já existe um aluno com o mesmo e-mail
        bool emailExists = await _studentRepository.ExistsByEmailAsync(input.Email);
        if (emailExists)
        {
            return Result<StudentViewModel>.Failure($"Já existe um aluno cadastrado com o e-mail '{input.Email}'.");
        }

        // Cria a entidade de domínio
        Student student = new Student(
            name: input.Name,
            email: input.Email,
            grade: input.Grade
        );

        // Persiste no banco de dados
        await _studentRepository.AddAsync(student);
        await _studentRepository.SaveChangesAsync();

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
