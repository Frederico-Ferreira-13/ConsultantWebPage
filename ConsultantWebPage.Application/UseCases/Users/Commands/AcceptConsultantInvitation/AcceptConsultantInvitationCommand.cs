namespace ConsultantWebPage.Application.UseCases.Users.Commands.AcceptConsultantInvitation;

/// <summary>
/// Representa a aceitação de um convite
/// por um novo consultor.
///
/// O token identifica o convite.
/// O consultor escolhe o nome de utilizador
/// e define a sua própria palavra-passe.
///
/// O perfil CONSULTANT será atribuído
/// exclusivamente pelo Backend.
/// </summary>
public sealed record AcceptConsultantInvitationCommand(
    string Token,
    string UserName,
    string Password
);
