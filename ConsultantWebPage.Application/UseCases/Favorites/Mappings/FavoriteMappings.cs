using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Favorites.DTOs;
using FavoriteEntity = ConsultantWebPage.Domain.Entities.Favorite;

namespace ConsultantWebPage.Application.UseCases.Favorites.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão das entidades Favorite
/// para os DTOs da Application.
///
/// Utilizo métodos de extensão
/// para manter o mapeamento explícito
/// e sem dependências externas.
///
/// Não incluo as propriedades de navegação
/// para Users ou RealEstate.
/// </summary>
public static class FavoriteMappings
{
    /// <summary>
    /// Defini este método para converter
    /// um favorito num DTO de resposta.
///
/// Seleciono o identificador do favorito,
/// o imóvel associado e a data de criação.
/// </summary>
    public static FavoriteResponseDto ToResponseDto(
        this FavoriteEntity favorite)
    {
        ArgumentNullException.ThrowIfNull(favorite);

        return new FavoriteResponseDto(
            FavoriteId: favorite.FavoriteId,
            RealEstateId: favorite.RealEstateId,
            CreatedAt: favorite.CreatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de favoritos
/// numa coleção de DTOs.
///
/// Reutilizo ToResponseDto
/// para evitar duplicação
/// da lógica de conversão.
/// </summary>
    public static IReadOnlyList<FavoriteResponseDto> ToResponseDtos(
        this IEnumerable<FavoriteEntity> favorites)
    {
        ArgumentNullException.ThrowIfNull(favorites);

        return favorites
            .Select(favorite => favorite.ToResponseDto())
            .ToList();
    }
}
