using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Representa um convite para integrar um consultor
/// na equipa do proprietário do website.
///
/// O convite não concede acesso à aplicação.
/// Só depois da aceitação é criada uma conta Users
/// com o perfil CONSULTANT.
///
/// Nunca guarda o token original, apenas o seu hash.
/// </summary>
public sealed class ConsultantInvitation : Entity
{
    private const int MaxFullNameLength = 255;
    private const int MaxEmailLength = 255;

    public int InvitationId => Id;

    public int InvitedByUserId { get; private set; }

    public string FullName { get; private set; } =
        string.Empty;

    public string Email { get; private set; } =
        string.Empty;

    public string? PhoneNumber { get; private set; }

    public string TokenHash { get; private set; } =
        string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? AcceptedAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public int? AcceptedUserId { get; private set; }

    private ConsultantInvitation()
    {
    }

    private ConsultantInvitation(
        int invitedByUserId,
        string fullName,
        string email,
        string? phoneNumber,
        string tokenHash,
        DateTime createdAtUtc,
        DateTime expiresAtUtc)
    {
        InvitedByUserId = invitedByUserId;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        TokenHash = tokenHash;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    // ==========================================
    // CRIAR CONVITE
    // ==========================================

    public static Result<ConsultantInvitation> Create(
        int invitedByUserId,
        string? fullName,
        string? email,
        string? phoneNumber,
        string? tokenHash,
        DateTime createdAtUtc,
        DateTime expiresAtUtc)
    {
        if (invitedByUserId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do proprietário é inválido."
            );
        }

        string normalizedName =
            fullName?.Trim() ?? string.Empty;

        string normalizedEmail =
            email?.Trim().ToLowerInvariant()
            ?? string.Empty;

        string normalizedHash =
            tokenHash?.Trim() ?? string.Empty;

        string? normalizedPhone =
            string.IsNullOrWhiteSpace(phoneNumber)
                ? null
                : phoneNumber.Trim();

        // ======================================
        // VALIDAR IDENTIFICAÇÃO
        // ======================================

        if (string.IsNullOrWhiteSpace(normalizedName) ||
            normalizedName.Length > MaxFullNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O nome do consultor é obrigatório e deve ter até 255 caracteres."
            );
        }

        // A validação formal do email será
        // realizada com ContactInfo na Application.
        if (string.IsNullOrWhiteSpace(normalizedEmail) ||
            normalizedEmail.Length > MaxEmailLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O email do consultor é inválido."
            );
        }

        // O Handler gerará um token aleatório seguro
        // e guardará apenas o respetivo SHA-256.
        if (normalizedHash.Length != 64 ||
            !IsHexadecimal(normalizedHash))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O hash do convite é inválido."
            );
        }

        // ======================================
        // VALIDAR DATAS
        // ======================================

        if (createdAtUtc.Kind != DateTimeKind.Utc ||
            expiresAtUtc.Kind != DateTimeKind.Utc ||
            expiresAtUtc <= createdAtUtc)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O período de validade do convite é inválido."
            );
        }

        var invitation = new ConsultantInvitation(
            invitedByUserId,
            normalizedName,
            normalizedEmail,
            normalizedPhone,
            normalizedHash,
            createdAtUtc,
            expiresAtUtc
        );

        return Result<ConsultantInvitation>.Success(
            invitation
        );
    }

    // ==========================================
    // ESTADO DO CONVITE
    // ==========================================

    public bool IsPending(DateTime nowUtc)
    {
        return
            AcceptedAtUtc is null &&
            RevokedAtUtc is null &&
            nowUtc < ExpiresAtUtc;
    }

    public bool IsExpired(DateTime nowUtc)
    {
        return nowUtc >= ExpiresAtUtc;
    }

    // ==========================================
    // ACEITAR CONVITE
    // ==========================================

    /// <summary>
    /// Regista a aceitação após a Application
    /// validar o token e criar a conta.
    ///
    /// Este método não verifica o token original.
    /// Essa responsabilidade pertence ao Handler.
    /// </summary>
    public Result Accept(
        int userId,
        DateTime nowUtc)
    {
        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        if (nowUtc.Kind != DateTimeKind.Utc)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A data de aceitação deve estar em UTC."
            );
        }

        if (!IsPending(nowUtc))
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "O convite não está disponível para aceitação."
            );
        }

        AcceptedUserId = userId;
        AcceptedAtUtc = nowUtc;

        return Result.Success();
    }

    // ==========================================
    // REVOGAR CONVITE
    // ==========================================

    public Result Revoke(DateTime nowUtc)
    {
        if (nowUtc.Kind != DateTimeKind.Utc)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A data de revogação deve estar em UTC."
            );
        }

        if (!IsPending(nowUtc))
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "Não é possível revogar este convite."
            );
        }

        RevokedAtUtc = nowUtc;

        return Result.Success();
    }

    // ==========================================
    // FUNÇÃO AUXILIAR
    // ==========================================

    private static bool IsHexadecimal(string value)
    {
        foreach (char character in value)
        {
            bool isHexadecimal =
                character >= '0' && character <= '9' ||
                character >= 'a' && character <= 'f' ||
                character >= 'A' && character <= 'F';

            if (!isHexadecimal)
            {
                return false;
            }
        }

        return true;
    }
}