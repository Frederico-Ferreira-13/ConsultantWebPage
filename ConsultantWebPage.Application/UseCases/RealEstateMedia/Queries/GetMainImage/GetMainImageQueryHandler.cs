using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Queries.GetMainImage;

public sealed class GetMainImageQueryHandler
    : IQueryHandler<
        GetMainImageQuery,
        Result<RealEstateMediaResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetMainImageQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateMediaResponseDto>> HandleAsync(
        GetMainImageQuery query,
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
            return Result<RealEstateMediaResponseDto>.Failure(
                propertyResult.Error);
        }

        var result = await _unitOfWork.RealEstatesMedia
            .GetMainByRealEstateIdAsync(query.RealEstateId);

        if (!result.IsSuccessful)
        {
            return Result<RealEstateMediaResponseDto>.Failure(
                result.Error);
        }

        return Result<RealEstateMediaResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
