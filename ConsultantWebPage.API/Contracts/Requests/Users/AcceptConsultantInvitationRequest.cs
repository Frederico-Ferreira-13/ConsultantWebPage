namespace ConsultantWebPage.API.Contracts.Requests;

/// <summary>
/// Dados necessários para aceitar
/// um convite de consultor.
///
/// O nome completo, email e perfil de acesso
/// são obtidos a partir do convite guardado
/// na base de dados.
///
/// O utilizador define apenas o username
/// e a sua palavra-passe.
/// </summary>
public sealed record AcceptConsultantInvitationRequest(
    string Token,
    string UserName,
    string Password
);
