using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using ConsultantWebPage.Application.UseCases.UserRoles.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetUsersRoleById;

public sealed class GetUsersRoleByIdQueryHandler
    : IQueryHandler<
        GetUsersRoleByIdQuery,
        Result<UserRoleResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUsersRoleByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UserRoleResponseDto>> HandleAsync(
        GetUsersRoleByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.UsersRoleId <= 0)
        {
            return Result<UserRoleResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do perfil é inválido."));
        }

        var result = await _unitOfWork.UsersRole
            .GetByIdAsync(query.UsersRoleId);

        if (!result.IsSuccessful)
            return Result<UserRoleResponseDto>.Failure(result.Error);

        return Result<UserRoleResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
