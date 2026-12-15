namespace ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadAssignmentHistory;

/// <summary>
/// Solicita o histórico de atribuições
/// de uma Lead específica.
///
/// A identidade do utilizador autenticado
/// é obtida no Handler.
/// </summary>
public sealed record GetLeadAssignmentHistoryQuery(
    int LeadId
);