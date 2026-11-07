using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Ratings.DTOs;
using RatingEntity = ConsultantWebPage.Domain.Entities.Rating;

namespace ConsultantWebPage.Application.UseCases.Ratings.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão das entidades Rating
/// para os DTOs da Application.
///
/// Utilizo métodos de extensão
/// para manter o mapeamento simples
/// e sem bibliotecas externas.
///
/// Converto o Value Object StarRating
/// no seu valor inteiro.
/// </summary>
public static class RatingMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma classificação num DTO de resposta.
///
/// Utilizo RatingValue.Value para obter
/// o número de estrelas validado pelo Domain.
/// </summary>
    public static RatingResponseDto ToResponseDto(
        this RatingEntity rating)
    {
        ArgumentNullException.ThrowIfNull(rating);

        return new RatingResponseDto(
            RatingId: rating.RatingsId,
            RealEstateId: rating.RealEstateId,
            Stars: rating.RatingValue.Value,
            CreatedAt: rating.CreatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de Ratings em DTOs.
///
/// Reutilizo o mapeamento individual
/// para evitar duplicação de código.
/// </summary>
    public static IReadOnlyList<RatingResponseDto> ToResponseDtos(
        this IEnumerable<RatingEntity> ratings)
    {
        ArgumentNullException.ThrowIfNull(ratings);

        return ratings
            .Select(rating => rating.ToResponseDto())
            .ToList();
    }
}
