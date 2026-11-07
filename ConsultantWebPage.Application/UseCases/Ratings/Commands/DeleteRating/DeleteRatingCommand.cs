namespace ConsultantWebPage.Application.UseCases.Ratings.Commands.DeleteRating;

/// <summary>
/// Criei este comando para solicitar
/// a eliminação de uma classificação
/// através do seu identificador.
///
/// O utilizador que realiza a operação
/// será identificado pelo handler.
/// </summary>
public sealed record DeleteRatingCommand(int RatingId);
