using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserSettings.Common;
using ConsultantWebPage.Application.UseCases.UserSettings.DTOs;
using ConsultantWebPage.Application.UseCases.UserSettings.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserSettings.Queries.GetSettingsByUserId;

/// <summary>
/// Criei este handler para consultar as configurações
/// pessoais do utilizador autenticado.
/// </summary>
public sealed class GetSettingsByUserIdQueryHandler
    : IQueryHandler<
        GetSettingsByUserIdQuery,
        Result<UserSettingsResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetSettingsByUserIdQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserSettingsResponseDto>> HandleAsync(
        GetSettingsByUserIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var accessResult = await UserSettingsAccess.CheckOwnerAsync(
            _unitOfWork,
            _currentUserService,
            query.UserId);

        if (!accessResult.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                accessResult.Error);
        }

        var result = await _unitOfWork.UserSettings
            .GetByUserIdAsync(query.UserId);

        if (!result.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                result.Error);
        }

        return Result<UserSettingsResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
