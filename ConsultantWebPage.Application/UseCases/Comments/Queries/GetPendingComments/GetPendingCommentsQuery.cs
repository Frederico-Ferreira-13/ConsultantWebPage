namespace ConsultantWebPage.Application.UseCases.Comments.Queries.GetPendingComments;

/// <summary>
/// Criei esta Query para solicitar
/// a lista de comentários
/// pendentes de aprovação.
///
/// Não recebo identificadores
/// ou informações de autorização,
/// porque a identidade do administrador
/// é obtida através da sessão autenticada.
///
/// Esta consulta permite alimentar
/// o futuro painel de moderação.
/// </summary>
public record GetPendingCommentsQuery;
