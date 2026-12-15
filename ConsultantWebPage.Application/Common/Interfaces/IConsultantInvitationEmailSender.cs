using System.Threading;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.Common.Interfaces;

/// <summary>
/// Define o contrato para o envio de emails
/// de convite aos consultores.
///
/// A Application desconhece qual é
/// o fornecedor responsável pelo envio.
/// </summary>
public interface IConsultantInvitationEmailSender
{
    Task SendInvitationAsync(
        string recipientEmail,
        string recipientName,
        string invitationUrl,
        CancellationToken cancellationToken = default);
}