using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetRealEstateById;

/// <summary>
/// Criei este handler para consultar
/// os dados completos de um imóvel.
///
/// Apenas permito o acesso
/// ao autor ou ao administrador.
///
/// Incluo os dados de gestão
/// através de RealEstateManagementDto.
/// </summary>
public sealed class GetRealEstateByIdQueryHandler
    : IQueryHandler<
        GetRealEstateByIdQuery,
        Result<RealEstateManagementDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetRealEstateByIdQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateManagementDto>> HandleAsync(
        GetRealEstateByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.RealEstateId <= 0)
        {
            return Result<RealEstateManagementDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                actorResult.Error);
        }

        var result = await _unitOfWork.RealEstates
            .GetByIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<RealEstateManagementDto>.Failure(
                result.Error);
        }

        var property = result.Value!;

        if (!actorResult.Value!.CanManage(property))
        {
            return Result<RealEstateManagementDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para consultar este imóvel."));
        }

        return Result<RealEstateManagementDto>.Success(
            property.ToManagementDto());
    }
}
