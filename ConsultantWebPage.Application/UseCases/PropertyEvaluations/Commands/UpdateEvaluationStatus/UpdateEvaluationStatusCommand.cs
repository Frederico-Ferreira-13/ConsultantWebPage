namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.UpdateEvaluationStatus;

/// <summary>
/// Criei este comando para representar
/// a alteração do estado
/// de um pedido de avaliação.
///
/// Recebo o identificador da avaliação
/// e o novo estado pretendido.
/// </summary>
public sealed record UpdateEvaluationStatusCommand(
    int EvaluationId,
    string NewStatus
);
