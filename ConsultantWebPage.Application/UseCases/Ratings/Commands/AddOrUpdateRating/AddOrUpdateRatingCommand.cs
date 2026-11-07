namespace ConsultantWebPage.Application.UseCases.Ratings.Commands.AddOrUpdateRating;

/// <summary>
/// Criei este comando para criar
/// ou atualizar a classificação de um imóvel.
///
/// Recebo o identificador do imóvel
/// e o número de estrelas pretendido.
///
/// Não recebo UserId, porque a identidade
/// será obtida através da autenticação.
/// </summary>
public sealed record AddOrUpdateRatingCommand(
    int RealEstateId,
    int Stars
);
