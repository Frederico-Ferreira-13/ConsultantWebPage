namespace ConsultantWebPage.Application.UseCases.Auth.Commands.Login;

/// <summary>
/// Criei este comando para transportar
/// os dados necessários à autenticação.
///
/// Utilizo uma classe em vez de um record
/// para evitar que a password seja incluída
/// automaticamente numa representação textual.
/// </summary>
public sealed class LoginCommand
{
    public string Identifier { get; }

    public string Password { get; }

    public LoginCommand(
        string identifier,
        string password)
    {
        Identifier = identifier;
        Password = password;
    }
}
