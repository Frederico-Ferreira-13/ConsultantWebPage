using System.Collections.Generic;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta estrutura para representar os erros que podem
/// ocorrer durante a execução das operações da aplicação.
///
/// Em vez de lançar exceções para situações de negócio
/// previsíveis, utilizo esta estrutura em conjunto com
/// a classe Result.
///
/// Cada erro possui um tipo, um código e uma mensagem.
/// Também pode conter erros de validação associados
/// a campos específicos.
/// </summary>
public readonly record struct Error
{
    public ErrorType Type { get; init; }
    public string Code { get; init; }
    public string Message { get; init; }

    /// <summary>
    /// Guarda os erros de validação associados
    /// aos diferentes campos de uma operação.
    ///
    /// Por exemplo, permite associar várias mensagens
    /// de validação ao campo Email.
    /// </summary>
    public IDictionary<string, string[]>? ValidationErrors { get; init; }

    public bool IsNone => Type == ErrorType.None;

    private Error(ErrorType type, string code, string message, IDictionary<string, string[]>? validationErrors = null)
    {
        Type = type;
        Code = code;
        Message = message;
        ValidationErrors = validationErrors;
    }

    public static readonly Error None = new(ErrorType.None,  string.Empty,
        string.Empty);

    public static Error Validation(
        string code,
        string? description = null,
        IDictionary<string, string[]>? validationErrors = null)
    {
        return new Error(
            ErrorType.Validation,
            code,
            description ?? "Falha de validação.",
            validationErrors
        );
    }

    public static Error Validation(
        string description,
        IDictionary<string, string[]> validationErrors)
    {
        return Validation(
            ErrorCodes.Input.Invalid,
            description,
            validationErrors
        );
    }

     public static Error NotFound(
        string code,
        string? description = null)
    {
        return new Error(
            ErrorType.NotFound,
            code,
            description ?? "Recurso não encontrado."
        );
    }

    public static Error Unauthorized(
        string code,
        string? description = null)
    {
        return new Error(
            ErrorType.Unauthorized,
            code,
            description ?? "Não autorizado."
        );
    }

    public static Error Forbidden(
        string code,
        string? description = null)
    {
        return new Error(
            ErrorType.Forbidden,
            code,
            description ?? "Acesso proibido."
        );
    }

    public static Error Conflict(
        string code,
        string? description = null,
        IDictionary<string, string[]>? validationErrors = null)
    {
        return new Error(
            ErrorType.Conflict,
            code,
            description ?? "Conflito de estado.",
            validationErrors
        );
    }

    public static Error BusinessRuleViolation(
        string code,
        string? description = null)
    {
        return new Error(
            ErrorType.BusinessRuleViolation,
            code,
            description ?? "Regra de negócio violada."
        );
    }

    public static Error InternalServerError(
        string code = "SERVER_ERROR",
        string? description = null)
    {
        return new Error(
            ErrorType.InternalServer,
            code,
            description ?? "Erro interno do servidor."
        );
    }

    public override string ToString()
    {
        return $"{Type} | {Code} | {Message}";
    }
}
