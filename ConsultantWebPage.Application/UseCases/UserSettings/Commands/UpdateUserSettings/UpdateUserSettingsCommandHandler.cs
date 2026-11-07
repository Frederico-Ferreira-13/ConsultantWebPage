using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserSettings.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.UserSettings.Commands.UpdateUserSettings;

public sealed class UpdateUserSettingsCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateUserSettingsCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateUserSettingsCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        UpdateUserSettingsCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var accessResult = await UserSettingsAccess.CheckOwnerAsync(
            _unitOfWork,
            _currentUserService,
            command.UserId);

        if (!accessResult.IsSuccessful)
            return Result.Failure(accessResult.Error);

        var settingsResult = await _unitOfWork.UserSettings
            .GetByUserIdAsync(command.UserId);

        if (!settingsResult.IsSuccessful)
            return Result.Failure(settingsResult.Error);

        var settings = settingsResult.Value!;

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return Task.FromResult(
                    settings.Update(
                        command.Theme,
                        command.Language,
                        command.ReceiveNotifications));
            },
            "Erro ao atualizar as configurações.");
    }
}
