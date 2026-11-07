using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetAllEvaluations;

/// <summary>
/// Criei este handler para consultar
/// os pedidos de avaliação imobiliária.
///
/// Permito que administradores consultem
/// todos os pedidos da plataforma.
///
/// Os consultores recebem apenas
/// as avaliações que lhes pertencem.
///
/// Converto os resultados em DTOs
/// para não expor diretamente
/// as entidades do Domain.
/// </summary>
public sealed class GetAllEvaluationsQueryHandler
    : IQueryHandler<
        GetAllEvaluationsQuery,
        Result<IReadOnlyList<PropertyEvaluationResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetAllEvaluationsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<
        Result<IReadOnlyList<PropertyEvaluationResponseDto>>>
        HandleAsync(
            GetAllEvaluationsQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        var actorResult =
            await PropertyEvaluationAccess.ResolveAsync(
                _unitOfWork,
                _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<PropertyEvaluationResponseDto>>
                .Failure(actorResult.Error);
        }

        var actor = actorResult.Value!;

        // O administrador consulta todas.
        // O consultor consulta apenas as suas.
        Result<IEnumerable<PropertyEvaluationEntity>> result =
            actor.IsAdministrator
                ? await _unitOfWork.PropertiesEvaluations
                    .GetAllAsync()
                : await _unitOfWork.PropertiesEvaluations
                    .GetByConsultantIdAsync(actor.UserId);

        if (!result.IsSuccessful)
        {
            return Result<
                IReadOnlyList<PropertyEvaluationResponseDto>>
                .Failure(result.Error);
        }

        IReadOnlyList<PropertyEvaluationResponseDto> evaluations =
            result.Value!.ToResponseDtos();

        return Result<
            IReadOnlyList<PropertyEvaluationResponseDto>>
            .Success(evaluations);
    }
}
