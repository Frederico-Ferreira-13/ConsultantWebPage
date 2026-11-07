using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserSettings.Common;

public static class UserSettingsAccess
{
    public static async Task<Result> CheckOwnerAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        int userId)
    {
        if (userId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var identityResult =
            await currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful ||
            identityResult.Value <= 0)
        {
            return Result.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        if (identityResult.Value != userId)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Só pode aceder às suas próprias configurações."));
        }

        var userResult =
            await unitOfWork.Users.GetByIdAsync(userId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        if (!user.IsActive || user.IsDeleted)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta encontra-se inativa."));
        }

        return Result.Success();
    }
}
