
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using MailKit;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace ConsultantWebPage.Infrastructure.Email;

/// <summary>
/// Envia emails de convite a novos consultores.
///
/// Implementa a interface da Application,
/// mantendo o fornecedor SMTP isolado
/// na camada Infrastructure.
///
/// Permite servidores SMTP locais sem TLS
/// para testes com Mailpit.
/// </summary>
public sealed class ConsultantInvitationEmailSender
    : IConsultantInvitationEmailSender
{
    private readonly SmtpEmailSettings _settings;

    public ConsultantInvitationEmailSender(
        SmtpEmailSettings settings)
    {
        _settings = settings
            ?? throw new ArgumentNullException(
                nameof(settings));

        _settings.Validate();
    }

    public async Task SendInvitationAsync(
        string recipientEmail,
        string recipientName,
        string invitationUrl,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR DADOS
        // ==========================================

        if (string.IsNullOrWhiteSpace(recipientEmail) ||
            string.IsNullOrWhiteSpace(recipientName))
        {
            throw new ArgumentException(
                "Os dados do destinatário são obrigatórios.");
        }

        if (!MailboxAddress.TryParse(
                recipientEmail,
                out MailboxAddress? recipient))
        {
            throw new ArgumentException(
                "O endereço de email do destinatário é inválido.");
        }

        if (!Uri.TryCreate(
                invitationUrl,
                UriKind.Absolute,
                out Uri? invitationUri) ||
            (invitationUri.Scheme != Uri.UriSchemeHttps &&
             !(invitationUri.Scheme == Uri.UriSchemeHttp &&
               invitationUri.IsLoopback)) ||
            !string.IsNullOrEmpty(invitationUri.Fragment))
        {
            throw new ArgumentException(
                "O endereço do convite deve utilizar HTTPS " +
                "ou HTTP local, sem fragmentos.");
        }

        // ==========================================
        // 2. PREPARAR MENSAGEM
        // ==========================================

        string safeName =
            WebUtility.HtmlEncode(recipientName.Trim());

        string safeUrl =
            WebUtility.HtmlEncode(invitationUri.AbsoluteUri);

        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(
                _settings.FromName,
                _settings.FromEmail
            )
        );

        message.To.Add(recipient);

        message.Subject =
            "Convite para integrar a equipa imobiliária";

        string plainText = $"""
            Olá, {recipientName.Trim()}!

            Recebeste um convite para integrar
            a nossa equipa imobiliária.

            Para aceitares o convite e definires
            a tua palavra-passe, abre:

            {invitationUri.AbsoluteUri}

            Este convite tem validade limitada.

            Se não estavas à espera deste convite,
            podes ignorar esta mensagem.
            """;

        string html = $"""
            <!DOCTYPE html>
            <html lang="pt-PT">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport"
                      content="width=device-width, initial-scale=1">
            </head>
            <body style="font-family:Arial,sans-serif;
                         background-color:#f4f6f9;
                         padding:32px;">

                <div style="max-width:560px;
                            margin:auto;
                            background:#ffffff;
                            padding:32px;
                            border-radius:12px;">

                    <h2 style="color:#17243c;">
                        Convite para a equipa
                    </h2>

                    <p>Olá, {safeName}!</p>

                    <p>
                        Foste convidado para integrar
                        a nossa equipa imobiliária.
                    </p>

                    <p>
                        Clica no botão abaixo para
                        aceitares o convite e criares
                        a tua palavra-passe.
                    </p>

                    <p style="margin:32px 0;">
                        <a href="{safeUrl}"
                           style="background:#17243c;
                                  color:#ffffff;
                                  padding:14px 24px;
                                  border-radius:8px;
                                  text-decoration:none;">
                            Aceitar convite
                        </a>
                    </p>

                    <p style="font-size:13px;
                              color:#64748b;">
                        Este convite tem validade limitada.
                        Se não o solicitaste, podes
                        ignorar esta mensagem.
                    </p>
                </div>
            </body>
            </html>
            """;

        message.Body = new Multipart("alternative")
        {
            new TextPart(TextFormat.Plain)
            {
                Text = plainText
            },
            new TextPart(TextFormat.Html)
            {
                Text = html
            }
        };

        // ==========================================
        // 3. DEFINIR SEGURANÇA SMTP
        // ==========================================

        SecureSocketOptions security =
            _settings.Security switch
            {
                "SslOnConnect" =>
                    SecureSocketOptions.SslOnConnect,

                "StartTls" =>
                    SecureSocketOptions.StartTls,

                "None" when _settings.IsLocalServer() =>
                    SecureSocketOptions.None,

                _ => throw new InvalidOperationException(
                    "Configuração de segurança SMTP inválida.")
            };

        using var client = new SmtpClient();

        client.Timeout = 30000;

        // ==========================================
        // 4. LIGAR AO SERVIDOR SMTP
        // ==========================================

        await client.ConnectAsync(
            _settings.Host,
            _settings.Port,
            security,
            cancellationToken
        );

        // ==========================================
        // 5. AUTENTICAR QUANDO NECESSÁRIO
        // ==========================================

        // O Mailpit local não exige autenticação.
        // Servidores externos utilizam credenciais
        // e uma ligação protegida por TLS.

        if (security != SecureSocketOptions.None)
        {
            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password,
                cancellationToken
            );
        }

        // ==========================================
        // 6. ENVIAR EMAIL
        // ==========================================

        // Mantemos a API MailKit que já compilou
        // corretamente na tua solução.

        var sendRequest = new SendRequest(message);

        await client.SendAsync(
            sendRequest,
            cancellationToken
        );

        // ==========================================
        // 7. TERMINAR LIGAÇÃO
        // ==========================================

        await client.DisconnectAsync(
            true,
            cancellationToken
        );
    }
}