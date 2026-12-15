namespace ConsultantWebPage.API.Contracts.Requests;

/// <summary>
/// Dados fornecidos pelo proprietário do website
/// para convidar um consultor para a equipa.
///
/// O perfil de acesso e a identidade
/// do proprietário não são recebidos
/// através do pedido HTTP.
/// </summary>
public sealed record InviteConsultantRequest(
    string FullName,
    string Email,
    string? PhoneNumber
);