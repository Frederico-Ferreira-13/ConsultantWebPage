using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetEvaluationDetails;

/// <summary>
/// Criei este handler para consultar
/// os detalhes de um pedido de avaliação.
///
/// Valido a identidade do utilizador
/// e confirmo que pode aceder
/// ao pedido solicitado.
///
/// Converto a entidade num DTO
/// antes de devolver a resposta.
/// </summary>
public sealed class GetEvaluationDetailsQueryHandler
    : IQueryHandler<
        GetEvaluationDetailsQuery,
        Result<PropertyEvaluationResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetEvaluationDetailsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<PropertyEvaluationResponseDto>> HandleAsync(
        GetEvaluationDetailsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.EvaluationId <= 0)
        {
            return Result<PropertyEvaluationResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da avaliação é inválido."));
        }

        var actorResult =
            await PropertyEvaluationAccess.ResolveAsync(
                _unitOfWork,
                _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<PropertyEvaluationResponseDto>.Failure(
                actorResult.Error);
        }

        var evaluationResult =
            await _unitOfWork.PropertiesEvaluations
                .GetByIdAsync(query.EvaluationId);

        if (!evaluationResult.IsSuccessful)
        {
            return Result<PropertyEvaluationResponseDto>.Failure(
                evaluationResult.Error);
        }

        var evaluation = evaluationResult.Value!;

        if (!actorResult.Value!.CanManage(evaluation))
        {
            return Result<PropertyEvaluationResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para consultar esta avaliação."));
        }

        return Result<PropertyEvaluationResponseDto>.Success(
            evaluation.ToResponseDto());
    }
}
