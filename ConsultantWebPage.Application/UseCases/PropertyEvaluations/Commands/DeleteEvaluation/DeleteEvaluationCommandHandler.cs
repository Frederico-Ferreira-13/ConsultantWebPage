using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.DeleteEvaluation;

/// <summary>
/// Criei este handler para eliminar
/// pedidos de avaliação imobiliária.
///
/// Confirmo a identidade do utilizador
/// e verifico se tem permissão
/// para eliminar o pedido.
///
/// Utilizo RemoveAsync do repositório
/// para efetuar a eliminação física
/// numa transação.
/// </summary>
public sealed class DeleteEvaluationCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteEvaluationCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteEvaluationCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        DeleteEvaluationCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.EvaluationId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da avaliação é inválido."));
        }

        var actorResult =
            await PropertyEvaluationAccess.ResolveAsync(
                _unitOfWork,
                _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        var evaluationResult =
            await _unitOfWork.PropertiesEvaluations
                .GetByIdAsync(command.EvaluationId);

        if (!evaluationResult.IsSuccessful)
        {
            return Result.Failure(evaluationResult.Error);
        }

        PropertyEvaluationEntity evaluation =
            evaluationResult.Value!;

        if (!actorResult.Value!.CanManage(evaluation))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para eliminar esta avaliação."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult =
                    await _unitOfWork.PropertiesEvaluations
                        .RemoveAsync(evaluation);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(
                        removeResult.Error);
                }

                return Result.Success(
                    "Pedido de avaliação eliminado com sucesso.");
            },
            "Erro ao eliminar o pedido de avaliação.");
    }
}
