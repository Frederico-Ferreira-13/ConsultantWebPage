using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Posts.Common;

/// <summary>
/// Criei este record para representar
/// um utilizador autorizado a gerir artigos.
/// </summary>
public sealed record PostActor(
    int UserId,
    bool IsAdministrator,
    bool IsConsultant)
{
    /// <summary>
    /// Defini este método para permitir
    /// que administradores gerem todos os artigos
    /// e consultores gerem apenas os seus.
    /// </summary>
    public bool CanManage(Post post)
    {
        return IsAdministrator ||
            (IsConsultant && post.AuthorId == UserId);
    }
}

/// <summary>
/// Criei esta classe para centralizar
/// a validação das permissões sobre artigos.
///
/// Obtenho a identidade autenticada
/// e consulto a conta e a role atuais
/// através do UnitOfWork.
///
/// Não confio em identificadores de autores
/// enviados pelo frontend.
/// </summary>
public static class PostAccess
{
    public static async Task<Result<PostActor>> ResolveAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(currentUserService);

        var identityResult =
            await currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful ||
            identityResult.Value <= 0)
        {
            return Result<PostActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users.GetByIdAsync(
            identityResult.Value);

        if (!userResult.IsSuccessful)
        {
            return Result<PostActor>.Failure(
                userResult.Error.Type == ErrorType.NotFound
                    ? Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "A conta não está disponível.")
                    : userResult.Error);
        }

        UserEntity user = userResult.Value!;

        if (!user.IsActive || user.IsDeleted || !user.IsApproved)
        {
            return Result<PostActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não tem permissão para gerir artigos."));
        }

        var roleResult = await unitOfWork.UsersRole.GetByIdAsync(
            user.UsersRoleId);

        if (!roleResult.IsSuccessful)
        {
            return Result<PostActor>.Failure(
                roleResult.Error.Type == ErrorType.NotFound
                    ? Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "O perfil de acesso não está disponível.")
                    : roleResult.Error);
        }

        string roleName = roleResult.Value!.RoleName;

        bool isAdministrator = string.Equals(
            roleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase);

        bool isConsultant = string.Equals(
            roleName,
            AppRoles.Consultant,
            StringComparison.OrdinalIgnoreCase);

        if (!isAdministrator && !isConsultant)
        {
            return Result<PostActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir artigos."));
        }

        return Result<PostActor>.Success(
            new PostActor(
                user.UserId,
                isAdministrator,
                isConsultant));
    }
}
