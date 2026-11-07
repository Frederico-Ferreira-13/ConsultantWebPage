using System;

namespace ConsultantWebPage.Application.DTOs;

/// <summary>
/// Criei esta classe para representar
/// os dados devolvidos pelo serviço
/// responsável pela geração de tokens JWT.
///
/// Defini as propriedades necessárias
/// para identificar o token gerado,
/// a sua validade e o utilizador autenticado.
///
/// Coloquei esta classe na Application
/// para que o contrato ITokenService
/// não dependa da Infrastructure.
/// </summary>
public class TokenResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTimeOffset Expiration { get; init; }
    public string Email { get; init; } = string.Empty;
    public int UserId { get; init; }
    public string Role { get; init; } = string.Empty;
}
