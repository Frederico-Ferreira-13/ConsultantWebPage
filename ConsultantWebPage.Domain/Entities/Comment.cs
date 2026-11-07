using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os comentários
/// publicados pelos utilizadores nos imóveis.
///
/// Cada comentário pertence a um imóvel e a um utilizador,
/// podendo também ser uma resposta a outro comentário.
///
/// O objetivo é controlar a criação, edição, aprovação
/// e eliminação lógica dos comentários, garantindo
/// que as regras de negócio são respeitadas.
/// </summary>
public class Comment : Entity
{
    private const int MaxCommentLength = 1000;
    private const int MaxEditingDays = 30;

    private const string DeletedCommentText =
        "[Comentário eliminado]";


    public int CommentId => Id;

    public int RealEstateId { get; private set; }
    public int UserId { get; private set; }

    public string CommentText { get; private set; } = string.Empty;

    public string OriginalComment { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }
    public DateTime LastUpdatedAt { get; private set; }

    public bool IsEdited { get; private set; }
    public bool IsDeleted { get; private set; }
    public bool IsApproved { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public int? ParentCommentId { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    public virtual Users? User { get; private set; }

    private Comment() { }

    private Comment(int realEstateId, int userId, string commentText, int? parentCommentId)
    {
        RealEstateId = realEstateId;
        UserId = userId;

        CommentText = commentText;
        OriginalComment = commentText;

        ParentCommentId = parentCommentId;

        DateTime now = DateTime.UtcNow;

        CreatedAt = now;
        LastUpdatedAt = now;

        IsEdited = false;
        IsDeleted = false;
        IsApproved = false;
    }

    public static Result<Comment> Create(int realEstateId, int userId, string commentText, int? parentCommentId = null)
    {
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        if (parentCommentId.HasValue &&
            parentCommentId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do comentário principal é inválido."
            );
        }

        string normalizedText =
            commentText?.Trim() ?? string.Empty;

        Error? validationError = ValidateText(normalizedText);

        if (validationError is not null)
        {
            return Result<Comment>.Failure(
                validationError.Value
            );
        }

        var comment = new Comment(
            realEstateId,
            userId,
            normalizedText,
            parentCommentId
        );

        return Result<Comment>.Success(comment);
    }

    public Result Update(string newCommentText)
    {
        if (IsDeleted)
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "Não é possível editar um comentário eliminado."
            );
        }

        string normalizedText =
            newCommentText?.Trim() ?? string.Empty;

        Error? validationError = ValidateText(normalizedText);

        if (validationError is not null)
        {
            return Result.Failure(validationError.Value);
        }

        DateTime now = DateTime.UtcNow;

        if (now - CreatedAt > TimeSpan.FromDays(MaxEditingDays))
        {
            return Error.Conflict(
                ErrorCodes.Business.RuleViolation,
                "Não é possível editar comentários com mais de 30 dias."
            );
        }

        if (CommentText == normalizedText)
        {
            return Result.Success();
        }

        CommentText = normalizedText;

        LastUpdatedAt = now;
        IsEdited = true;

        IsApproved = false;

        return Result.Success();
    }

    public Result Delete()
    {
        if (IsDeleted)
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "O comentário já está eliminado."
            );
        }

        DateTime now = DateTime.UtcNow;

        IsDeleted = true;
        DeletedAt = now;

        CommentText = DeletedCommentText;

        IsApproved = false;

        LastUpdatedAt = now;

        return Result.Success();
    }

    public Result Approve()
    {
        if (IsDeleted)
        {
            return Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "Não é possível aprovar um comentário eliminado."
            );
        }

        if (IsApproved)
        {
            return Result.Success();
        }

        IsApproved = true;
        LastUpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    private static Error? ValidateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O comentário é obrigatório."
            );
        }

        if (text.Length > MaxCommentLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O comentário não pode exceder {MaxCommentLength} caracteres."
            );
        }

        return null;
    }
}
