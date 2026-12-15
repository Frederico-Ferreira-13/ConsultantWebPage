using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using RealEstateEntity = ConsultantWebPage.Domain.Entities.RealEstate;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Common;

/// <summary>
/// Representa a identidade e as permissões
/// de quem gere imóveis na plataforma.
/// </summary>
public sealed record RealEstateActor(
    int UserId,
    bool IsAdministrator)
{
    /// <summary>
    /// Permite gerir imóveis ao administrador
    /// ou ao consultor responsável.
    /// </summary>
    public bool CanManage(RealEstateEntity property)
    {
        return IsAdministrator ||
               property.ConsultantId == UserId;
    }

    /// <summary>
    /// Define quem pode ativar ou desativar imóveis.
    ///
    /// Nesta primeira fase, apenas o administrador
    /// pode publicar imóveis.
    ///
    /// Futuramente, esta regra poderá consultar
    /// permissões delegadas pelo administrador.
    /// </summary>
    public bool CanPublish(RealEstateEntity property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return IsAdministrator;
    }
}

/// <summary>
/// Resolve a identidade, o estado da conta
/// e o perfil de acesso do utilizador autenticado.
/// </summary>
public static class RealEstateAccess
{
    public static async Task<Result<RealEstateActor>> ResolveAsync(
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
            return Result<RealEstateActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users
            .GetByIdAsync(identityResult.Value);

        if (!userResult.IsSuccessful)
        {
            return Result<RealEstateActor>.Failure(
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
            return Result<RealEstateActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada."));
        }

        var roleResult = await unitOfWork.UsersRole
            .GetByIdAsync(user.UsersRoleId);

        if (!roleResult.IsSuccessful)
        {
            return Result<RealEstateActor>.Failure(
                roleResult.Error);
        }

        string roleName = roleResult.Value!.RoleName;

        bool isAdmin = string.Equals(
            roleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase);

        bool isConsultant = string.Equals(
            roleName,
            AppRoles.Consultant,
            StringComparison.OrdinalIgnoreCase);

        if (!isAdmin && !isConsultant)
        {
            return Result<RealEstateActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir imóveis."));
        }

        return Result<RealEstateActor>.Success(
            new RealEstateActor(user.UserId, isAdmin));
    }
}