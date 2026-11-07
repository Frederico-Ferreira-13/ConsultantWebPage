using System;
using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar os estados
/// possíveis de uma Lead dentro da aplicação.
///
/// O objetivo é centralizar os estados disponíveis
/// e impedir que sejam utilizados valores inválidos.
///
/// Cada estado possui um valor fixo e imutável.
/// Dois estados com o mesmo valor são considerados iguais.
/// </summary>
public sealed class LeadStatus : ValueObject
{
    public static readonly LeadStatus New = new("New");
    public static readonly LeadStatus InProgress = new("In Progress");
    public static readonly LeadStatus Closed = new("Closed");
    public static readonly LeadStatus Cancelled = new("Cancelled");

    public string Value { get; }

    private LeadStatus(string value)
    {
        Value = value;
    }

     /// <summary>
    /// Criei este método para converter uma string
    /// num dos estados reconhecidos pela aplicação.
    ///
    /// Removo espaços nas extremidades e ignoro
    /// diferenças entre maiúsculas e minúsculas.
    ///
    /// Quando o valor não corresponde a um estado
    /// permitido, devolvo um resultado de falha.
    /// </summary>
    public static Result<LeadStatus> FromString(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O estado da Lead é obrigatório."
            );
        }

        string normalizedStatus = status.Trim().ToUpperInvariant();

        LeadStatus? leadStatus = normalizedStatus switch
        {
            "NEW" or "NOVO" => New,

            "IN PROGRESS" or "INPROGRESS" => InProgress,

            "CLOSED" => Closed,

            "CANCELLED" => Cancelled,

            _ => null
        };

        if (leadStatus is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado indicado para a Lead não é válido."
            );
        }

        return Result<LeadStatus>.Success(leadStatus);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <summary>
    /// Criei este método para devolver a representação
    /// textual do estado.
    ///
    /// É útil para guardar o valor ou apresentá-lo
    /// nas diferentes operações da aplicação.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }
}
