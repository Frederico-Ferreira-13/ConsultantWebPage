namespace ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;

/// <summary>
/// Representa uma visita na listagem administrativa.
/// Não expõe diretamente a entidade do Domain.
/// </summary>
public sealed record PropertyVisitListItemDto(
    int PropertyVisitId,
    int RealEstateId,
    int UserId,
    DateTime PreferredDate,
    string Status,
    DateTime CreatedAt,
    string PropertyTitle,
    string? ExternalReferenceId,
    string ClientName
);