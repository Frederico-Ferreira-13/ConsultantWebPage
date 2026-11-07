using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Common;

public static class UserRoleAccess
{
    public static async Task<Result> RequireAdministratorAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        var actorResult = await RealEstateAccess.ResolveAsync(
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
