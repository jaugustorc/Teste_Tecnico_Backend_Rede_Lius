using Moq;
using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.Services;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.Tests.Services;

/// <summary>
/// Testes unitários para o DeleteStudentService
/// </summary>
public sealed class DeleteStudentServiceTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock;
    private readonly DeleteStudentService _sut;

    public DeleteStudentServiceTests()
    {
        _studentRepositoryMock = new Mock<IStudentRepository>();
        _sut = new DeleteStudentService(_studentRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithExistingStudent_ShouldReturnSuccessResult()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var existingStudent = new Student("João Silva", "joao@email.com", "1º Ano");

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(existingStudent);

        _studentRepositoryMock
            .Setup(x => x.DeleteAsync(existingStudent))
            .Returns(Task.CompletedTask);

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Error);

        _studentRepositoryMock.Verify(x => x.GetByIdAsync(studentId), Times.Once);
        _studentRepositoryMock.Verify(x => x.DeleteAsync(existingStudent), Times.Once);
        _studentRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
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
        Assert.NotEmpty(result.Error);
        Assert.Contains("Não foi encontrado nenhum aluno com o ID", result.Error);
        Assert.Contains(studentId.ToString(), result.Error);

        _studentRepositoryMock.Verify(x => x.GetByIdAsync(studentId), Times.Once);
        _studentRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Student>()), Times.Never);
        _studentRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData("5f7c1e6a-3b2f-4d8e-9a1c-6e8b4f2d7a9c")]
    [InlineData("a1b2c3d4-e5f6-7890-abcd-ef1234567890")]
    [InlineData("12345678-1234-1234-1234-123456789012")]
    public async Task ExecuteAsync_WithDifferentGuids_AndExistingStudent_ShouldReturnSuccess(string guidString)
    {
        // Arrange
        var studentId = Guid.Parse(guidString);
        var student = new Student("Test Student", "test@email.com", "1º Ano");

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(student);

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallRepositoryMethodsInCorrectOrder()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student("Maria Santos", "maria@email.com", "2º Ano");
        var callSequence = new List<string>();

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId))
            .ReturnsAsync(student)
            .Callback(() => callSequence.Add("GetById"));

        _studentRepositoryMock
            .Setup(x => x.DeleteAsync(It.IsAny<Student>()))
            .Returns(Task.CompletedTask)
            .Callback(() => callSequence.Add("Delete"));

        _studentRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1)
            .Callback(() => callSequence.Add("SaveChanges"));

        // Act
        await _sut.ExecuteAsync(studentId);

        // Assert
        Assert.Equal(3, callSequence.Count);
        Assert.Equal("GetById", callSequence[0]);
        Assert.Equal("Delete", callSequence[1]);
        Assert.Equal("SaveChanges", callSequence[2]);
    }
}
