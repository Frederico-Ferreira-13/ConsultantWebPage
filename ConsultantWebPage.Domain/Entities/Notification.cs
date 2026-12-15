using System;
using ConsultantWebPage.Domain.Enums;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

public class Notification : Entity
{
    private const int MaxTitleLength = 150;
    private const int MaxMessageLength = 1000;

    public int NotificationId  => Id;

    public int RecipientUserId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public NotificationType Type { get; private set; }

    public int? RelatedEntityId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? ReadAtUtc { get; private set; }

    public bool IsRead => ReadAtUtc.HasValue;

    private Notification() { }

    private Notification(
        int recipientUserId,
        string title,
        string message,
        NotificationType type,
        int? relatedEntityId,
        DateTime createdAtUtc)
    {
        RecipientUserId = recipientUserId;
        Title = title;
        Message = message;
        Type = type;
        RelatedEntityId = relatedEntityId;
        CreatedAtUtc = createdAtUtc;
        ReadAtUtc = null;
    }

    /// <summary>
    /// Cria uma notificação depois
    /// de validar os dados recebidos.
    ///
    /// Não permite criar notificações
    /// diretamente com dados inválidos.
    /// </summary>
    public static Result<Notification> Create(
        int recipientUserId,
        string? title,
        string? message,
        NotificationType type,
        int? relatedEntityId = null)
    {
        string normalizedTitle =
            title?.Trim() ?? string.Empty;

        string normalizedMessage =
            message?.Trim() ?? string.Empty;

        Error? error = Validate(
            recipientUserId,
            normalizedTitle,
            normalizedMessage,
            type,
            relatedEntityId);

        if (error is not null)
        {
            return Result<Notification>.Failure(
                error.Value);
        }

        var notification = new Notification(
            recipientUserId,
            normalizedTitle,
            normalizedMessage,
            type,
            relatedEntityId,
            DateTime.UtcNow);

        return Result<Notification>.Success(
            notification);
    }

    /// <summary>
    /// Marca uma notificação como lida.
    ///
    /// Se já estiver lida, não altera
    /// novamente a data de leitura.
    /// </summary>
    public Result MarkAsRead()
    {
        if (IsRead)
        {
            return Result.Success();
        }

        ReadAtUtc = DateTime.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Centraliza as validações
    /// necessárias para criar
    /// uma notificação válida.
    /// </summary>
    private static Error? Validate(
        int recipientUserId,
        string title,
        string message,
        NotificationType type,
        int? relatedEntityId)
    {
        if (recipientUserId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O destinatário da notificação é inválido.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O título da notificação é obrigatório.");
        }

        if (title.Length > MaxTitleLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O título não pode exceder {MaxTitleLength} caracteres.");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A mensagem da notificação é obrigatória.");
        }

        if (message.Length > MaxMessageLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A mensagem não pode exceder {MaxMessageLength} caracteres.");
        }

        if (!Enum.IsDefined(type))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O tipo de notificação é inválido.");
        }

        if (relatedEntityId.HasValue &&
            relatedEntityId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da entidade relacionada é inválido.");
        }

        return null;
    }
}
