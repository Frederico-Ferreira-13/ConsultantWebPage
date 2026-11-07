namespace ConsultantWebPage.Application.UseCases.Cities.DTOs;

/// <summary>
/// Criei este DTO para representar
/// os dados de uma cidade nas respostas
/// da Application.
///
/// Utilizo este objeto para disponibilizar
/// apenas as informações necessárias
/// ao frontend, sem expor a entidade City
/// nem as suas relações com imóveis.
/// </summary>
public sealed record CityResponseDto(
    int CityId,
    string CityName,
    string DistrictName
);
