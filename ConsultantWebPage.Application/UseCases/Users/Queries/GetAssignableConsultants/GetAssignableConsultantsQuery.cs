namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetAssignableConsultants;

/// <summary>
/// Representa o pedido de consulta dos utilizadores
/// disponíveis para receber leads.
///
/// A identidade do utilizador autenticado é obtida
/// pelo Handler através do ICurrentUserService.
///
/// Não precisamos de receber identificadores
/// ou permissões através do Frontend.
/// </summary>
public sealed record GetAssignableConsultantsQuery;