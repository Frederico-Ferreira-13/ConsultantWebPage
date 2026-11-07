namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetUserByIdentifier;

/// <summary>
/// Criei esta Query para localizar uma conta
/// através do email ou nome de utilizador.
/// </summary>
public sealed record GetUserByIdentifierQuery(
    string Identifier
);
