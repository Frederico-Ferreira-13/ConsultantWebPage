using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateType.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Queries.GetAllRealEstateTypes;

/// <summary>
/// Criei este handler para consultar
/// o catálogo global de tipos de imóveis.
///
/// A consulta é pública, porque os tipos
/// são necessários aos formulários do website.
/// </summary>
public sealed class GetAllRealEstateTypesQueryHandler
    : IQueryHandler<
        GetAllRealEstateTypesQuery,
        Result<IReadOnlyList<RealEstateTypeResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllRealEstateTypesQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<RealEstateTypeResponseDto>>>
        HandleAsync(
            GetAllRealEstateTypesQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var result =
            await _unitOfWork.RealEstatesTypes.GetAllAsync();

        if (!result.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateTypeResponseDto>>.Failure(
                    result.Error);
        }

        var types = RealEstateTypeMappings
            .ToResponseDtos(result.Value!)
            .OrderBy(type => type.TypeName)
            .ToList();

        return Result<
            IReadOnlyList<RealEstateTypeResponseDto>>.Success(types);
    }
}
