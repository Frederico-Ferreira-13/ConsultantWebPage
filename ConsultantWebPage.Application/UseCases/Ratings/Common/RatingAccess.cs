using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using RatingEntity = ConsultantWebPage.Domain.Entities.Rating;

namespace ConsultantWebPage.Application.UseCases.Ratings.Common;

/// <summary>
/// Criei este record para representar
/// o utilizador autenticado e as permissões
/// necessárias às operações sobre Ratings.
/// </summary>
public sealed record RatingActor(
    int UserId,
    bool IsAdministrator)
{
    /// <summary>
    /// Defini este método para verificar
    /// se o utilizador pode eliminar
    /// determinada classificação.
    ///
    /// Permito a operação ao próprio autor
    /// ou a um administrador da plataforma.
    /// </summary>
    public bool CanDelete(RatingEntity rating)
    {
        return IsAdministrator || rating.UserId == UserId;
    }
}

/// <summary>
/// Criei esta classe para centralizar
/// a identificação e a autorização dos utilizadores
/// nas operações pessoais de classificação.
///
/// Consulto o utilizador e o seu perfil
/// através do IUnitOfWork.
///
/// Não utilizo um UserId recebido
/// diretamente do frontend.
/// </summary>
public static class RatingAccess
{
    /// <summary>
    /// Defini este método para obter
    /// a identidade autenticada e confirmar
    /// que a conta pode utilizar o sistema.
///
/// Devolvo o identificador do utilizador
/// e a indicação de acesso administrativo.
/// </summary>
    public static async Task<Result<RatingActor>> ResolveAsync(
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
            return Result<RatingActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users
            .GetByIdAsync(identityResult.Value);

        if (!userResult.IsSuccessful)
        {
            return Result<RatingActor>.Failure(
                userResult.Error.Type == ErrorType.NotFound
                    ? Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "A conta não está disponível.")
                    : userResult.Error);
        }

        var user = userResult.Value!;

        if (!user.IsActive ||
            user.IsDeleted ||
            !user.IsApproved)
        {
            return Result<RatingActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada."));
        }

        var roleResult = await unitOfWork.UsersRole
            .GetByIdAsync(user.UsersRoleId);

        if (!roleResult.IsSuccessful)
        {
            return Result<RatingActor>.Failure(
                roleResult.Error.Type == ErrorType.NotFound
                    ? Error.Forbidden(
                        ErrorCodes.Auth.Forbidden,
                        "O perfil do utilizador não está disponível.")
                    : roleResult.Error);
        }

        string roleName = roleResult.Value!.RoleName;

        if (!AppRoles.IsValid(roleName))
        {
            return Result<RatingActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "O perfil não está autorizado."));
        }

        bool isAdministrator = string.Equals(
            roleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase);

        return Result<RatingActor>.Success(
            new RatingActor(
                user.UserId,
                isAdministrator));
    }
}
