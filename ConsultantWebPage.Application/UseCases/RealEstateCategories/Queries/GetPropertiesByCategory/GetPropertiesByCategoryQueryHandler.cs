using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetPropertiesByCategory;

/// <summary>
/// Criei este handler para consultar
/// imóveis associados a uma categoria.
///
/// Restrinjo os resultados
/// ao consultor indicado e a imóveis ativos.
///
/// Reutilizo RealEstateMappings
/// para produzir os DTOs públicos.
/// </summary>
public sealed class GetPropertiesByCategoryQueryHandler
    : IQueryHandler<
        GetPropertiesByCategoryQuery,
        Result<IReadOnlyList<RealEstateResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPropertiesByCategoryQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<RealEstateResponseDto>>> HandleAsync(
        GetPropertiesByCategoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0 ||
            query.CategoryId <= 0)
        {
            return Result<IReadOnlyList<RealEstateResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor " +
                    "ou da categoria é inválido."));
        }

        // Consulto as associações
        // que pertencem à categoria.
        var result =
            await _unitOfWork.RealEstatesCategories
                .GetByCategoryIdAsync(
                    query.CategoryId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<RealEstateResponseDto>>.Failure(
                result.Error);
        }

        // Incluo apenas imóveis ativos
        // e pertencentes ao consultor.
        var properties = result.Value!
            .Where(association =>
                association.RealEstate is not null)
            .Select(association => association.RealEstate!)
            .Where(property =>
                property.GetIsActive() &&
                property.ConsultantId == query.ConsultantId)
            .GroupBy(property => property.RealEstateId)
            .Select(group => group.First())
            .ToList();

        IReadOnlyList<RealEstateResponseDto> response =
            properties.ToResponseDtos();

        return Result<IReadOnlyList<RealEstateResponseDto>>.Success(
            response);
    }
}
