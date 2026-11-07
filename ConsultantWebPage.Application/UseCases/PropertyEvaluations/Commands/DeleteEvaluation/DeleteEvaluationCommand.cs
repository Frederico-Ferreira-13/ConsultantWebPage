namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.DeleteEvaluation;

/// <summary>
/// Criei este comando para solicitar
/// a eliminação de um pedido
/// de avaliação imobiliária.
/// </summary>
public sealed record DeleteEvaluationCommand(
    int EvaluationId
);
