namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageRatingForConsultant;

/// <summary>
/// Criei esta Query para consultar
/// a média das classificações recebidas
/// pelos imóveis de um consultor.
/// </summary>
public sealed record GetAverageRatingForConsultantQuery(
    int ConsultantId
);
