namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetEvaluationDetails;

/// <summary>
/// Criei esta Query para consultar
/// os detalhes de um pedido
/// de avaliação imobiliária.
///
/// Utilizo o identificador para localizar
/// a avaliação pretendida.
/// </summary>
public sealed record GetEvaluationDetailsQuery(
    int EvaluationId
);
