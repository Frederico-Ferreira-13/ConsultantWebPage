using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserRoles.Common;
using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using ConsultantWebPage.Application.UseCases.UserRoles.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using RoleEntity = ConsultantWebPage.Domain.Entities.UsersRole;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Commands.CreateUsersRole;

public sealed class CreateUsersRoleCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          CreateUsersRoleCommand,
          Result<UserRoleResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreateUsersRoleCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserRoleResponseDto>> HandleAsync(
        CreateUsersRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var accessResult = await UserRoleAccess.RequireAdministratorAsync(
            _unitOfWork,
            _currentUserService);

        if (!accessResult.IsSuccessful)
            return Result<UserRoleResponseDto>.Failure(accessResult.Error);

        var createResult = RoleEntity.Create(command.RoleName);

        if (!createResult.IsSuccessful)
            return Result<UserRoleResponseDto>.Failure(createResult.Error);

        var role = createResult.Value!;

        var existingResult = await _unitOfWork.UsersRole
            .GetByNameAsync(role.RoleName);

        if (existingResult.IsSuccessful)
        {
            return Result<UserRoleResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Este perfil de acesso já existe."));
        }

        if (existingResult.Error.Type != ErrorType.NotFound)
            return Result<UserRoleResponseDto>.Failure(existingResult.Error);

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.UsersRole.AddAsync(role);

                if (!addResult.IsSuccessful)
                    return Result<RoleEntity>.Failure(addResult.Error);

                return Result<RoleEntity>.Success(role);
            },
            "Erro ao criar o perfil de acesso.");

        if (!saveResult.IsSuccessful)
            return Result<UserRoleResponseDto>.Failure(saveResult.Error);

        return Result<UserRoleResponseDto>.Success(
            role.ToResponseDto());
    }
}
