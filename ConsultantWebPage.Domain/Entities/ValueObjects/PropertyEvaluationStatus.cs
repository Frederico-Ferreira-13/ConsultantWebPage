using System;
using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar os diferentes
/// estados de um pedido de avaliação imobiliária.
///
/// O objetivo é centralizar os estados permitidos
/// e impedir a utilização de valores desconhecidos.
///
/// Como é um Value Object, dois estados com o mesmo
/// valor são considerados iguais.
/// </summary>
public class PropertyEvaluationStatus : ValueObject
{
    public static readonly PropertyEvaluationStatus Pending = new("Pending");
    public static readonly PropertyEvaluationStatus Completed = new("Completed");
    public static readonly PropertyEvaluationStatus Cancelled = new("Cancelled");

    public string Value { get; }

    private PropertyEvaluationStatus(string value)
    {
        Value = value;
    }

    public static Result<PropertyEvaluationStatus> FromString(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O estado da avaliação é obrigatório."
            );
        }

        string normalizedStatus =
            status.Trim().ToUpperInvariant();

        PropertyEvaluationStatus? evaluationStatus =
            normalizedStatus switch
            {
                "PENDING" => Pending,
                "COMPLETED" => Completed,
                "CANCELLED" => Cancelled,
                _ => null
            };

        if (evaluationStatus is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado indicado para a avaliação não é válido."
            );
        }

        return Result<PropertyEvaluationStatus>.Success(
            evaluationStatus
        );
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
