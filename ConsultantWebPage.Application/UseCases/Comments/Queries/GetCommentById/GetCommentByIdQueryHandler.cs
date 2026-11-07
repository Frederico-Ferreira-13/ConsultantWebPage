using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Queries.GetCommentById;

/// <summary>
/// Criei este handler para consultar
/// um comentário através do ID.
///
/// Como a consulta é utilizada
/// num endpoint público, apenas devolvo
/// comentários aprovados e não eliminados.
///
/// Os comentários pendentes devem
/// ser consultados através dos casos
/// de utilização próprios da moderação.
/// </summary>
public class GetCommentByIdQueryHandler
    : IQueryHandler<
        GetCommentByIdQuery,
        Result<CommentEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCommentByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para consultar
    /// um comentário público existente.
///
/// Valido o identificador e verifico
/// se o comentário está aprovado
/// e ainda não foi eliminado.
/// </summary>
    public async Task<Result<CommentEntity>> HandleAsync(
        GetCommentByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.CommentId <= 0)
        {
            return Result<CommentEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do comentário é inválido."));
        }

        var result =
            await _unitOfWork.Comments.GetByIdAsync(
                query.CommentId);

        if (!result.IsSuccessful)
        {
            return Result<CommentEntity>.Failure(
                result.Error);
        }

        CommentEntity comment = result.Value!;

        // Não disponibilizo comentários
        // eliminados ou pendentes de aprovação.
        if (comment.IsDeleted || !comment.IsApproved)
        {
            return Result<CommentEntity>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O comentário não está disponível."));
        }

        return Result<CommentEntity>.Success(comment);
    }
}
