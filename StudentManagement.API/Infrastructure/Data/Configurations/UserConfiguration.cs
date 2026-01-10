using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.API.Domain.Entities;

namespace StudentManagement.API.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade User para o Entity Framework Core
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Nome da tabela
        builder.ToTable("Users");

        // Chave primária
        builder.HasKey(u => u.Id);

        // Propriedades
        builder.Property(u => u.Id)
            .IsRequired()
            .ValueGeneratedNever(); // O Guid é gerado na entidade

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        // Índices
        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("IX_Users_Username");
    }
}
