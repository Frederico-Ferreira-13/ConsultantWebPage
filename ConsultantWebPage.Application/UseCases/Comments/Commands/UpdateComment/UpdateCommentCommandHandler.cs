using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Commands.UpdateComment;

/// <summary>
/// Criei este handler para atualizar
/// comentários publicados pelos utilizadores.
///
/// Confirmo que o utilizador autenticado
/// é o autor do comentário.
///
/// Utilizo o método Update do Domain
/// para validar o novo texto e respeitar
/// o limite de 30 dias para edição.
///
/// Quando o texto é alterado,
/// a entidade volta a colocar
/// o comentário pendente de aprovação.
/// </summary>
public class UpdateCommentCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateCommentCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateCommentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para atualizar
    /// o texto de um comentário existente.
///
/// Verifico a identidade e a autoria
/// antes de modificar a entidade.
///
/// Delego as regras de edição ao Domain
/// e confirmo as alterações numa transação.
/// </summary>
    public async Task<Result> HandleAsync(
        UpdateCommentCommand command,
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
            return Result.Failure(
                existingResult.Error);
        }

        CommentEntity comment = existingResult.Value!;

        if (comment.IsDeleted)
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O comentário não está disponível."));
        }

        // Apenas o autor pode editar
        // o conteúdo do comentário.
        if (comment.UserId != currentUserResult.Value)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Só o autor pode editar este comentário."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // O Domain valida o texto,
                // o prazo de edição e o estado
                // atual do comentário.
                var updateResult = comment.Update(
                    command.NewCommentText);

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(
                        updateResult.Error);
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
                    "Comentário atualizado com sucesso.");
            },
            "Erro ao atualizar o comentário.");
    }
}
