using StudentManagement.API.Domain.Entities;

namespace StudentManagement.API.Domain.Interfaces;

/// <summary>
/// Contrato para o repositório de usuários
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Busca um usuário por username
    /// </summary>
    /// <param name="username">Username do usuário</param>
    /// <returns>Usuário encontrado ou null</returns>
    Task<User?> GetByUsernameAsync(string username);

    /// <summary>
    /// Adiciona um novo usuário
    /// </summary>
    /// <param name="user">Entidade do usuário</param>
    Task AddAsync(User user);

    /// <summary>
    /// Verifica se já existe um usuário com o username especificado
    /// </summary>
    /// <param name="username">Username a ser verificado</param>
    /// <returns>True se existir, False caso contrário</returns>
    Task<bool> ExistsByUsernameAsync(string username);

    /// <summary>
    /// Persiste as mudanças no banco de dados
    /// </summary>
    /// <returns>Número de registros afetados</returns>
    Task<int> SaveChangesAsync();
}
