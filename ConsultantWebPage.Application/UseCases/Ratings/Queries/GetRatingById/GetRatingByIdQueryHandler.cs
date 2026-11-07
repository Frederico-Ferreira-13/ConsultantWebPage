using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.DTOs;
using ConsultantWebPage.Application.UseCases.Ratings.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetRatingById;

/// <summary>
/// Criei este handler para consultar
/// uma classificação individual.
///
/// Utilizo GetByIdAsync do repositório
/// e converto a entidade num DTO.
/// </summary>
public sealed class GetRatingByIdQueryHandler
    : IQueryHandler<GetRatingByIdQuery, Result<RatingResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRatingByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<RatingResponseDto>> HandleAsync(
        GetRatingByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RatingId <= 0)
        {
            return Result<RatingResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da classificação é inválido."));
        }

        var result = await _unitOfWork.Rating
            .GetByIdAsync(query.RatingId);

        if (!result.IsSuccessful)
        {
            return Result<RatingResponseDto>.Failure(
                result.Error);
        }

        return Result<RatingResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
