namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetFeaturedProperties;

/// <summary>
/// Criei esta Query para consultar
/// os imóveis em destaque
/// de um consultor.
/// </summary>
public sealed record GetFeaturedPropertiesQuery(
    int ConsultantId,
    int Count = 6
);
