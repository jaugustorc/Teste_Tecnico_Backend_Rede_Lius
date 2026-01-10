using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;
using StudentManagement.API.Infrastructure.Data;

namespace StudentManagement.API.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de alunos usando Entity Framework Core.
/// Responsável por todas as operações de acesso a dados relacionadas a Student.
/// </summary>
public sealed class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Construtor que injeta o contexto do banco de dados
    /// </summary>
    /// <param name="context">Contexto do EF Core</param>
    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna todos os alunos cadastrados sem tracking para melhor performance
    /// </summary>
    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        IEnumerable<Student> students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return students;
    }

    /// <summary>
    /// Busca um aluno por seu ID
    /// </summary>
    public async Task<Student?> GetByIdAsync(Guid id)
    {
        Student? student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return student;
    }

    /// <summary>
    /// Busca um aluno por e-mail
    /// </summary>
    public async Task<Student?> GetByEmailAsync(string email)
    {
        Student? student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Email == email.ToLowerInvariant());

        return student;
    }

    /// <summary>
    /// Adiciona um novo aluno ao contexto
    /// </summary>
    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
    }

    /// <summary>
    /// Atualiza um aluno existente
    /// </summary>
    public Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Remove um aluno do contexto
    /// </summary>
    public Task DeleteAsync(Student student)
    {
        _context.Students.Remove(student);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Verifica se existe um aluno com o e-mail especificado
    /// </summary>
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        bool exists = await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.Email == email.ToLowerInvariant());

        return exists;
    }

    /// <summary>
    /// Persiste todas as mudanças no banco de dados
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        int affectedRows = await _context.SaveChangesAsync();
        return affectedRows;
    }
}
