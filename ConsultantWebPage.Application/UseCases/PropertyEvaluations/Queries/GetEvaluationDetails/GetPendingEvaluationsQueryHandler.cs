using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetPendingEvaluations;

/// <summary>
/// Criei este handler para consultar
/// as avaliações pendentes de um consultor.
///
/// Verifico se o utilizador autenticado
/// pode consultar os pedidos indicados.
///
/// Utilizo PropertyEvaluationStatus.Pending
/// para evitar estados escritos manualmente
/// em diferentes locais da Application.
/// </summary>
public sealed class GetPendingEvaluationsQueryHandler
    : IQueryHandler<
        GetPendingEvaluationsQuery,
        Result<IReadOnlyList<PropertyEvaluationResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetPendingEvaluationsQueryHandler(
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
            GetPendingEvaluationsQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0)
        {
            return Result<
                IReadOnlyList<PropertyEvaluationResponseDto>>
                .Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador do consultor é inválido."));
        }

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

        // Impede que um consultor consulte
        // os pedidos pendentes de outro.
        if (!actorResult.Value!.CanAccessConsultant(
            query.ConsultantId))
        {
            return Result<
                IReadOnlyList<PropertyEvaluationResponseDto>>
                .Failure(
                    Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "Não tem permissão para consultar " +
                        "as avaliações deste consultor."));
        }

        var result =
            await _unitOfWork.PropertiesEvaluations
                .GetByConsultantIdAndStatusAsync(
                    query.ConsultantId,
                    PropertyEvaluationStatus.Pending);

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
