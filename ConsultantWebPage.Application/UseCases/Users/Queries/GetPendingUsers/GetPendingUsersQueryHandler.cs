using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Queries.GetPendingUsers;

/// <summary>
/// Criei este handler para listar as contas
/// ativas que ainda aguardam aprovação.
/// </summary>
public sealed class GetPendingUsersQueryHandler
    : IQueryHandler<
        GetPendingUsersQuery,
        Result<IReadOnlyList<UserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetPendingUsersQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>>
        HandleAsync(
            GetPendingUsersQuery query,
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

        var pendingUsers = result.Value!
            .Where(u => !u.IsApproved && u.IsActive && !u.IsDeleted)
            .OrderBy(u => u.CreatedAt)
            .ToResponseDtos();

        return Result<IReadOnlyList<UserResponseDto>>
            .Success(pendingUsers);
    }
}
