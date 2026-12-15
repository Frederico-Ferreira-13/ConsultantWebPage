
using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Enums;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Commands.AssignLead;

/// <summary>
/// Atribui ou reatribui uma Lead a um consultor.
///
/// Nesta fase, apenas o proprietário principal
/// do website pode distribuir Leads.
///
/// Destinatários permitidos:
/// - Proprietário configurado.
/// - Utilizadores com perfil CONSULTANT.
///
/// Todos devem ter contas ativas e aprovadas.
///
/// A atribuição e as notificações são guardadas
/// na mesma transação.
/// </summary>
public sealed class AssignLeadCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AssignLeadCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;

    public AssignLeadCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IWebsiteOwnerResolver websiteOwnerResolver)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));

        _websiteOwnerResolver = websiteOwnerResolver
            ?? throw new ArgumentNullException(
                nameof(websiteOwnerResolver));
    }

    public async Task<Result> HandleAsync(
        AssignLeadCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR IDENTIFICADORES
        // ==========================================

        if (command.LeadId <= 0 ||
            command.ConsultantId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores devem ser positivos."
                )
            );
        }

        // ==========================================
        // 2. IDENTIFICAR O UTILIZADOR AUTENTICADO
        // ==========================================

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService
        );

        if (!actorResult.IsSuccessful)
        {
            return Result.Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // ==========================================
        // 3. EXIGIR PERFIL ADMINISTRATIVO
        // ==========================================

        if (!actor.IsAdministrator)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para distribuir leads."
                )
            );
        }

        // ==========================================
        // 4. IDENTIFICAR O PROPRIETÁRIO
        // ==========================================

        var ownerResult =
            await _websiteOwnerResolver
                .ResolveOwnerUserIdAsync(
                    cancellationToken
                );

        if (!ownerResult.IsSuccessful)
        {
            return Result.Failure(ownerResult.Error);
        }

        int ownerUserId = ownerResult.Value;

        // ==========================================
        // 5. CONFIRMAR QUE É O PROPRIETÁRIO
        // ==========================================

        // Ter perfil ADMIN não é suficiente.
        //
        // A distribuição está reservada
        // ao proprietário desta instalação.

        if (actor.UserId != ownerUserId)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A distribuição de leads está reservada " +
                    "ao proprietário do website."
                )
            );
        }

        // ==========================================
        // 6. CONSULTAR O DESTINATÁRIO
        // ==========================================

        var consultantResult =
            await _unitOfWork.Users.GetByIdAsync(
                command.ConsultantId
            );

        if (!consultantResult.IsSuccessful)
        {
            return Result.Failure(
                consultantResult.Error
            );
        }

        var consultant = consultantResult.Value!;

        // ==========================================
        // 7. VALIDAR O ESTADO DA CONTA
        // ==========================================

        if (!consultant.IsActive ||
            consultant.IsDeleted ||
            !consultant.IsApproved)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O destinatário não possui uma conta " +
                    "ativa e aprovada."
                )
            );
        }

        // ==========================================
        // 8. VALIDAR O PERFIL
        // ==========================================

        var roleResult =
            await _unitOfWork.UsersRole.GetByIdAsync(
                consultant.UsersRoleId
            );

        if (!roleResult.IsSuccessful)
        {
            return Result.Failure(
                roleResult.Error
            );
        }

        string roleName = roleResult.Value!.RoleName;

        bool isConsultant = string.Equals(
            roleName,
            AppRoles.Consultant,
            StringComparison.OrdinalIgnoreCase
        );

        bool isOwner =
            consultant.UserId == ownerUserId;

        // Apenas o proprietário configurado
        // ou utilizadores CONSULTANT podem
        // receber uma atribuição manual.
        //
        // Outros ADMIN e CLIENT são excluídos.

        if (!isOwner && !isConsultant)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O utilizador indicado não está autorizado " +
                    "a receber leads."
                )
            );
        }       


        // ==========================================
        // 9. CONSULTAR A LEAD
        // ==========================================

        var leadResult =
            await _unitOfWork.Leads.GetByIdAsync(
                command.LeadId
            );

        if (!leadResult.IsSuccessful)
        {
            return Result.Failure(
                leadResult.Error
            );
        }

        Lead lead = leadResult.Value!;

        // ==========================================
        // 10. EVITAR ATRIBUIÇÃO REPETIDA
        // ==========================================

        if (lead.ConsultantId == command.ConsultantId)
        {
            return Result.Success(
                "A lead já está atribuída a este consultor."
            );
        }


        // ==========================================
        // 11. PREPARAR HISTÓRICO DE ATRIBUIÇÃO
        // ==========================================

        // Guardamos o consultor anterior antes
        // de modificar a entidade Lead.

        int? previousConsultantId = lead.ConsultantId;

        var historyResult = LeadAssignmentHistory.Create(
            lead.LeadId,
            previousConsultantId,
            consultant.UserId,
            actor.UserId
        );

        if (!historyResult.IsSuccessful)
        {
            return Result.Failure(
                historyResult.Error
            );
        }

        // ==========================================
        // 12. PREPARAR NOTIFICAÇÃO DO DESTINATÁRIO
        // ==========================================

        var consultantNotificationResult =
            Notification.Create(
                consultant.UserId,
                "Lead atribuída",
                "Foi-te atribuída uma lead " +
                "para acompanhamento comercial.",
                NotificationType.AssignmentReceived,
                lead.LeadId
            );

        if (!consultantNotificationResult.IsSuccessful)
        {
            return Result.Failure(
                consultantNotificationResult.Error
            );
        }

        // ==========================================
        // 13. PREPARAR NOTIFICAÇÃO DO PROPRIETÁRIO
        // ==========================================

        Notification? ownerNotification = null;

        if (consultant.UserId != ownerUserId)
        {
            var ownerNotificationResult =
                Notification.Create(
                    ownerUserId,
                    "Lead atribuída a um consultor",
                    $"A lead #{lead.LeadId} foi atribuída " +
                    $"a {consultant.FullName}.",
                    NotificationType.AssignmentReceived,
                    lead.LeadId
                );

            if (!ownerNotificationResult.IsSuccessful)
            {
                return Result.Failure(
                    ownerNotificationResult.Error
                );
            }

            ownerNotification =
                ownerNotificationResult.Value!;
        }

        // ==========================================
        // 14. EXECUTAR A TRANSAÇÃO
        // ==========================================

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Atualizar o responsável da lead.

                var assignResult =
                    lead.AssignToConsultant(
                        consultant.UserId
                    );

                if (!assignResult.IsSuccessful)
                {
                    return Result.Failure(
                        assignResult.Error
                    );
                }

                var updateResult =
                    await _unitOfWork.Leads.UpdateAsync(
                        lead
                    );

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(
                        updateResult.Error
                    );
                }

                // ==========================================
                // GUARDAR HISTÓRICO DE ATRIBUIÇÃO
                // ==========================================

                // Registamos a atribuição na mesma
                // transação que atualiza a Lead.

                var addHistoryResult =
                    await _unitOfWork.LeadAssignmentHistories.AddAsync(
                        historyResult.Value!
                    );

                if (!addHistoryResult.IsSuccessful)
                {
                    return Result.Failure(
                        addHistoryResult.Error
                    );
                }

                // Notificar o novo responsável.

                var addConsultantNotificationResult =
                    await _unitOfWork.Notifications.AddAsync(
                        consultantNotificationResult.Value!
                    );

                if (!addConsultantNotificationResult.IsSuccessful)
                {
                    return Result.Failure(
                        addConsultantNotificationResult.Error
                    );
                }

                // Notificar também o proprietário,
                // quando forem pessoas diferentes.

                if (ownerNotification is not null)
                {
                    var addOwnerNotificationResult =
                        await _unitOfWork.Notifications.AddAsync(
                            ownerNotification
                        );

                    if (!addOwnerNotificationResult.IsSuccessful)
                    {
                        return Result.Failure(
                            addOwnerNotificationResult.Error
                        );
                    }
                }

                return Result.Success(
                    "Consultor atribuído com sucesso."
                );
            },
            "Erro ao atribuir a lead."
        );
    }
}