using System.Collections.Generic;

namespace ConsultantWebPage.Application.UseCases.Leads.Common;

/// <summary>
/// Determina os destinatários das notificações
/// relacionadas com uma lead.
///
/// O proprietário acompanha todas as leads.
/// O consultor recebe as leads atribuídas a si.
///
/// Evita enviar duas notificações ao mesmo
/// utilizador quando o proprietário é também
/// o consultor responsável.
/// </summary>
public static class LeadNotificationRecipients
{
    public static IReadOnlyList<int> Resolve(
        int ownerUserId,
        int? consultantId)
    {
        var recipients = new HashSet<int>();

        if (ownerUserId > 0)
        {
            recipients.Add(ownerUserId);
        }

        if (consultantId is > 0)
        {
            recipients.Add(consultantId.Value);
        }

        return new List<int>(recipients);
    }
}