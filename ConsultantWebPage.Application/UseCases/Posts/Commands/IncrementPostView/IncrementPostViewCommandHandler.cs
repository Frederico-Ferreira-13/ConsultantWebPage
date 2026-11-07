using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.IncrementPostView;

/// <summary>
/// Criei este handler para registar
/// visualizações dos artigos publicados.
///
/// Delego a alteração do contador
/// ao repositório Posts, que utiliza
/// o método IncrementView da entidade.
///
/// Confirmo a persistência através
/// do TransactionalHandlerBase.
/// </summary>
public sealed class IncrementPostViewCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<IncrementPostViewCommand, Result>
{
    public IncrementPostViewCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        IncrementPostViewCommand command,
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

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return await _unitOfWork.Posts
                    .IncrementViewCountAsync(command.PostId);
            },
            "Erro ao registar a visualização.");
    }
}
