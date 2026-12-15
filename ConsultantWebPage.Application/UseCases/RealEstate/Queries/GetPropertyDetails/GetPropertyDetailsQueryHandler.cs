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
/// Consulta os detalhes públicos de um imóvel.
///
/// O imóvel é identificado pelo seu RealEstateId.
/// Apenas devolve imóveis ativos.
///
/// Não expõe imóveis inativos nem informações
/// internas de gestão.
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

        // Valida apenas o identificador do imóvel.
        if (query.RealEstateId <= 0)
        {
            return Result<RealEstateResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        // Obtém o imóvel através do repositório.
        var result = await _unitOfWork.RealEstates
            .GetByIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<RealEstateResponseDto>.Failure(
                result.Error);
        }

        var property = result.Value!;

        // Apenas imóveis ativos podem ser
        // consultados publicamente.
        if (!property.GetIsActive())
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