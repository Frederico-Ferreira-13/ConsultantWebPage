using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Leads.Common;

/// <summary>
/// Criei este record para representar
/// a identidade e as permissões necessárias
/// às operações sobre leads.
/// </summary>
public sealed record LeadActor(
    int UserId,
    bool IsAdministrator,
    bool IsConsultant)
{
    /// <summary>
    /// Defini este método para verificar
    /// se o utilizador pode consultar ou
    /// atualizar uma determinada lead.
    /// </summary>
    public bool CanAccess(Lead lead)
    {
        return IsAdministrator ||
            (IsConsultant && lead.ConsultantId == UserId);
    }
}

/// <summary>
/// Criei esta classe para centralizar
/// as verificações de acesso às leads.
///
/// Consulto o utilizador e a role atuais
/// na base de dados, sem confiar
/// em identificadores enviados pelo cliente.
/// </summary>
public static class LeadAccess
{
    public static async Task<Result<LeadActor>> ResolveAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        var identityResult =
            await currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful ||
            identityResult.Value <= 0)
        {
            return Result<LeadActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users.GetByIdAsync(
            identityResult.Value);

        if (!userResult.IsSuccessful ||
            userResult.Value is null ||
            !userResult.Value.IsActive ||
            userResult.Value.IsDeleted ||
            !userResult.Value.IsApproved)
        {
            return Result<LeadActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada a gerir leads."));
        }

        var roleResult = await unitOfWork.UsersRole.GetByIdAsync(
            userResult.Value.UsersRoleId);

        if (!roleResult.IsSuccessful)
        {
            return Result<LeadActor>.Failure(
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
            return Result<LeadActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir leads."));
        }

        return Result<LeadActor>.Success(
            new LeadActor(
                userResult.Value.UserId,
                isAdministrator,
                isConsultant));
    }
}
