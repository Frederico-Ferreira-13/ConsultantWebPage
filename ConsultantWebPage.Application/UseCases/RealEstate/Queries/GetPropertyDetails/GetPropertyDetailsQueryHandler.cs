using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetPropertyDetails;

/// <summary>
/// Criei este handler para consultar
/// um imóvel disponível publicamente.
///
/// Confirmo que o anúncio pertence
/// ao consultor indicado e está ativo.
///
/// Não devolvo anúncios inativos
/// nem informações internas de gestão.
/// </summary>
public sealed class GetPropertyDetailsQueryHandler
    : IQueryHandler<
        GetPropertyDetailsQuery,
        Result<RealEstateResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPropertyDetailsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<RealEstateResponseDto>> HandleAsync(
        GetPropertyDetailsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.ConsultantId <= 0 ||
            query.RealEstateId <= 0)
        {
            return Result<RealEstateResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores são inválidos."));
        }

        var result = await _unitOfWork.RealEstates
            .GetByIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<RealEstateResponseDto>.Failure(
                result.Error);
        }

        var property = result.Value!;

        // Oculto imóveis inativos e imóveis
        // de outros consultores.
        if (!property.GetIsActive() ||
            property.ConsultantId != query.ConsultantId)
        {
            return Result<RealEstateResponseDto>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel não está disponível."));
        }

        return Result<RealEstateResponseDto>.Success(
            property.ToResponseDto());
    }
}
