using System;
using ConsultantWebPage.Application.Common.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace ConsultantWebPage.Infrastructure.Security;

/// <summary>
/// Protege os tokens dos convites antes
/// de serem guardados na Outbox.
///
/// Utiliza ASP.NET Core Data Protection
/// com uma finalidade específica.
/// </summary>
public sealed class InvitationTokenProtector
    : IInvitationTokenProtector
{
    private readonly IDataProtector _protector;

    public InvitationTokenProtector(
        IDataProtectionProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);

        _protector = provider.CreateProtector(
            "ConsultantWebPage",
            "ConsultantInvitations",
            "InvitationTokens",
            "v1"
        );
    }

    public string Protect(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException(
                "O token do convite é obrigatório.",
                nameof(token)
            );
        }

        return _protector.Protect(token);
    }

    public string Unprotect(string protectedToken)
    {
        if (string.IsNullOrWhiteSpace(protectedToken))
        {
            throw new ArgumentException(
                "O token protegido é obrigatório.",
                nameof(protectedToken)
            );
        }

        return _protector.Unprotect(protectedToken);
    }
}