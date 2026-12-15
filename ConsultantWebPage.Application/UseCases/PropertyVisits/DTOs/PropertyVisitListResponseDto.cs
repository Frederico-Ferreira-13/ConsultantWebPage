namespace ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;

/// <summary>
/// Representa uma página de visitas,
/// incluindo o número total de resultados.
/// </summary>
public sealed record PropertyVisitListResponseDto(
    IReadOnlyList<PropertyVisitListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize);