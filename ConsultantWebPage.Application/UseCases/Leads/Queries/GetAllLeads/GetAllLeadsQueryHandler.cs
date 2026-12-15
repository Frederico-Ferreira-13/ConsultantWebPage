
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

namespace ConsultantWebPage.Application.UseCases.Leads.Queries.GetAllLeads;

/// <summary>
/// Consulta todas as leads do website.
///
/// Apenas o proprietário principal,
/// com perfil ADMIN, pode executar
/// esta consulta.
///
/// Os dados são devolvidos através de DTOs,
/// nunca diretamente como entidades do Domain.
/// </summary>
public sealed class GetAllLeadsQueryHandler
    : IQueryHandler<
        GetAllLeadsQuery,
        Result<IReadOnlyList<LeadResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;

    public GetAllLeadsQueryHandler(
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

    public async Task<Result<IReadOnlyList<LeadResponseDto>>>
        HandleAsync(
            GetAllLeadsQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // IDENTIFICAR O UTILIZADOR AUTENTICADO
        // ==========================================

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService
        );

        if (!actorResult.IsSuccessful)
        {
            return Result<IReadOnlyList<LeadResponseDto>>
                .Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // ==========================================
        // EXIGIR PERFIL ADMINISTRATIVO
        // ==========================================

        if (!actor.IsAdministrator)
        {
            return Result<IReadOnlyList<LeadResponseDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "Não tem permissão para consultar todas as leads."
                    )
                );
        }

        // ==========================================
        // IDENTIFICAR O PROPRIETÁRIO
        // ==========================================

        var ownerResult =
            await _websiteOwnerResolver
                .ResolveOwnerUserIdAsync(
                    cancellationToken
                );

        if (!ownerResult.IsSuccessful)
        {
            return Result<IReadOnlyList<LeadResponseDto>>
                .Failure(ownerResult.Error);
        }

        // ==========================================
        // CONFIRMAR QUE É O PROPRIETÁRIO
        // ==========================================

        if (actor.UserId != ownerResult.Value)
        {
            return Result<IReadOnlyList<LeadResponseDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "A consulta global está reservada " +
                        "ao proprietário do website."
                    )
                );
        }

        // ==========================================
        // CONSULTAR TODAS AS LEADS
        // ==========================================

        var leadsResult =
            await _unitOfWork.Leads.GetAllAsync();

        if (!leadsResult.IsSuccessful)
        {
            return Result<IReadOnlyList<LeadResponseDto>>
                .Failure(leadsResult.Error);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // CONVERTER ENTIDADES EM DTOs
        // ==========================================

        IReadOnlyList<LeadResponseDto> leads =
            leadsResult.Value!
                .OrderByDescending(
                    lead => lead.CreatedAt
                )
                .Select(lead => new LeadResponseDto(
                    lead.LeadId,
                    lead.RealEstateId,
                    lead.ConsultantId,
                    lead.ClientName,
                    lead.Contact.Email,
                    lead.Contact.PhoneNumber ?? string.Empty,
                    lead.Message,
                    lead.StatusValue,
                    lead.CreatedAt
                ))
                .ToList();

        return Result<
            IReadOnlyList<LeadResponseDto>>
            .Success(leads);
    }
}