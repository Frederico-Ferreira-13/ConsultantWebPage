using System;
using System.Collections.Generic;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe para representar o resultado
/// de uma operação que pode terminar com sucesso
/// ou com uma falha.
///
/// O objetivo é evitar utilizar exceções para
/// situações de negócio previsíveis.
///
/// Cada resultado pode conter uma mensagem e,
/// em caso de falha, um erro estruturado.
///
/// Esta classe é utilizada quando a operação
/// não precisa de devolver um valor específico.
/// </summary>
public class Result
{
    public bool IsSuccessful { get; }
    public bool IsFailure => !IsSuccessful;

    public string? Message { get; }
    public string? ErrorCode { get; }
    public IDictionary<string, string[]>? ValidationErrors { get; }
    public Error Error { get; }

    protected Result(
        bool isSuccessful,
        Error error,
        string? message = null,
        IDictionary<string, string[]>? validationErrors = null)
    {
        if (isSuccessful && !error.IsNone)
        {
            throw new InvalidOperationException(
                "Um resultado de sucesso não pode conter um erro."
            );
        }

        if (!isSuccessful && error.IsNone)
        {
            throw new InvalidOperationException(
                "Um resultado de falha deve conter um erro válido."
            );
        }

        if (isSuccessful && validationErrors is not null)
        {
            throw new InvalidOperationException(
                "Um resultado de sucesso não pode conter erros de validação."
            );
        }

        IsSuccessful = isSuccessful;
        Error = error;

        Message = isSuccessful
            ? message
            : message ?? error.Message;

        ErrorCode = isSuccessful
            ? null
            : error.Code;

        ValidationErrors = isSuccessful
            ? null
            : validationErrors ?? error.ValidationErrors;
    }

    public static Result Success(string? message = null)
    {
        return new Result(
            true,
            Error.None,
            message
        );
    }

    public static Result Failure(Error error)
    {
        return new Result(
            false,
            error
        );
    }

    /// <summary>
    /// Criei esta conversão implícita para permitir
    /// devolver diretamente um Error quando o método
    /// espera um Result.
    ///
    /// O erro é automaticamente convertido
    /// num resultado de falha.
    /// </summary>
    public static implicit operator Result(Error error)
    {
        return Failure(error);
    }
}

/// <summary>
/// Criei esta versão genérica do Result para representar
/// operações que precisam de devolver um valor.
///
/// Por exemplo, ao consultar um imóvel posso devolver
/// Result<RealEstate>, enquanto uma consulta de utilizadores
/// pode devolver Result<IEnumerable<Users>>.
///
/// Esta classe herda o comportamento comum de Result
/// e acrescenta a propriedade Value.
/// </summary>
/// <typeparam name="T">
/// Tipo do valor devolvido pela operação.
/// </typeparam>
public class Result<T> : Result
{
     public T? Value { get; }

    protected Result(
        bool isSuccessful,
        T? value,
        Error error,
        string? message = null)
        : base(isSuccessful, error, message)
    {
        if (isSuccessful && value is null)
        {
            throw new ArgumentNullException(
                nameof(value),
                "Um resultado de sucesso deve conter um valor."
            );
        }

        Value = value;
    }

    public static Result<T> Success(
        T value,
        string? message = null)
    {
        return new Result<T>(
            true,
            value,
            Error.None,
            message
        );
    }

    public new static Result<T> Failure(Error error)
    {
        return new Result<T>(
            false,
            default,
            error
        );
    }

    public static implicit operator Result<T>(T value)
    {
        return Success(value);
    }

    public static implicit operator Result<T>(Error error)
    {
        return Failure(error);
    }
}
