namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Commands.RejectPropertyVisit;

/// <summary>
/// Representa o pedido para rejeitar
/// uma solicitação de visita.
/// </summary>
public sealed record RejectPropertyVisitCommand(
    int PropertyVisitId);
