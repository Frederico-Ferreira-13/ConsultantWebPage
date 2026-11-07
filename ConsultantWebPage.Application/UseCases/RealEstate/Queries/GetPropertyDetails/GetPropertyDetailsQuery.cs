namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetPropertyDetails;

/// <summary>
/// Criei esta Query para consultar
/// os detalhes públicos de um imóvel
/// pertencente a determinado consultor.
/// </summary>
public sealed record GetPropertyDetailsQuery(
    int ConsultantId,
    int RealEstateId
);
