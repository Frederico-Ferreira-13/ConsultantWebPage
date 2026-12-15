using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Enums;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.RequestEvaluation;

/// <summary>
/// Regista pedidos públicos de avaliação imobiliária.
///
/// Valido os dados através do Domain,
/// verifico o consultor destinatário
/// e impeço pedidos pendentes duplicados.
///
/// Quando a avaliação é registada,
/// crio também uma notificação destinada
/// ao consultor responsável.
///
/// As duas entidades são persistidas
/// através da mesma transação.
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

        // ==========================================
        // 1. CRIAR A AVALIAÇÃO
        // ==========================================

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

        // ==========================================
        // 2. VALIDAR O CONSULTOR
        // ==========================================

        var consultantResult =
            await PropertyEvaluationAccess.ValidateConsultantAsync(
                _unitOfWork,
                evaluation.ConsultantId);

        if (!consultantResult.IsSuccessful)
        {
            return Result.Failure(consultantResult.Error);
        }

        // ==========================================
        // 3. VERIFICAR PEDIDOS PENDENTES
        // ==========================================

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

        // ==========================================
        // 4. CRIAR A NOTIFICAÇÃO
        // ==========================================

        // Utilizo o mesmo destinatário
        // que foi validado para a avaliação.
        //
        // Não incluo dados pessoais do cliente
        // na mensagem da notificação.

        var notificationResult = Notification.Create(
            recipientUserId: evaluation.ConsultantId,
            title: "Novo pedido de avaliação",
            message:
                "Recebeu um novo pedido de avaliação imobiliária. " +
                "Consulte a área de avaliações para analisar o pedido.",
            type: NotificationType.PropertyEvaluationRequested,
            relatedEntityId: null);

        if (!notificationResult.IsSuccessful)
        {
            return Result.Failure(notificationResult.Error);
        }

        Notification notification =
            notificationResult.Value!;

        // ==========================================
        // 5. PERSISTÊNCIA TRANSACIONAL
        // ==========================================

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Guardo a avaliação.
                var addEvaluationResult =
                    await _unitOfWork.PropertiesEvaluations
                        .AddAsync(evaluation);

                if (!addEvaluationResult.IsSuccessful)
                {
                    return Result.Failure(
                        addEvaluationResult.Error);
                }

                cancellationToken.ThrowIfCancellationRequested();

                // Guardo a notificação
                // na mesma unidade de trabalho.
                var addNotificationResult =
                    await _unitOfWork.Notifications
                        .AddAsync(notification);

                if (!addNotificationResult.IsSuccessful)
                {
                    return Result.Failure(
                        addNotificationResult.Error);
                }

                // O TransactionalHandlerBase
                // executará CommitAsync()
                // depois do sucesso.

                return Result.Success(
                    "Pedido de avaliação registado com sucesso.");
            },
            "Erro ao registar o pedido de avaliação.");
    }
}