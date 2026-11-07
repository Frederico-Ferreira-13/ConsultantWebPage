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

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.RequestEvaluation;

/// <summary>
/// Criei este handler para registar
/// pedidos públicos de avaliação imobiliária.
///
/// Utilizo a entidade PropertyEvaluations
/// para validar os dados introduzidos.
///
/// Verifico a existência e a disponibilidade
/// do consultor destinatário.
///
/// Também verifico se já existe
/// um pedido pendente do mesmo contacto
/// para o mesmo consultor.
///
/// Utilizo TransactionalHandlerBase
/// para confirmar a persistência.
/// </summary>
public sealed class RequestEvaluationCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<RequestEvaluationCommand, Result>
{
    public RequestEvaluationCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<Result> HandleAsync(
        RequestEvaluationCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Crio a entidade através do Domain.
        // Não aceito um UserId enviado pelo visitante.
        var createResult = PropertyEvaluationEntity.Create(
            consultantId: command.ConsultantId,
            clientName: command.ClientName,
            clientContact: command.ClientContact,
            propertyType: command.PropertyType,
            address: command.Address,
            typology: command.Typology,
            area: command.Area,
            condition: command.Condition,
            userId: null,
            visitPreference: command.VisitPreference);

        if (!createResult.IsSuccessful)
        {
            return Result.Failure(createResult.Error);
        }

        PropertyEvaluationEntity evaluation =
            createResult.Value!;

        // Confirmo que o destinatário é
        // um consultor válido e disponível.
        var consultantResult =
            await PropertyEvaluationAccess.ValidateConsultantAsync(
                _unitOfWork,
                evaluation.ConsultantId);

        if (!consultantResult.IsSuccessful)
        {
            return Result.Failure(consultantResult.Error);
        }

        // Verifico os pedidos pendentes
        // para este consultor e contacto.
        var pendingResult =
            await _unitOfWork.PropertiesEvaluations
                .ExistsPendingByContactAsync(
                    evaluation.ConsultantId,
                    evaluation.ClientContact);

        if (!pendingResult.IsSuccessful)
        {
            return Result.Failure(pendingResult.Error);
        }

        if (pendingResult.Value is true)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe um pedido de avaliação pendente " +
                    "para este contacto e consultor."));
        }

        // Persisto a entidade apenas depois
        // de todas as validações.
        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.PropertiesEvaluations
                        .AddAsync(evaluation);

                if (!addResult.IsSuccessful)
                {
                    return Result.Failure(addResult.Error);
                }

                return Result.Success(
                    "Pedido de avaliação registado com sucesso.");
            },
            "Erro ao registar o pedido de avaliação.");
    }
}
