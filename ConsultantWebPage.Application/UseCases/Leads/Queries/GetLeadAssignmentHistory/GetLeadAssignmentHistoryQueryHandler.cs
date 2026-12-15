using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Application.UseCases.Leads.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadAssignmentHistory;

/// <summary>
/// Consulta o histórico de atribuições de uma Lead.
///
/// Regras de acesso:
/// - Proprietário: consulta qualquer Lead.
/// - Consultor: consulta apenas Leads
///   atualmente atribuídas a si.
/// - Cliente: sem acesso.
///
/// O histórico é devolvido por ordem cronológica.
/// </summary>
public sealed class GetLeadAssignmentHistoryQueryHandler
    : IQueryHandler<
        GetLeadAssignmentHistoryQuery,
        Result<IReadOnlyList<LeadAssignmentHistoryResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;

    public GetLeadAssignmentHistoryQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IWebsiteOwnerResolver websiteOwnerResolver)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));

        _websiteOwnerResolver = websiteOwnerResolver
            ?? throw new ArgumentNullException(
                nameof(websiteOwnerResolver));
    }

    public async Task<
        Result<IReadOnlyList<LeadAssignmentHistoryResponseDto>>>
        HandleAsync(
            GetLeadAssignmentHistoryQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR O IDENTIFICADOR
        // ==========================================

        if (query.LeadId <= 0)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador da Lead é inválido."
                    )
                );
        }

        // ==========================================
        // 2. IDENTIFICAR O UTILIZADOR
        // ==========================================

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService
        );

        if (!actorResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // ==========================================
        // 3. IDENTIFICAR O PROPRIETÁRIO
        // ==========================================

        var ownerResult =
            await _websiteOwnerResolver
                .ResolveOwnerUserIdAsync(
                    cancellationToken
                );

        if (!ownerResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(ownerResult.Error);
        }

        int ownerUserId = ownerResult.Value;

        bool isWebsiteOwner =
            actor.IsAdministrator &&
            actor.UserId == ownerUserId;

        // ==========================================
        // 4. CONSULTAR A LEAD
        // ==========================================

        var leadResult =
            await _unitOfWork.Leads.GetByIdAsync(
                query.LeadId
            );

        if (!leadResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(leadResult.Error);
        }

        var lead = leadResult.Value!;

        // ==========================================
        // 5. VERIFICAR PERMISSÕES
        // ==========================================

        bool isAssignedConsultant =
            actor.IsConsultant &&
            lead.ConsultantId == actor.UserId;

        // Um administrador adicional não obtém
        // acesso só por possuir o perfil ADMIN.
        //
        // Consultores só podem ver o histórico
        // das Leads que gerem atualmente.

        if (!isWebsiteOwner && !isAssignedConsultant)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "Não tem permissão para consultar " +
                        "o histórico desta Lead."
                    )
                );
        }

        // ==========================================
        // 6. CONSULTAR O HISTÓRICO
        // ==========================================

        cancellationToken.ThrowIfCancellationRequested();

        var historyResult =
            await _unitOfWork.LeadAssignmentHistories
                .GetByLeadIdAsync(query.LeadId);

        if (!historyResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistoryResponseDto>>
                .Failure(historyResult.Error);
        }

        // ==========================================
        // 7. CONVERTER PARA DTO
        // ==========================================

        IReadOnlyList<LeadAssignmentHistoryResponseDto> history =
            historyResult.Value!
                .OrderBy(item => item.AssignedAtUtc)
                .ThenBy(item => item.Id)
                .Select(item =>
                    new LeadAssignmentHistoryResponseDto(
                        item.LeadAssignmentHistoryId,
                        item.LeadId,
                        item.PreviousConsultantId,
                        item.NewConsultantId,
                        item.AssignedByUserId,
                        item.AssignedAtUtc
                    ))
                .ToList();

        // ==========================================
        // 8. DEVOLVER RESULTADO
        // ==========================================

        return Result<
            IReadOnlyList<LeadAssignmentHistoryResponseDto>>
            .Success(history);
    }
}
