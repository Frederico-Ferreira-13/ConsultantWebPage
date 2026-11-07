namespace ConsultantWebPage.Application.UseCases.Users.Commands.DeleteUser;

/// <summary>
/// Criei este comando para solicitar
/// a eliminação lógica de uma conta.
/// </summary>
public sealed record DeleteUserCommand(int UserId);
