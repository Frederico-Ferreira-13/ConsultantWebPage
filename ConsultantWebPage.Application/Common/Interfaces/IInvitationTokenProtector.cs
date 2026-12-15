namespace ConsultantWebPage.Application.Common.Interfaces;

/// <summary>
/// Define a proteção dos tokens utilizados
/// nos convites de consultores.
///
/// A Application não conhece os detalhes
/// da implementação criptográfica.
/// </summary>
public interface IInvitationTokenProtector
{
    string Protect(string token);

    string Unprotect(string protectedToken);
}
