using Moq;
using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Application.Services;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.Tests.Services;

/// <summary>
/// Testes unitários para o GetStudentByIdService
/// </summary>
public sealed class GetStudentByIdServiceTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock;
    private readonly GetStudentByIdService _sut;

    public GetStudentByIdServiceTests()
    {
        _studentRepositoryMock = new Mock<IStudentRepository>();
        _sut = new GetStudentByIdService(_studentRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithExistingStudent_ShouldReturnSuccessResult()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var existingStudent = new Student("João Silva", "joao.silva@email.com", "1º Ano");

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(existingStudent);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(existingStudent.Id, result.Value.Id);
        Assert.Equal(existingStudent.Name, result.Value.Name);
        Assert.Equal(existingStudent.Email, result.Value.Email);
        Assert.Equal(existingStudent.Grade, result.Value.Grade);

        _studentRepositoryMock.Verify(x => x.GetByIdAsync(studentId), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistingStudent_ShouldReturnFailureResult()
    {
        // Arrange
        var studentId = Guid.NewGuid();

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync((Student?)null);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.NotEmpty(result.Error);
        Assert.Contains("Não foi encontrado nenhum aluno com o ID", result.Error);
        Assert.Contains(studentId.ToString(), result.Error);

        _studentRepositoryMock.Verify(x => x.GetByIdAsync(studentId), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldMapStudentToViewModelCorrectly()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student("Maria Santos", "maria@email.com", "2º Ano");

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(student);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.IsType<StudentViewModel>(result.Value);
        Assert.Equal(student.Id, result.Value.Id);
        Assert.Equal(student.Name, result.Value.Name);
        Assert.Equal(student.Email, result.Value.Email);
        Assert.Equal(student.Grade, result.Value.Grade);
        Assert.Equal(student.CreatedAt, result.Value.CreatedAt);
        Assert.Equal(student.UpdatedAt, result.Value.UpdatedAt);
    }

    [Theory]
    [InlineData("João Silva", "joao@email.com", "1º Ano")]
    [InlineData("Maria Santos", "maria@email.com", "2º Ano")]
    [InlineData("Pedro Costa", "pedro@email.com", "3º Ano")]
    public async Task ExecuteAsync_WithDifferentStudents_ShouldReturnCorrectData(
        string name, string email, string grade)
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student(name, email, grade);

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(student);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(name, result.Value.Name);
        Assert.Equal(email, result.Value.Email);
        Assert.Equal(grade, result.Value.Grade);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallRepositoryOnce()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student("Carlos Oliveira", "carlos@email.com", "3º Ano");

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(student);

        // Act
        await _sut.ExecuteAsync(studentId);

        // Assert
        _studentRepositoryMock.Verify(x => x.GetByIdAsync(studentId), Times.Once);
        _studentRepositoryMock.VerifyNoOtherCalls();
    }
}
