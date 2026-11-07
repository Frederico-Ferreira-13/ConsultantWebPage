using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.DeletePost;

/// <summary>
/// Criei este handler para eliminar artigos.
///
/// Verifico a identidade do utilizador
/// e confirmo que é autor do artigo
/// ou administrador da plataforma.
///
/// Utilizo o repositório e o UnitOfWork
/// para executar a eliminação.
/// </summary>
public sealed class DeletePostCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeletePostCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeletePostCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        DeletePostCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.PostId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do artigo é inválido."));
        }

        var actorResult = await PostAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        var postResult = await _unitOfWork.Posts
            .GetByIdAsync(command.PostId);

        if (!postResult.IsSuccessful)
        {
            return Result.Failure(postResult.Error);
        }

        Post post = postResult.Value!;

        if (!actorResult.Value!.CanManage(post))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para eliminar este artigo."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult = await _unitOfWork.Posts
                    .RemoveAsync(post);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(
                        removeResult.Error);
                }

                return Result.Success(
                    "Artigo eliminado com sucesso.");
            },
            "Erro ao eliminar o artigo.");
    }
}
