using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.API.Domain.Entities;

namespace StudentManagement.API.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração do mapeamento da entidade Student para o banco de dados
/// </summary>
public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        // Nome da tabela
        builder.ToTable("Students");

        // Chave primária
        builder.HasKey(s => s.Id);

        // Propriedade Id
        builder.Property(s => s.Id)
            .IsRequired()
            .ValueGeneratedNever(); // GUID gerado pela aplicação

        // Propriedade Name
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("varchar(200)");

        // Propriedade Email
        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnType("varchar(150)");

        // Índice único para Email
        builder.HasIndex(s => s.Email)
            .IsUnique()
            .HasDatabaseName("IX_Students_Email");

        // Propriedade Grade
        builder.Property(s => s.Grade)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

        // Propriedade CreatedAt
        builder.Property(s => s.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        // Propriedade UpdatedAt
        builder.Property(s => s.UpdatedAt)
            .HasColumnType("datetime2");
    }
}
