using System;
using ConsultantWebPage.Application.UseCases.Cities.DTOs;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Cities.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão das entidades City
/// para os DTOs da Application.
///
/// Utilizo métodos de extensão
/// para manter o mapeamento explícito,
/// simples e independente de bibliotecas externas.
/// </summary>
public static class CityMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma entidade City num CityResponseDto.
///
/// Seleciono apenas o identificador,
/// o nome da cidade e o distrito.
///
/// Não incluo a navegação RealEstates,
/// evitando expor dados desnecessários
/// ou criar referências circulares.
/// </summary>
    public static CityResponseDto ToResponseDto(
        this City city)
    {
        ArgumentNullException.ThrowIfNull(city);

        return new CityResponseDto(
            CityId: city.CityId,
            CityName: city.CityName,
            DistrictName: city.DistrictName
        );
    }
}
