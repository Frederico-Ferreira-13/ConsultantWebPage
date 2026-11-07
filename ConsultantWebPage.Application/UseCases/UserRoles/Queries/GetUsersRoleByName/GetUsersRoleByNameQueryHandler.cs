using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using ConsultantWebPage.Application.UseCases.UserRoles.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetUsersRoleByName;

public sealed class GetUsersRoleByNameQueryHandler
    : IQueryHandler<
        GetUsersRoleByNameQuery,
        Result<UserRoleResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUsersRoleByNameQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UserRoleResponseDto>> HandleAsync(
        GetUsersRoleByNameQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.RoleName))
        {
            return Result<UserRoleResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do perfil é obrigatório."));
        }

        var result = await _unitOfWork.UsersRole
            .GetByNameAsync(query.RoleName.Trim());

        if (!result.IsSuccessful)
            return Result<UserRoleResponseDto>.Failure(result.Error);

        return Result<UserRoleResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
