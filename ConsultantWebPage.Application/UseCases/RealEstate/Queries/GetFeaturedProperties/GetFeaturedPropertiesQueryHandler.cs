using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetFeaturedProperties;

/// <summary>
/// Criei este handler para obter
/// os imóveis em destaque de um consultor.
///
/// Utilizo GetFeaturedAsync,
/// que já filtra anúncios ativos
/// e marcados como destaque.
/// </summary>
public sealed class GetFeaturedPropertiesQueryHandler
    : IQueryHandler<
        GetFeaturedPropertiesQuery,
        Result<IReadOnlyList<RealEstateResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetFeaturedPropertiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<
        Result<IReadOnlyList<RealEstateResponseDto>>>
        HandleAsync(
            GetFeaturedPropertiesQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0 ||
            query.Count <= 0 ||
            query.Count > 50)
        {
            return Result<
                IReadOnlyList<RealEstateResponseDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O consultor ou a quantidade são inválidos."));
        }

        var result = await _unitOfWork.RealEstates
            .GetFeaturedAsync(
                query.ConsultantId,
                query.Count);

        if (!result.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateResponseDto>>.Failure(
                    result.Error);
        }

        return Result<
            IReadOnlyList<RealEstateResponseDto>>.Success(
                result.Value!.ToResponseDtos());
    }
}
