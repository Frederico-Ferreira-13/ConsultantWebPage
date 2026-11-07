namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetRealEstateById;

/// <summary>
/// Criei esta Query para consultar
/// os dados de gestão de um imóvel.
///
/// A identidade e a autorização
/// serão verificadas no handler.
/// </summary>
public sealed record GetRealEstateByIdQuery(
    int RealEstateId
);
