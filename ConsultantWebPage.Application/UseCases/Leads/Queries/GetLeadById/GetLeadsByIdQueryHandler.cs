using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Common;
using ConsultantWebPage.Application.UseCases.Leads.DTOs;
using ConsultantWebPage.Application.UseCases.Leads.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadById;

/// <summary>
/// Criei este handler para consultar
/// uma lead através do identificador.
///
/// Verifico se o utilizador é administrador
/// ou o consultor responsável pela lead.
///
/// Devolvo um DTO apenas depois
/// de confirmar a autorização.
/// </summary>
public class GetLeadByIdQueryHandler
    : IQueryHandler<GetLeadByIdQuery, Result<LeadResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetLeadByIdQueryHandler(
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

    public async Task<Result<LeadResponseDto>> HandleAsync(
        GetLeadByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.LeadId <= 0)
        {
            return Result<LeadResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da lead é inválido."));
        }

        var actorResult = await LeadAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<LeadResponseDto>.Failure(
                actorResult.Error);
        }

        var leadResult = await _unitOfWork.Leads
            .GetByIdAsync(query.LeadId);

        if (!leadResult.IsSuccessful)
        {
            return Result<LeadResponseDto>.Failure(
                leadResult.Error);
        }

        var lead = leadResult.Value!;

        if (!actorResult.Value!.CanAccess(lead))
        {
            return Result<LeadResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para consultar esta lead."));
        }

        return Result<LeadResponseDto>.Success(
            lead.ToResponseDto());
    }
}
