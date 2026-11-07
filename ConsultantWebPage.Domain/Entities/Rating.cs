using System;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar as avaliações
/// atribuídas pelos utilizadores aos imóveis.
///
/// Cada avaliação está associada a um utilizador
/// e a um imóvel específico.
///
/// Utilizo o Value Object StarRating para garantir
/// que a classificação contém sempre um valor
/// válido entre 1 e 5 estrelas.
///
/// O objetivo é permitir criar e atualizar avaliações
/// sem comprometer as regras de negócio.
/// </summary>
public class Rating : Entity
{
    public int RatingsId => Id;

    public int RealEstateId { get; private set; }

    public int UserId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    public virtual Users? User { get; private set; }

    public StarRating RatingValue { get; private set; } = null!;

    private Rating()
    {
    }

    private Rating(int realEstateId, int userId, StarRating ratingValue)
    {
        RealEstateId = realEstateId;
        UserId = userId;
        RatingValue = ratingValue;

        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Rating> Create(int realEstateId, int userId, int ratingValue)
    {
        // Valido o identificador do imóvel.
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        // Valido o identificador do utilizador.
        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        // Reutilizo o Value Object para validar
        // a quantidade de estrelas recebida.
        Result<StarRating> ratingResult =
            StarRating.Create(ratingValue);

        if (ratingResult.IsFailure)
        {
            return Result<Rating>.Failure(
                ratingResult.Error
            );
        }

        // Crio a avaliação apenas depois
        // de validar todos os seus dados.
        var rating = new Rating(
            realEstateId,
            userId,
            ratingResult.Value!
        );

        return Result<Rating>.Success(rating);
    }

    public Result UpdateRating(int newRatingValue)
    {
        // Valido o novo número de estrelas.
        Result<StarRating> ratingResult =
            StarRating.Create(newRatingValue);

        if (ratingResult.IsFailure)
        {
            return Result.Failure(
                ratingResult.Error
            );
        }

        StarRating newRating = ratingResult.Value!;

        // Comparo os Value Objects através
        // dos seus valores.
        if (RatingValue.Equals(newRating))
        {
            return Result.Success();
        }

        // Atualizo apenas quando o valor é diferente.
        RatingValue = newRating;

        return Result.Success();
    }
}
