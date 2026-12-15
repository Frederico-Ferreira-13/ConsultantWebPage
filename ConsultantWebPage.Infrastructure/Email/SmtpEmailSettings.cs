using System;
using System.Net;

namespace ConsultantWebPage.Infrastructure.Email;

/// <summary>
/// Configurações utilizadas para comunicar
/// com o servidor SMTP.
///
/// Permite SMTP sem TLS apenas para
/// servidores locais de desenvolvimento.
/// </summary>
public sealed class SmtpEmailSettings
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 587;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FromEmail { get; set; } = string.Empty;

    public string FromName { get; set; } =
        "Equipa Imobiliária";

    public string Security { get; set; } = "StartTls";

    /// <summary>
    /// Confirma se o servidor SMTP é local.
    /// </summary>
    public bool IsLocalServer()
    {
        string host = Host.Trim();

        if (host.Equals(
            "localhost",
            StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return IPAddress.TryParse(host, out var address)
            && IPAddress.IsLoopback(address);
    }

    /// <summary>
    /// Valida as configurações SMTP.
    ///
    /// Ligações sem TLS só são permitidas
    /// para servidores locais.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Host) ||
            Port is < 1 or > 65535 ||
            string.IsNullOrWhiteSpace(FromEmail) ||
            string.IsNullOrWhiteSpace(FromName))
        {
            throw new InvalidOperationException(
                "As configurações SMTP estão incompletas.");
        }

        if (Security != "StartTls" &&
            Security != "SslOnConnect" &&
            Security != "None")
        {
            throw new InvalidOperationException(
                "A segurança SMTP deve ser StartTls, " +
                "SslOnConnect ou None.");
        }

        // Não permitimos SMTP sem TLS
        // para servidores externos.
        if (Security == "None")
        {
            if (!IsLocalServer())
            {
                throw new InvalidOperationException(
                    "SMTP sem TLS só é permitido " +
                    "para servidores locais.");
            }

            // O modo de testes não utiliza
            // autenticação SMTP.
            if (!string.IsNullOrWhiteSpace(Username) ||
                !string.IsNullOrWhiteSpace(Password))
            {
                throw new InvalidOperationException(
                    "SMTP local sem TLS não deve " +
                    "utilizar credenciais.");
            }

            return;
        }

        // Para servidores SMTP com TLS,
        // exigimos credenciais completas.
        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            throw new InvalidOperationException(
                "As credenciais SMTP são obrigatórias " +
                "para esta configuração.");
        }
    }
}