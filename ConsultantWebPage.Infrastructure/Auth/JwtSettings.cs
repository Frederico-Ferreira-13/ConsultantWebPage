using System;
using System.Text;

namespace ConsultantWebPage.Infrastructure.Auth;

/// <summary>
/// Criei esta classe para representar
/// as configurações utilizadas na autenticação JWT.
///
/// Defini as propriedades necessárias
/// para a assinatura e validação dos tokens,
/// incluindo a chave de segurança,
/// o emissor, o destinatário e o tempo de expiração.
///
/// Implementei o método Validate para impedir
/// a utilização de configurações inválidas.
///
/// Estas configurações serão carregadas
/// pela API através do sistema de configuração
/// do ASP.NET Core.
/// </summary>
public class JwtSettings
{
    private const int MinimumSecurityKeyBytes = 64;

    public string SecurityKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(SecurityKey))
        {
            throw new InvalidOperationException(
                "JWT SecurityKey é obrigatória.");
        }

        int keySizeInBytes =
            Encoding.UTF8.GetByteCount(SecurityKey);

        if (keySizeInBytes < MinimumSecurityKeyBytes)
        {
            throw new InvalidOperationException(
                "JWT SecurityKey deve possuir " +
                "pelo menos 64 bytes para utilizar HS512.");
        }

        if (string.IsNullOrWhiteSpace(Issuer))
        {
            throw new InvalidOperationException(
                "JWT Issuer é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException(
                "JWT Audience é obrigatório.");
        }

        if (ExpirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "JWT ExpirationMinutes deve " +
                "ser superior a zero.");
        }
    }
}
