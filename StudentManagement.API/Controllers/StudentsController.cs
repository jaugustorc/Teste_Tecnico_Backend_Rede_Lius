using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Application.Services;

namespace StudentManagement.API.Controllers;

/// <summary>
/// Controller responsável pelos endpoints relacionados a alunos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class StudentsController : ControllerBase
{
    private readonly AddStudentService _addStudentService;
    private readonly GetAllStudentsService _getAllStudentsService;
    private readonly GetStudentByIdService _getStudentByIdService;
    private readonly DeleteStudentService _deleteStudentService;
    private readonly IValidator<CreateStudentInputModel> _createStudentValidator;

    /// <summary>
    /// Construtor com injeção de dependências
    /// </summary>
    /// <param name="addStudentService">Serviço de adição de alunos</param>
    /// <param name="getAllStudentsService">Serviço de listagem de alunos</param>
    /// <param name="getStudentByIdService">Serviço de busca de aluno por ID</param>
    /// <param name="deleteStudentService">Serviço de exclusão de aluno</param>
    /// <param name="createStudentValidator">Validador de criação de aluno</param>
    public StudentsController(
        AddStudentService addStudentService,
        GetAllStudentsService getAllStudentsService,
        GetStudentByIdService getStudentByIdService,
        DeleteStudentService deleteStudentService,
        IValidator<CreateStudentInputModel> createStudentValidator)
    {
        _addStudentService = addStudentService;
        _getAllStudentsService = getAllStudentsService;
        _getStudentByIdService = getStudentByIdService;
        _deleteStudentService = deleteStudentService;
        _createStudentValidator = createStudentValidator;
    }

    /// <summary>
    /// Lista todos os alunos
    /// </summary>
    /// <returns>Lista de alunos cadastrados</returns>
    /// <response code="200">Lista de alunos retornada com sucesso</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<StudentViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<StudentViewModel>>> GetAllStudents()
    {
        IEnumerable<StudentViewModel> students = await _getAllStudentsService.ExecuteAsync();
        return Ok(students);
    }

    /// <summary>
    /// Busca um aluno por ID
    /// </summary>
    /// <param name="id">ID do aluno</param>
    /// <returns>Dados do aluno</returns>
    /// <response code="200">Aluno encontrado com sucesso</response>
    /// <response code="404">Aluno não encontrado</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(StudentViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StudentViewModel>> GetStudentById(Guid id)
    {
        StudentViewModel? student = await _getStudentByIdService.ExecuteAsync(id);

        if (student is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Aluno não encontrado",
                Detail = $"Não foi encontrado nenhum aluno com o ID '{id}'.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(student);
    }

    /// <summary>
    /// Exclui um aluno por ID
    /// </summary>
    /// <param name="id">ID do aluno a ser excluído</param>
    /// <returns>No content se excluído com sucesso</returns>
    /// <response code="204">Aluno excluído com sucesso</response>
    /// <response code="404">Aluno não encontrado</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteStudent(Guid id)
    {
        bool wasDeleted = await _deleteStudentService.ExecuteAsync(id);

        if (!wasDeleted)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Aluno não encontrado",
                Detail = $"Não foi encontrado nenhum aluno com o ID '{id}'.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return NoContent();
    }

    /// <summary>
    /// Cria um novo aluno
    /// </summary>
    /// <param name="input">Dados do aluno a ser criado</param>
    /// <returns>Dados do aluno criado</returns>
    /// <response code="201">Aluno criado com sucesso</response>
    /// <response code="400">Dados inválidos ou e-mail já cadastrado</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpPost]
    [ProducesResponseType(typeof(StudentViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StudentViewModel>> CreateStudent(
        [FromBody] CreateStudentInputModel input)
    {
        // Valida os dados de entrada
        FluentValidation.Results.ValidationResult validationResult = await _createStudentValidator.ValidateAsync(input);
        if (!validationResult.IsValid)
        {
            foreach (FluentValidation.Results.ValidationFailure error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return BadRequest(ModelState);
        }

        // Chama o serviço para criar o aluno
        StudentViewModel result = await _addStudentService.AddStudentAsync(input);

        // Retorna 201 Created com o location do recurso criado
        return CreatedAtAction(
            actionName: nameof(CreateStudent),
            routeValues: new { id = result.Id },
            value: result);
    }
}
