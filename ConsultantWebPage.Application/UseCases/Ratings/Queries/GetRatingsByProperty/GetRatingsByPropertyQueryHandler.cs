using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.DTOs;
using ConsultantWebPage.Application.UseCases.Ratings.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Ratings.Queries.GetRatingsByProperty;

/// <summary>
/// Criei este handler para consultar
/// todas as classificações de um imóvel.
///
/// Delego a consulta ao IRatingRepository,
/// que já filtra pelo RealEstateId
/// e ordena os registos pelos mais recentes.
///
/// Converto os resultados em DTOs
/// antes de os devolver à API.
/// </summary>
public sealed class GetRatingsByPropertyQueryHandler
    : IQueryHandler<
        GetRatingsByPropertyQuery,
        Result<IReadOnlyList<RatingResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRatingsByPropertyQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<RatingResponseDto>>> HandleAsync(
        GetRatingsByPropertyQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0)
        {
            return Result<IReadOnlyList<RatingResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var result = await _unitOfWork.Rating
            .GetByRealEstateIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<RatingResponseDto>>.Failure(
                result.Error);
        }

        IReadOnlyList<RatingResponseDto> ratings =
            result.Value!.ToResponseDtos();

        return Result<IReadOnlyList<RatingResponseDto>>.Success(
            ratings);
    }
}
