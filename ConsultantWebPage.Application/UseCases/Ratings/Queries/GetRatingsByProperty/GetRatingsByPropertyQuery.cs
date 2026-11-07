namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetRatingsByProperty;

/// <summary>
/// Criei esta Query para consultar
/// as classificações associadas a um imóvel.
/// </summary>
public sealed record GetRatingsByPropertyQuery(
    int RealEstateId
);
