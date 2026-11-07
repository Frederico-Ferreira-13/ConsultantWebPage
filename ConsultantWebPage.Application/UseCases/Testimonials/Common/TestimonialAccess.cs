using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Testimonials.Common;

public static class TestimonialAccess
{
    /// <summary>
    /// Defini este método para confirmar se o utilizador
    /// pode moderar os testemunhos de um consultor.
    /// </summary>
    public static async Task<Result> CanModerateAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        int consultantId)
    {
        if (consultantId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            unitOfWork,
            currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        var actor = actorResult.Value!;

        if (!actor.IsAdministrator &&
            actor.UserId != consultantId)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para moderar " +
                    "os testemunhos deste consultor."));
        }

        return Result.Success();
    }

    /// <summary>
    /// Defini este método para validar o consultor
    /// ao qual será submetido um testemunho público.
    /// </summary>
    public static async Task<Result> ValidateConsultantAsync(
        IUnitOfWork unitOfWork,
        int consultantId)
    {
        if (consultantId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."));
        }

        var userResult =
            await unitOfWork.Users.GetByIdAsync(consultantId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        if (!user.IsActive ||
            user.IsDeleted ||
            !user.IsApproved)
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O consultor não está disponível."));
        }

        var roleResult =
            await unitOfWork.UsersRole.GetByIdAsync(user.UsersRoleId);

        if (!roleResult.IsSuccessful)
            return Result.Failure(roleResult.Error);

        if (!string.Equals(
            roleResult.Value!.RoleName,
            AppRoles.Consultant,
            StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O consultor não está disponível."));
        }

        return Result.Success();
    }
}
