using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.API.Domain.Interfaces;

namespace StudentManagement.API.Infrastructure.Services;

/// <summary>
/// Implementação do serviço de autenticação JWT
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUserRepository _userRepository;

    /// <summary>
    /// Construtor com injeção de dependências
    /// </summary>
    public AuthService(IConfiguration configuration, IUserRepository userRepository)
    {
        _configuration = configuration;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Gera um token JWT para o usuário autenticado
    /// </summary>
    public string GenerateToken(string username)
    {
        string secretKey = _configuration["JwtSettings:SecretKey"] 
            ?? throw new InvalidOperationException("JwtSettings:SecretKey não configurada");
        string issuer = _configuration["JwtSettings:Issuer"] 
            ?? throw new InvalidOperationException("JwtSettings:Issuer não configurada");
        string audience = _configuration["JwtSettings:Audience"] 
            ?? throw new InvalidOperationException("JwtSettings:Audience não configurada");
        
        int expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "60");

        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        Claim[] claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Valida as credenciais do usuário
    /// </summary>
    public async Task<bool> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        
        if (user is null)
            return false;

        // Verifica se a senha corresponde ao hash armazenado
        return VerifyPassword(password, user.PasswordHash);
    }

    /// <summary>
    /// Gera hash seguro da senha usando PBKDF2
    /// </summary>
    public static string HashPassword(string password)
    {
        // Gera salt aleatório de 16 bytes
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        
        // Gera hash usando PBKDF2 com 10000 iterações
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(32);
        
        // Combina salt + hash em um único array
        byte[] hashBytes = new byte[48];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 32);
        
        // Converte para Base64 para armazenamento
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Verifica se a senha corresponde ao hash armazenado
    /// </summary>
    private static bool VerifyPassword(string password, string storedHash)
    {
        // Converte o hash armazenado de Base64 para bytes
        byte[] hashBytes = Convert.FromBase64String(storedHash);
        
        // Extrai o salt (primeiros 16 bytes)
        byte[] salt = new byte[16];
        Array.Copy(hashBytes, 0, salt, 0, 16);
        
        // Gera hash da senha fornecida usando o mesmo salt
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(32);
        
        // Compara os hashes byte por byte
        for (int i = 0; i < 32; i++)
        {
            if (hashBytes[i + 16] != hash[i])
                return false;
        }
        
        return true;
    }

    /// <summary>
    /// Valida um token JWT
    /// </summary>
    public bool ValidateToken(string token)
    {
        try
        {
            string secretKey = _configuration["JwtSettings:SecretKey"] 
                ?? throw new InvalidOperationException("JwtSettings:SecretKey não configurada");
            string issuer = _configuration["JwtSettings:Issuer"] 
                ?? throw new InvalidOperationException("JwtSettings:Issuer não configurada");
            string audience = _configuration["JwtSettings:Audience"] 
                ?? throw new InvalidOperationException("JwtSettings:Audience não configurada");

            TokenValidationParameters validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
