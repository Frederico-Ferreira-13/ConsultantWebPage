using System;

namespace ConsultantWebPage.Application.UseCases.Ratings.DTOs;

/// <summary>
/// Criei este DTO para representar
/// a classificação atribuída a um imóvel.
///
/// Utilizo este objeto para devolver
/// os dados necessários ao frontend,
/// sem expor as entidades de navegação
/// User e RealEstate.
///
/// Não incluo o UserId na resposta pública,
/// porque não é necessário identificar
/// o utilizador que atribuiu as estrelas.
/// </summary>
public sealed record RatingResponseDto(
    int RatingId,
    int RealEstateId,
    int Stars,
    DateTime CreatedAt
);
