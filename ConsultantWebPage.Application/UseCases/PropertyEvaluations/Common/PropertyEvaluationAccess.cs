using System;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Common;

/// <summary>
/// Criei este record para representar
/// o utilizador autorizado a gerir avaliações.
///
/// Guardo o identificador e a informação
/// necessária para distinguir administradores
/// de consultores imobiliários.
/// </summary>
public sealed record PropertyEvaluationActor(
    int UserId,
    bool IsAdministrator)
{
    /// <summary>
    /// Defini este método para verificar
    /// se o utilizador pode gerir uma avaliação.
    ///
    /// O administrador pode gerir todas,
    /// enquanto o consultor apenas pode
    /// gerir as suas próprias avaliações.
    /// </summary>
    public bool CanManage(PropertyEvaluationEntity evaluation)
    {
        return IsAdministrator ||
               evaluation.ConsultantId == UserId;
    }

    /// <summary>
    /// Defini este método para verificar
    /// se o utilizador pode consultar
    /// os pedidos de determinado consultor.
    /// </summary>
    public bool CanAccessConsultant(int consultantId)
    {
        return IsAdministrator ||
               consultantId == UserId;
    }
}

/// <summary>
/// Criei esta classe para centralizar
/// as verificações de acesso às avaliações.
///
/// Consulto a identidade, o estado da conta
/// e a role atual através do UnitOfWork.
///
/// Não confio em permissões enviadas
/// diretamente pelo frontend.
/// </summary>
public static class PropertyEvaluationAccess
{
    /// <summary>
    /// Defini este método para identificar
    /// o utilizador autenticado e verificar
    /// se tem permissões de gestão.
    /// </summary>
    public static async Task<Result<PropertyEvaluationActor>> ResolveAsync(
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
            return Result<PropertyEvaluationActor>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        var userResult = await unitOfWork.Users
            .GetByIdAsync(identityResult.Value);

        if (!userResult.IsSuccessful)
        {
            return Result<PropertyEvaluationActor>.Failure(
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
            return Result<PropertyEvaluationActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não está autorizada a gerir avaliações."));
        }

        var roleResult = await unitOfWork.UsersRole
            .GetByIdAsync(user.UsersRoleId);

        if (!roleResult.IsSuccessful)
        {
            return Result<PropertyEvaluationActor>.Failure(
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
            return Result<PropertyEvaluationActor>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para gerir avaliações."));
        }

        return Result<PropertyEvaluationActor>.Success(
            new PropertyEvaluationActor(
                user.UserId,
                isAdministrator));
    }

    /// <summary>
    /// Criei este método para validar
    /// o consultor destinatário de um pedido público.
    ///
    /// Confirmo que existe, está ativo,
    /// está aprovado e possui a role de consultor.
    ///
    /// Utilizo esta validação para evitar
    /// pedidos associados a contas inválidas.
    /// </summary>
    public static async Task<Result> ValidateConsultantAsync(
        IUnitOfWork unitOfWork,
        int consultantId)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);

        if (consultantId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."));
        }

        var consultantResult = await unitOfWork.Users
            .GetByIdAsync(consultantId);

        if (!consultantResult.IsSuccessful)
            return Result.Failure(consultantResult.Error);

        var consultant = consultantResult.Value!;

        if (!consultant.IsActive ||
            consultant.IsDeleted ||
            !consultant.IsApproved)
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O consultor indicado não está disponível."));
        }

        var roleResult = await unitOfWork.UsersRole
            .GetByIdAsync(consultant.UsersRoleId);

        if (!roleResult.IsSuccessful)
            return Result.Failure(roleResult.Error);

        string roleName = roleResult.Value!.RoleName;

        bool isConsultant = string.Equals(
            roleName,
            AppRoles.Consultant,
            StringComparison.OrdinalIgnoreCase);

        bool isAdministrator = string.Equals(
            roleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase);

        if (!isConsultant && !isAdministrator)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O destinatário indicado não está autorizado " +
                    "a receber avaliações imobiliárias."));
        }

        return Result.Success();
    }
    }
