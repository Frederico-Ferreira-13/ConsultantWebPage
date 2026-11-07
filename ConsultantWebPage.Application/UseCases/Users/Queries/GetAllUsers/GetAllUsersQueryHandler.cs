using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetAllUsers;

/// <summary>
/// Criei este handler para listar utilizadores
/// exclusivamente na área administrativa.
/// </summary>
public sealed class GetAllUsersQueryHandler
    : IQueryHandler<
        GetAllUsersQuery,
        Result<IReadOnlyList<UserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetAllUsersQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>>
        HandleAsync(
            GetAllUsersQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var accessResult = await UserAccess.RequireAdministratorAsync(
            _unitOfWork,
            _currentUserService);

        if (!accessResult.IsSuccessful)
        {
            return Result<IReadOnlyList<UserResponseDto>>
                .Failure(accessResult.Error);
        }

        var result = await _unitOfWork.Users.GetAllAsync();

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<UserResponseDto>>
                .Failure(result.Error);
        }

        return Result<IReadOnlyList<UserResponseDto>>
            .Success(result.Value!.ToResponseDtos());
    }
}
