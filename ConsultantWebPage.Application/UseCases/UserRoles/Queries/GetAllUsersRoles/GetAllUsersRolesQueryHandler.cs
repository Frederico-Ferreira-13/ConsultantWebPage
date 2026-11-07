using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using ConsultantWebPage.Application.UseCases.UserRoles.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetAllUsersRoles;

public sealed class GetAllUsersRolesQueryHandler
    : IQueryHandler<
        GetAllUsersRolesQuery,
        Result<IReadOnlyList<UserRoleResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersRolesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<UserRoleResponseDto>>>
        HandleAsync(
            GetAllUsersRolesQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _unitOfWork.UsersRole.GetAllAsync();

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<UserRoleResponseDto>>
                .Failure(result.Error);
        }

        return Result<IReadOnlyList<UserRoleResponseDto>>
            .Success(result.Value!.ToResponseDtos());
    }
}
