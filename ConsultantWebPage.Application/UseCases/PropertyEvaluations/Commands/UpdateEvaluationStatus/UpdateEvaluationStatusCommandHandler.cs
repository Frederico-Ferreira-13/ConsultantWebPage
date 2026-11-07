using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.UpdateEvaluationStatus;

/// <summary>
/// Criei este handler para atualizar
/// o estado de pedidos de avaliação.
///
/// Utilizo PropertyEvaluationStatus
/// para validar os estados permitidos.
///
/// Verifico se o utilizador é administrador
/// ou o consultor responsável pelo pedido.
///
/// Delego a alteração de estado
/// ao método UpdateStatus do Domain.
/// </summary>
public sealed class UpdateEvaluationStatusCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateEvaluationStatusCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateEvaluationStatusCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        UpdateEvaluationStatusCommand command,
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

        // Converto a string recebida
        // num Value Object válido.
        var statusResult =
            PropertyEvaluationStatus.FromString(
                command.NewStatus);

        if (!statusResult.IsSuccessful)
        {
            return Result.Failure(statusResult.Error);
        }

        // Confirmo a identidade e as permissões.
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
                    "Não tem permissão para alterar esta avaliação."));
        }

        // Evito uma transação desnecessária
        // quando o estado já corresponde
        // ao estado solicitado.
        if (evaluation.StatusValue == statusResult.Value!.Value)
        {
            return Result.Success(
                "A avaliação já possui este estado.");
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Aplico a alteração através
                // da entidade do Domain.
                var updateResult = evaluation.UpdateStatus(
                    statusResult.Value!);

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(
                        updateResult.Error);
                }

                // A entidade foi obtida por GetByIdAsync,
                // que utiliza FindAsync e é acompanhada
                // pelo DbContext.
                //
                // O CommitAsync do UnitOfWork guarda
                // automaticamente a alteração.
                return Result.Success(
                    "Estado da avaliação atualizado com sucesso.");
            },
            "Erro ao atualizar o estado da avaliação.");
    }
}
