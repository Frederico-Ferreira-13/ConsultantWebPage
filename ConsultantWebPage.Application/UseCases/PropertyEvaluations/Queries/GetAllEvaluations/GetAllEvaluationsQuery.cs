namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetAllEvaluations;

/// <summary>
/// Criei esta Query para solicitar
/// a lista de avaliações disponíveis
/// para o utilizador autenticado.
///
/// Não recebo UserId nem ConsultantId,
/// porque a identidade será obtida
/// através de ICurrentUserService.
/// </summary>
public sealed record GetAllEvaluationsQuery;
