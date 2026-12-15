using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Representa uma mensagem de convite pendente
/// de envio através da Outbox.
/// </summary>
public sealed class InvitationOutboxMessage : Entity
{
    private const int MaxAttempts = 5;

    public int OutboxMessageId => Id;

    public string InvitationTokenHash { get; private set; }
        = string.Empty;

    public string RecipientEmail { get; private set; }
        = string.Empty;

    public string RecipientName { get; private set; }
        = string.Empty;

    public string ProtectedToken { get; private set; }
        = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? SentAtUtc { get; private set; }

    public DateTime? NextAttemptAtUtc { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    // Reserva exclusiva de processamento.
    public Guid? LeaseId { get; private set; }

    public DateTime? LeaseUntilUtc { get; private set; }

    private InvitationOutboxMessage()
    {
    }

    private InvitationOutboxMessage(
        string invitationTokenHash,
        string recipientEmail,
        string recipientName,
        string protectedToken,
        DateTime createdAtUtc)
    {
        InvitationTokenHash = invitationTokenHash;
        RecipientEmail = recipientEmail;
        RecipientName = recipientName;
        ProtectedToken = protectedToken;
        CreatedAtUtc = createdAtUtc;
        NextAttemptAtUtc = createdAtUtc;
        AttemptCount = 0;
    }

    public static Result<InvitationOutboxMessage> Create(
        string? invitationTokenHash,
        string? recipientEmail,
        string? recipientName,
        string? protectedToken,
        DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(invitationTokenHash) ||
            invitationTokenHash.Length != 64)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do convite é inválido.");
        }

        if (string.IsNullOrWhiteSpace(recipientEmail) ||
            recipientEmail.Length > 255 ||
            string.IsNullOrWhiteSpace(recipientName) ||
            recipientName.Length > 255)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O destinatário é inválido.");
        }

        if (string.IsNullOrWhiteSpace(protectedToken))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O token protegido é obrigatório.");
        }

        if (createdAtUtc.Kind != DateTimeKind.Utc)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A data deve estar em UTC.");
        }

        return Result<InvitationOutboxMessage>.Success(
            new InvitationOutboxMessage(
                invitationTokenHash.Trim(),
                recipientEmail.Trim().ToLowerInvariant(),
                recipientName.Trim(),
                protectedToken,
                createdAtUtc));
    }

    public bool IsPending(DateTime nowUtc)
    {
        return SentAtUtc is null &&
               AttemptCount < MaxAttempts &&
               NextAttemptAtUtc.HasValue &&
               NextAttemptAtUtc.Value <= nowUtc &&
               (!LeaseUntilUtc.HasValue ||
                LeaseUntilUtc.Value <= nowUtc);
    }

    public void MarkAsSent(DateTime nowUtc)
    {
        SentAtUtc = nowUtc;
        NextAttemptAtUtc = null;
        LeaseId = null;
        LeaseUntilUtc = null;
        LastError = null;
    }

    public void RegisterFailure(DateTime nowUtc, string error)
    {
        AttemptCount++;

        LeaseId = null;
        LeaseUntilUtc = null;

        if (AttemptCount >= MaxAttempts)
        {
            NextAttemptAtUtc = null;
        }
        else
        {
            int delayMinutes = Math.Min(
                60,
                (int)Math.Pow(2, Math.Min(AttemptCount, 6)));

            NextAttemptAtUtc =
                nowUtc.AddMinutes(delayMinutes);
        }

        // Nunca guardar mensagens de exceção SMTP
        // diretamente: podem conter dados sensíveis.
        LastError = string.IsNullOrWhiteSpace(error)
            ? "Falha na entrega."
            : error.Length > 500
                ? error[..500]
                : error;
    }
}