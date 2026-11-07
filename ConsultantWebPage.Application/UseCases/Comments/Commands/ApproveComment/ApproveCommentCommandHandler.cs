using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Commands.ApproveComment;

/// <summary>
/// Criei este handler para gerir
/// a aprovação de comentários.
///
/// Permito esta operação apenas
/// a utilizadores ativos, aprovados
/// e com o perfil de Administrador.
///
/// Utilizo ICurrentUserService para identificar
/// o utilizador autenticado.
///
/// Consulto a role através do UnitOfWork,
/// evitando confiar em valores recebidos
/// diretamente do cliente.
///
/// Utilizo o método Approve da entidade Comment
/// para aplicar as regras do Domain.
///
/// Confirmo a alteração através
/// do TransactionalHandlerBase.
/// </summary>
public class ApproveCommentCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<ApproveCommentCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public ApproveCommentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para aprovar
    /// um comentário pendente de moderação.
///
/// Verifico primeiro a autenticação
/// e as permissões do administrador.
///
/// Depois confirmo que o comentário existe
/// e que ainda não foi eliminado.
///
/// Finalmente aplico a aprovação
/// e guardo as alterações numa transação.
/// </summary>
    public async Task<Result> HandleAsync(
        ApproveCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Valido o identificador recebido.
        if (command.CommentId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do comentário é inválido."));
        }

        // Identifico o utilizador autenticado.
        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        // Consulto a conta para verificar
        // o seu estado atual.
        var userResult = await _unitOfWork.Users.GetByIdAsync(
            currentUserResult.Value);

        if (!userResult.IsSuccessful ||
            userResult.Value is null ||
            !userResult.Value.IsActive ||
            userResult.Value.IsDeleted ||
            !userResult.Value.IsApproved)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não tem permissão para moderar comentários."));
        }

        // Consulto a role atual na base de dados.
        // Não assumo que o ID da role Administrador
        // corresponde a um número fixo.
        var roleResult = await _unitOfWork.UsersRole.GetByIdAsync(
            userResult.Value.UsersRoleId);

        if (!roleResult.IsSuccessful ||
            roleResult.Value is null ||
            !string.Equals(
                roleResult.Value.RoleName,
                AppRoles.Admin,
                StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas administradores podem aprovar comentários."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Procuro o comentário apenas depois
        // de validar as permissões.
        var commentResult =
            await _unitOfWork.Comments.GetByIdAsync(
                command.CommentId);

        if (!commentResult.IsSuccessful)
        {
            return Result.Failure(commentResult.Error);
        }

        CommentEntity comment = commentResult.Value!;

        if (comment.IsDeleted)
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O comentário não está disponível."));
        }

        // Evito uma operação de escrita
        // quando o comentário já está aprovado.
        if (comment.IsApproved)
        {
            return Result.Success(
                "O comentário já se encontra aprovado.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Aplico as regras da entidade.
                var approveResult = comment.Approve();

                if (!approveResult.IsSuccessful)
                {
                    return Result.Failure(
                        approveResult.Error);
                }

                // Atualizo a entidade através
                // do repositório.
                var updateResult =
                    await _unitOfWork.Comments.UpdateAsync(
                        comment);

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(
                        updateResult.Error);
                }

                return Result.Success(
                    "Comentário aprovado com sucesso.");
            },
            "Erro ao aprovar o comentário.");
    }
}
