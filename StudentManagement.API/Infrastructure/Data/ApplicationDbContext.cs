using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Domain.Entities;
using System.Reflection;

namespace StudentManagement.API.Infrastructure.Data;

/// <summary>
/// Contexto do banco de dados da aplicação.
/// Responsável por gerenciar as entidades e configurações do EF Core.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    /// <summary>
    /// DbSet de estudantes
    /// </summary>
    public DbSet<Student> Students { get; set; } = null!;

    /// <summary>
    /// DbSet de usuários
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Construtor que recebe as opções de configuração do contexto
    /// </summary>
    /// <param name="options">Opções do DbContext</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    /// <summary>
    /// Configuração do modelo de dados
    /// </summary>
    /// <param name="modelBuilder">Construtor do modelo</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas as configurações do assembly atual (IEntityTypeConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    /// <summary>
    /// Sobrescreve o SaveChanges para adicionar comportamentos customizados
    /// </summary>
    public override int SaveChanges()
    {
        return base.SaveChanges();
    }

    /// <summary>
    /// Sobrescreve o SaveChangesAsync para adicionar comportamentos customizados
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }
}
