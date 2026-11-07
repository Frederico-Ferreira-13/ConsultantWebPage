using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Application.UseCases.Leads.DTOs;
using ConsultantWebPage.Application.UseCases.Leads.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadsByConsultant;

/// <summary>
/// Criei este handler para consultar
/// as leads atribuídas a um consultor.
///
/// Permito que os administradores
/// consultem as leads dos consultores.
///
/// Os consultores apenas podem
/// consultar os seus próprios contactos.
///
/// Converto as entidades em DTOs
/// depois de verificar a autorização.
/// </summary>
public class GetLeadsByConsultantQueryHandler
    : IQueryHandler<
        GetLeadsByConsultantQuery,
        Result<IReadOnlyList<LeadResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetLeadsByConsultantQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<IReadOnlyList<LeadResponseDto>>> HandleAsync(
        GetLeadsByConsultantQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0)
        {
            return Result<IReadOnlyList<LeadResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."));
        }

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<IReadOnlyList<LeadResponseDto>>.Failure(
                actorResult.Error);
        }

        var actor = actorResult.Value!;

        // O administrador pode consultar qualquer
        // consultor; os restantes só podem
        // consultar o próprio identificador.
        if (!actor.IsAdministrator &&
            actor.UserId != query.ConsultantId)
        {
            return Result<IReadOnlyList<LeadResponseDto>>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para consultar " +
                    "as leads deste consultor."));
        }

        var leadsResult =
            await _unitOfWork.Leads.GetByConsultantIdAsync(
                query.ConsultantId);

        if (!leadsResult.IsSuccessful)
        {
            return Result<IReadOnlyList<LeadResponseDto>>.Failure(
                leadsResult.Error);
        }

        IReadOnlyList<LeadResponseDto> leads =
            leadsResult.Value!.ToResponseDtos();

        return Result<IReadOnlyList<LeadResponseDto>>.Success(
            leads);
    }
}
