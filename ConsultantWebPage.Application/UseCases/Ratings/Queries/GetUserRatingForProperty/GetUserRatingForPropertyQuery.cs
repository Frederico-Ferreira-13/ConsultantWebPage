namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetUserRatingForProperty;

/// <summary>
/// Criei esta Query para consultar
/// a classificação atribuída pelo utilizador
/// autenticado a determinado imóvel.
///
/// Não recebo UserId para impedir
/// consultas arbitrárias a outras contas.
/// </summary>
public sealed record GetUserRatingForPropertyQuery(
    int RealEstateId
);
