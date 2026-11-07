using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Common;

/// <summary>
/// Criei este record para transportar a identidade
/// e as permissões do utilizador autenticado.
/// </summary>
public sealed record UserActor(
    int UserId,
    bool IsAdministrator)
{
    public bool CanAccess(int targetUserId)
    {
        return IsAdministrator || UserId == targetUserId;
    }
}

/// <summary>
/// Criei esta classe para centralizar as regras
/// de autenticação e autorização relacionadas
/// com as contas dos utilizadores.
/// </summary>
public static class UserAccess
{
    public static async Task<Result<UserActor>> ResolveAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        var identityResult =
            await currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful ||
            identityResult.Value <= 0)
        {
            return Result<UserActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users
            .GetByIdAsync(identityResult.Value);

        if (!userResult.IsSuccessful)
            return Result<UserActor>.Failure(userResult.Error);

        var user = userResult.Value!;

        if (!user.IsActive ||
            user.IsDeleted ||
            !user.IsApproved)
        {
            return Result<UserActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada."));
        }

        var roleResult = await unitOfWork.UsersRole
            .GetByIdAsync(user.UsersRoleId);

        if (!roleResult.IsSuccessful)
            return Result<UserActor>.Failure(roleResult.Error);

        string roleName = roleResult.Value!.RoleName;

        if (!AppRoles.IsValid(roleName))
        {
            return Result<UserActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "O perfil de acesso não é válido."));
        }

        bool isAdministrator = string.Equals(
            roleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase);

        return Result<UserActor>.Success(
            new UserActor(user.UserId, isAdministrator));
    }

    public static async Task<Result> RequireAdministratorAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        var actorResult = await ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        if (!actorResult.Value!.IsAdministrator)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Esta operação exige permissões administrativas."));
        }

        return Result.Success();
    }
}
