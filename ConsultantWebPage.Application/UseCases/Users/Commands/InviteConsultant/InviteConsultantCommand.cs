namespace ConsultantWebPage.Application.UseCases.Users.Commands.InviteConsultant;

/// <summary>
/// Representa o pedido de convite
/// de um consultor para a equipa.
/// </summary>
public sealed record InviteConsultantCommand(
    string FullName,
    string Email,
    string? PhoneNumber
);