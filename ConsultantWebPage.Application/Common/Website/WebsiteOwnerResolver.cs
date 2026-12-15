using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace ConsultantWebPage.Application.Common.Website;

/// <summary>
/// Resolve o proprietário principal do website
/// e confirma que a conta está apta a receber leads.
/// </summary>
public sealed class WebsiteOwnerResolver
    : IWebsiteOwnerResolver
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly WebsiteOwnerSettings _settings;

   public WebsiteOwnerResolver(
        IUnitOfWork unitOfWork,
        IOptions<WebsiteOwnerSettings> options)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        ArgumentNullException.ThrowIfNull(options);

        _settings = options.Value;
    }

    public async Task<Result<int>> ResolveOwnerUserIdAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_settings.OwnerUserId <= 0)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O proprietário do website não está configurado."
                )
            );
        }

        // Consultar o utilizador configurado.

        var userResult =
            await _unitOfWork.Users.GetByIdAsync(
                _settings.OwnerUserId
            );

        if (!userResult.IsSuccessful)
        {
            return Result<int>.Failure(userResult.Error);
        }

        var owner = userResult.Value!;

        // A conta deve estar operacional.

        if (!owner.IsActive ||
            owner.IsDeleted ||
            !owner.IsApproved)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A conta do proprietário não está ativa e aprovada."
                )
            );
        }

        // Confirmar que o proprietário é ADMIN.

        var roleResult =
            await _unitOfWork.UsersRole.GetByIdAsync(
                owner.UsersRoleId
            );

        if (!roleResult.IsSuccessful)
        {
            return Result<int>.Failure(roleResult.Error);
        }

        bool isAdministrator = string.Equals(
            roleResult.Value!.RoleName,
            AppRoles.Admin,
            StringComparison.OrdinalIgnoreCase
        );

        if (!isAdministrator)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O proprietário configurado não possui o perfil ADMIN."
                )
            );
        }

        return Result<int>.Success(owner.UserId);
    }
}