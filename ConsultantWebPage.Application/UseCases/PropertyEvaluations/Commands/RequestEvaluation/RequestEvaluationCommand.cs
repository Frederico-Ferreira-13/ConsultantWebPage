namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.RequestEvaluation;

/// <summary>
/// Criei este comando para transportar
/// os dados de um pedido público
/// de avaliação imobiliária.
///
/// Não recebo uma entidade do Domain
/// nem um UserId arbitrário.
///
/// A entidade será criada pelo handler
/// através do factory method Create.
/// </summary>
public sealed record RequestEvaluationCommand(
    int ConsultantId,
    string ClientName,
    string ClientContact,
    string? PropertyType,
    string? Address,
    string? Typology,
    decimal Area,
    string? Condition,
    string? VisitPreference
);
