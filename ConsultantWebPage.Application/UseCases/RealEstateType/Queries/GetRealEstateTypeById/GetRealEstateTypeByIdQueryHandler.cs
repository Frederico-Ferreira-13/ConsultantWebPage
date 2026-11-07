using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateType.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Queries.GetRealEstateTypeById;

/// <summary>
/// Criei este handler para consultar
/// um tipo de imóvel individual.
///
/// Converto a entidade para DTO
/// antes de devolver o resultado.
/// </summary>
public sealed class GetRealEstateTypeByIdQueryHandler
    : IQueryHandler<
        GetRealEstateTypeByIdQuery,
        Result<RealEstateTypeResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRealEstateTypeByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<RealEstateTypeResponseDto>> HandleAsync(
        GetRealEstateTypeByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateTypeId <= 0)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo é inválido."));
        }

        var result = await _unitOfWork.RealEstatesTypes
            .GetByIdAsync(query.RealEstateTypeId);

        if (!result.IsSuccessful)
        {
            return Result<RealEstateTypeResponseDto>.Failure(
                result.Error);
        }

        return Result<RealEstateTypeResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
