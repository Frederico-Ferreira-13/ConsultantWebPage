using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetAssignableConsultants;

/// <summary>
/// Obtém os utilizadores que podem receber leads.
///
/// Apenas o proprietário principal do website
/// pode solicitar esta listagem.
///
/// Inclui:
/// - O proprietário do website.
/// - Consultores ativos e aprovados.
///
/// Exclui:
/// - Clientes.
/// - Contas inativas ou eliminadas.
/// - Contas ainda não aprovadas.
/// - Outros administradores que não sejam
///   o proprietário configurado.
/// </summary>
public sealed class GetAssignableConsultantsQueryHandler
    : IQueryHandler<
        GetAssignableConsultantsQuery,
        Result<IReadOnlyList<AssignableConsultantDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IWebsiteOwnerResolver _websiteOwnerResolver;

    public GetAssignableConsultantsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IWebsiteOwnerResolver websiteOwnerResolver)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));

        _websiteOwnerResolver = websiteOwnerResolver
            ?? throw new ArgumentNullException(
                nameof(websiteOwnerResolver));
    }

    public async Task<
        Result<IReadOnlyList<AssignableConsultantDto>>>
        HandleAsync(
            GetAssignableConsultantsQuery query,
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
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // ==========================================
        // EXIGIR PERFIL ADMINISTRATIVO
        // ==========================================

        if (!actor.IsAdministrator)
        {
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "Não tem permissão para consultar " +
                        "os destinatários das leads."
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
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(ownerResult.Error);
        }

        int ownerUserId = ownerResult.Value;

        if (actor.UserId != ownerUserId)
        {
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "Esta operação está reservada " +
                        "ao proprietário do website."
                    )
                );
        }

        // ==========================================
        // CONSULTAR OS PERFIS
        // ==========================================

        var rolesResult =
            await _unitOfWork.UsersRole.GetAllAsync();

        if (!rolesResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(rolesResult.Error);
        }

        // Identificamos o perfil CONSULTANT
        // pelo nome, e não assumindo um ID fixo.

        var consultantRoleIds = rolesResult.Value!
            .Where(role =>
                string.Equals(
                    role.RoleName,
                    AppRoles.Consultant,
                    StringComparison.OrdinalIgnoreCase
                ))
            .Select(role => role.UsersRoleId)
            .ToHashSet();

        // ==========================================
        // CONSULTAR UTILIZADORES
        // ==========================================

        var usersResult =
            await _unitOfWork.Users.GetAllAsync();

        if (!usersResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<AssignableConsultantDto>>
                .Failure(usersResult.Error);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // FILTRAR UTILIZADORES ELEGÍVEIS
        // ==========================================

        IReadOnlyList<AssignableConsultantDto> consultants =
            usersResult.Value!
                .Where(user =>
                    user.IsActive &&
                    !user.IsDeleted &&
                    user.IsApproved &&
                    (
                        user.UserId == ownerUserId ||
                        consultantRoleIds.Contains(
                            user.UsersRoleId
                        )
                    ))
                .OrderBy(user => user.FullName)
                .Select(user =>
                    new AssignableConsultantDto(
                        user.UserId,
                        user.FullName
                    ))
                .ToList();

        return Result<
            IReadOnlyList<AssignableConsultantDto>>
            .Success(consultants);
    }
}