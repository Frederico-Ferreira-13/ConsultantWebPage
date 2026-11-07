using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.Common;
using ConsultantWebPage.Application.UseCases.Ratings.DTOs;
using ConsultantWebPage.Application.UseCases.Ratings.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetUserRatingForProperty;

/// <summary>
/// Criei este handler para consultar
/// a classificação do utilizador autenticado.
///
/// Obtenho o UserId através
/// de ICurrentUserService.
///
/// Não permito que o frontend indique
/// a identidade de outra conta.
/// </summary>
public sealed class GetUserRatingForPropertyQueryHandler
    : IQueryHandler<
        GetUserRatingForPropertyQuery,
        Result<RatingResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserRatingForPropertyQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RatingResponseDto>> HandleAsync(
        GetUserRatingForPropertyQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0)
        {
            return Result<RatingResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var actorResult = await RatingAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<RatingResponseDto>.Failure(
                actorResult.Error);
        }

        var result = await _unitOfWork.Rating
            .GetByUserAndRealEstateAsync(
                actorResult.Value!.UserId,
                query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<RatingResponseDto>.Failure(
                result.Error);
        }

        return Result<RatingResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
