namespace ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;

/// <summary>
/// Representa os dados devolvidos
/// após uma solicitação de visita.
/// </summary>
public sealed record PropertyVisitResponseDto(
    int PropertyVisitId,
    int RealEstateId,
    DateTime PreferredDate,
    string Status,
    DateTime CreatedAt
);
