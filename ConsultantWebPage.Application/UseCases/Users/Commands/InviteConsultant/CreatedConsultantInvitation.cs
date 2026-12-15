namespace ConsultantWebPage.Application.UseCases.Users.Commands.InviteConsultant;

/// <summary>
/// Contém os dados necessários para entregar
/// um convite acabado de criar.
///
/// O token original nunca deve ser devolvido
/// ao Frontend, registado em logs ou persistido
/// sem proteção adequada.
/// </summary>
public sealed record CreatedConsultantInvitation(
    string Email,
    string Token,
    DateTime ExpiresAtUtc
);