using Moq;
using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Application.Services;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.Tests.Services;

/// <summary>
/// Testes unitários para o GetAllStudentsService
/// </summary>
public sealed class GetAllStudentsServiceTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock;
    private readonly GetAllStudentsService _sut;

    public GetAllStudentsServiceTests()
    {
        _studentRepositoryMock = new Mock<IStudentRepository>();
        _sut = new GetAllStudentsService(_studentRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithStudents_ShouldReturnSuccessResultWithAllStudents()
    {
        // Arrange
        var students = new List<Student>
        {
            new Student("João Silva", "joao@email.com", "1º Ano"),
            new Student("Maria Santos", "maria@email.com", "2º Ano"),
            new Student("Pedro Costa", "pedro@email.com", "3º Ano")
        };

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(3, result.Value.Count());

        var studentsList = result.Value.ToList();
        Assert.Equal("João Silva", studentsList[0].Name);
        Assert.Equal("Maria Santos", studentsList[1].Name);
        Assert.Equal("Pedro Costa", studentsList[2].Name);

        _studentRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyList_ShouldReturnSuccessResultWithEmptyCollection()
    {
        // Arrange
        var emptyList = new List<Student>();

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(emptyList);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);

        _studentRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldMapAllStudentsToViewModelsCorrectly()
    {
        // Arrange
        var students = new List<Student>
        {
            new Student("Carlos Oliveira", "carlos@email.com", "1º Ano"),
            new Student("Ana Paula", "ana@email.com", "2º Ano")
        };

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        
        var viewModels = result.Value.ToList();
        Assert.All(viewModels, vm => Assert.IsType<StudentViewModel>(vm));

        for (int i = 0; i < students.Count; i++)
        {
            Assert.Equal(students[i].Id, viewModels[i].Id);
            Assert.Equal(students[i].Name, viewModels[i].Name);
            Assert.Equal(students[i].Email, viewModels[i].Email);
            Assert.Equal(students[i].Grade, viewModels[i].Grade);
            Assert.Equal(students[i].CreatedAt, viewModels[i].CreatedAt);
            Assert.Equal(students[i].UpdatedAt, viewModels[i].UpdatedAt);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithOneStudent_ShouldReturnSuccessWithSingleItem()
    {
        // Arrange
        var students = new List<Student>
        {
            new Student("Único Aluno", "unico@email.com", "1º Ano")
        };

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(result.Value);

        var student = result.Value.First();
        Assert.Equal("Único Aluno", student.Name);
        Assert.Equal("unico@email.com", student.Email);
        Assert.Equal("1º Ano", student.Grade);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(50)]
    public async Task ExecuteAsync_WithDifferentAmountOfStudents_ShouldReturnCorrectCount(int count)
    {
        // Arrange
        var students = Enumerable.Range(1, count)
            .Select(i => new Student($"Aluno {i}", $"aluno{i}@email.com", "1º Ano"))
            .ToList();

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(count, result.Value.Count());
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallRepositoryOnce()
    {
        // Arrange
        var students = new List<Student>
        {
            new Student("Test Student", "test@email.com", "1º Ano")
        };

        _studentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        await _sut.ExecuteAsync();

        // Assert
        _studentRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
        _studentRepositoryMock.VerifyNoOtherCalls();
    }
}
