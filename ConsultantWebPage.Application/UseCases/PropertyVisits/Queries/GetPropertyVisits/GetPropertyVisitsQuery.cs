namespace ConsultantWebPage.Application.UseCases.PropertyVisits
    .Queries.GetPropertyVisits;

/// <summary>
/// Pedido para consultar as visitas
/// de um determinado estado.
/// </summary>
public sealed record GetPropertyVisitsQuery(
    string Status = "Pending",
    int Page = 1,
    int PageSize = 20);
