namespace StudentManagement.API.Application.Common;

/// <summary>
/// Representa o resultado de uma operação que pode ser bem-sucedida ou conter erros
/// </summary>
public class Result
{
    /// <summary>
    /// Indica se a operação foi bem-sucedida
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Indica se a operação falhou
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Mensagem de erro caso a operação tenha falhado
    /// </summary>
    public string Error { get; }

    /// <summary>
    /// Construtor protegido
    /// </summary>
    protected Result(bool isSuccess, string error)
    {
        if (isSuccess && !string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Não é possível ter sucesso com mensagem de erro.");

        if (!isSuccess && string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Operação falhada deve ter mensagem de erro.");

        IsSuccess = isSuccess;
        Error = error ?? string.Empty;
    }

    /// <summary>
    /// Cria um resultado de sucesso
    /// </summary>
    public static Result Success() => new Result(true, string.Empty);

    /// <summary>
    /// Cria um resultado de falha
    /// </summary>
    public static Result Failure(string error) => new Result(false, error);
}

/// <summary>
/// Representa o resultado de uma operação que retorna um valor
/// </summary>
public class Result<T> : Result
{
    /// <summary>
    /// Valor retornado pela operação
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Construtor protegido
    /// </summary>
    protected Result(bool isSuccess, T? value, string error) : base(isSuccess, error)
    {
        Value = value;
    }

    /// <summary>
    /// Cria um resultado de sucesso com valor
    /// </summary>
    public static Result<T> Success(T value) => new Result<T>(true, value, string.Empty);

    /// <summary>
    /// Cria um novo resultado de falha
    /// </summary>
    public new static Result<T> Failure(string error) => new Result<T>(false, default, error);
}
