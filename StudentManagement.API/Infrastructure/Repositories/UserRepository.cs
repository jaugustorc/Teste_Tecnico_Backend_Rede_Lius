using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;
using StudentManagement.API.Infrastructure.Data;

namespace StudentManagement.API.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de usuários usando Entity Framework Core
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Construtor que injeta o contexto do banco de dados
    /// </summary>
    /// <param name="context">Contexto do EF Core</param>
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Busca um usuário por username
    /// </summary>
    public async Task<User?> GetByUsernameAsync(string username)
    {
        User? user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username.ToLowerInvariant());

        return user;
    }

    /// <summary>
    /// Adiciona um novo usuário
    /// </summary>
    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    /// <summary>
    /// Verifica se já existe um usuário com o username especificado
    /// </summary>
    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        bool exists = await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Username == username.ToLowerInvariant());

        return exists;
    }

    /// <summary>
    /// Persiste as mudanças no banco de dados
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        int affectedRows = await _context.SaveChangesAsync();
        return affectedRows;
    }
}
