namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageForProperty;

/// <summary>
/// Criei esta Query para consultar
/// a classificação média de um imóvel.
/// </summary>
public sealed record GetAverageForPropertyQuery(
    int RealEstateId
);
