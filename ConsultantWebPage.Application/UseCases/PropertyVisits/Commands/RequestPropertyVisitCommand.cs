namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.RequestPropertyVisit;

/// <summary>
/// Representa a intenção de solicitar
/// uma visita a um imóvel.
///
/// O utilizador será identificado
/// através da sessão autenticada.
/// </summary>
public sealed record RequestPropertyVisitCommand(
    int RealEstateId,
    DateTime PreferredDate
);
