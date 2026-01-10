using Moq;
using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Application.Services;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.Tests.Services;

/// <summary>
/// Testes unitários para o AddStudentService
/// </summary>
public sealed class AddStudentServiceTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock;
    private readonly AddStudentService _sut; // System Under Test

    public AddStudentServiceTests()
    {
        _studentRepositoryMock = new Mock<IStudentRepository>();
        _sut = new AddStudentService(_studentRepositoryMock.Object);
    }

    [Fact]
    public async Task AddStudentAsync_WithValidData_ShouldReturnSuccessResult()
    {
        // Arrange
        var input = new CreateStudentInputModel
        {
            Name = "João Silva",
            Email = "joao.silva@email.com",
            Grade = "3º Ano"
        };

        _studentRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(input.Email))
            .ReturnsAsync(false);

        _studentRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Student>()))
            .Returns(Task.CompletedTask);

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _sut.AddStudentAsync(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(input.Name, result.Value.Name);
        Assert.Equal(input.Email, result.Value.Email);
        Assert.Equal(input.Grade, result.Value.Grade);

        _studentRepositoryMock.Verify(x => x.ExistsByEmailAsync(input.Email), Times.Once);
        _studentRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Student>()), Times.Once);
        _studentRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AddStudentAsync_WithDuplicateEmail_ShouldReturnFailureResult()
    {
        // Arrange
        var input = new CreateStudentInputModel
        {
            Name = "Maria Santos",
            Email = "maria.santos@email.com",
            Grade = "2º Ano"
        };

        _studentRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(input.Email))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.AddStudentAsync(input);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Contains("Já existe um aluno cadastrado com o e-mail", result.Error);
        Assert.Contains(input.Email, result.Error);

        _studentRepositoryMock.Verify(x => x.ExistsByEmailAsync(input.Email), Times.Once);
        _studentRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Student>()), Times.Never);
        _studentRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AddStudentAsync_ShouldMapInputToViewModelCorrectly()
    {
        // Arrange
        var input = new CreateStudentInputModel
        {
            Name = "Carlos Oliveira",
            Email = "carlos.oliveira@email.com",
            Grade = "1º Ano"
        };

        _studentRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        _studentRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Student>()))
            .Returns(Task.CompletedTask);

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var beforeExecution = DateTime.UtcNow;
        var result = await _sut.AddStudentAsync(input);
        var afterExecution = DateTime.UtcNow;

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal(input.Name, result.Value.Name);
        Assert.Equal(input.Email, result.Value.Email);
        Assert.Equal(input.Grade, result.Value.Grade);
        Assert.True(result.Value.CreatedAt >= beforeExecution && result.Value.CreatedAt <= afterExecution);
        Assert.Null(result.Value.UpdatedAt);
    }

    [Theory]
    [InlineData("João Silva", "joao@email.com", "1º Ano")]
    [InlineData("Maria Santos", "maria@email.com", "2º Ano")]
    [InlineData("Pedro Costa", "pedro@email.com", "3º Ano")]
    public async Task AddStudentAsync_WithDifferentValidInputs_ShouldReturnSuccess(
        string name, string email, string grade)
    {
        // Arrange
        var input = new CreateStudentInputModel
        {
            Name = name,
            Email = email,
            Grade = grade
        };

        _studentRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _sut.AddStudentAsync(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(name, result.Value.Name);
        Assert.Equal(email, result.Value.Email);
        Assert.Equal(grade, result.Value.Grade);
    }
}
