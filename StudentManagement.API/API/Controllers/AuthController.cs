using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Application.Common;
using StudentManagement.API.Application.DTOs;
using StudentManagement.API.Domain.Entities;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.API.Controllers;

/// <summary>
/// Controller responsável pela autenticação de usuários
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Construtor com injeção de dependências
    /// </summary>
    public AuthController(
        IAuthService authService,
        IUserRepository userRepository,
        IConfiguration configuration)
    {
        _authService = authService;
        _userRepository = userRepository;
        _configuration = configuration;
    }

    /// <summary>
    /// Registra um novo usuário no sistema
    /// </summary>
    /// <param name="input">Dados do usuário a ser registrado</param>
    /// <returns>Token de autenticação</returns>
    /// <response code="201">Usuário criado com sucesso</response>
    /// <response code="400">Username já existe ou dados inválidos</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthViewModel>> Register([FromBody] RegisterUserInputModel input)
    {
        // Valida se o username já existe
        bool usernameExists = await _userRepository.ExistsByUsernameAsync(input.Username);
        if (usernameExists)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Username já existe",
                Detail = $"O username '{input.Username}' já está em uso.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Cria o hash da senha usando PBKDF2
        string passwordHash = StudentManagement.API.Infrastructure.Services.AuthService.HashPassword(input.Password);

        // Cria o usuário
        User user = new User(input.Username, passwordHash);

        // Salva no banco
        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        // Gera o token
        string token = _authService.GenerateToken(user.Username);
        int expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "60");

        AuthViewModel response = new AuthViewModel
        {
            Token = token,
            Username = user.Username,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };

        return CreatedAtAction(nameof(Register), response);
    }

    /// <summary>
    /// Realiza o login de um usuário
    /// </summary>
    /// <param name="input">Credenciais do usuário</param>
    /// <returns>Token de autenticação</returns>
    /// <response code="200">Login realizado com sucesso</response>
    /// <response code="401">Credenciais inválidas</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthViewModel>> Login([FromBody] LoginInputModel input)
    {
        // Valida as credenciais
        bool isValid = await _authService.ValidateCredentialsAsync(input.Username, input.Password);
        
        if (!isValid)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Credenciais inválidas",
                Detail = "Username ou senha incorretos.",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        // Gera o token
        string token = _authService.GenerateToken(input.Username);
        int expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "60");

        AuthViewModel response = new AuthViewModel
        {
            Token = token,
            Username = input.Username,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };

        return Ok(response);
    }
}
