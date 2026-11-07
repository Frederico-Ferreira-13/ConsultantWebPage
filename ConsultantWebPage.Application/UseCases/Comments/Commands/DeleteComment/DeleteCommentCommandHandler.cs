using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Commands.DeleteComment;

/// <summary>
/// Criei este handler para gerir
/// a eliminação lógica de comentários.
///
/// Verifico se o utilizador está autenticado
/// e se é o autor do comentário.
///
/// Utilizo o método Delete da entidade,
/// preservando o registo na base de dados.
///
/// Desta forma, impeço que um utilizador
/// elimine comentários de outros autores.
/// </summary>
public class DeleteCommentCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteCommentCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteCommentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para eliminar
    /// logicamente um comentário do próprio autor.
///
/// Confirmo a identidade e a autoria,
/// preservando o resultado quando
/// o comentário já está eliminado.
/// </summary>
    public async Task<Result> HandleAsync(
        DeleteCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CommentId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do comentário é inválido."));
        }

        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "Utilizador não autenticado."));
        }

        var existingResult =
            await _unitOfWork.Comments.GetByIdAsync(
                command.CommentId);

        if (!existingResult.IsSuccessful)
        {
            return Result.Failure(existingResult.Error);
        }

        CommentEntity comment = existingResult.Value!;

        // Impede a eliminação de comentários
        // que pertencem a outros utilizadores.
        if (comment.UserId != currentUserResult.Value)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Só o autor pode eliminar este comentário."));
        }

        // Mantenho a operação idempotente
        // apenas depois de confirmar a autoria.
        if (comment.IsDeleted)
        {
            return Result.Success(
                "O comentário já se encontra eliminado.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Aplico a eliminação lógica
                // através da entidade do Domain.
                var deleteResult = comment.Delete();

                if (!deleteResult.IsSuccessful)
                {
                    return Result.Failure(
                        deleteResult.Error);
                }

                var repositoryResult =
                    await _unitOfWork.Comments.UpdateAsync(
                        comment);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result.Failure(
                        repositoryResult.Error);
                }

                return Result.Success(
                    "Comentário eliminado com sucesso.");
            },
            "Erro ao eliminar o comentário.");
    }
}
