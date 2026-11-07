using System;
using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar as avaliações
/// atribuídas pelos utilizadores aos imóveis.
///
/// O objetivo é garantir que uma avaliação contém
/// sempre um número inteiro de estrelas entre 1 e 5.
///
/// Como é um Value Object, não possui identidade própria
/// e a sua igualdade depende do valor das estrelas.
/// </summary>
public class StarRating : ValueObject
{
    private const int MinRating = 1;
    private const int MaxRating = 5;

    public int Value { get; }

    private StarRating()
    {
        Value = default;
    }

    private StarRating(int value)
    {
        Value = value;
    }

    public static Result<StarRating> Create(int value)
    {
        if (value < MinRating || value > MaxRating)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A avaliação deve estar entre {MinRating} e {MaxRating} estrelas."
            );
        }

        return Result<StarRating>.Success(
            new StarRating(value)
        );
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value.ToString();
    }

    public static implicit operator int(StarRating rating)
    {
        ArgumentNullException.ThrowIfNull(rating);

        return rating.Value;
    }
}
