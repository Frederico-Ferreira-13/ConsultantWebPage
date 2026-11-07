using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Queries.GetMediaByProperty;

/// <summary>
/// Criei este handler para consultar os media de um imóvel.
///
/// Verifico a visibilidade do imóvel e utilizo
/// o repositório para obter os ficheiros associados.
/// </summary>
public sealed class GetMediaByPropertyQueryHandler
    : IQueryHandler<
        GetMediaByPropertyQuery,
        Result<IReadOnlyList<RealEstateMediaResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetMediaByPropertyQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<
        Result<IReadOnlyList<RealEstateMediaResponseDto>>>
        HandleAsync(
            GetMediaByPropertyQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var propertyResult =
            await RealEstateMediaAccess.GetVisiblePropertyAsync(
                _unitOfWork,
                _currentUserService,
                query.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    propertyResult.Error);
        }

        var result =
            await _unitOfWork.RealEstatesMedia
                .GetByRealEstateIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    result.Error);
        }

        return Result<
            IReadOnlyList<RealEstateMediaResponseDto>>.Success(
                result.Value!.ToResponseDtos());
    }
}
