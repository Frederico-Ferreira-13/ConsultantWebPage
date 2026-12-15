namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.ConfirmPropertyVisit;

/// <summary>
/// Representa o pedido para confirmar
/// uma solicitação de visita.
/// </summary>
public sealed record ConfirmPropertyVisitCommand(
    int PropertyVisitId);
