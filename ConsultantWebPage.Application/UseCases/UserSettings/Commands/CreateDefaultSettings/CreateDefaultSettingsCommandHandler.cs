using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserSettings.Common;
using ConsultantWebPage.Application.UseCases.UserSettings.DTOs;
using ConsultantWebPage.Application.UseCases.UserSettings.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using SettingsEntity = ConsultantWebPage.Domain.Entities.UserSettings;

namespace ConsultantWebPage.Application.UseCases.UserSettings.Commands.CreateDefaultSettings;

public sealed class CreateDefaultSettingsCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          CreateDefaultSettingsCommand,
          Result<UserSettingsResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreateDefaultSettingsCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserSettingsResponseDto>> HandleAsync(
        CreateDefaultSettingsCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var accessResult = await UserSettingsAccess.CheckOwnerAsync(
            _unitOfWork,
            _currentUserService,
            command.UserId);

        if (!accessResult.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                accessResult.Error);
        }

        var existingResult = await _unitOfWork.UserSettings
            .GetByUserIdAsync(command.UserId);

        if (existingResult.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "O utilizador já possui configurações."));
        }

        if (existingResult.Error.Type != ErrorType.NotFound)
        {
            return Result<UserSettingsResponseDto>.Failure(
                existingResult.Error);
        }

        // O Domain define os valores aceites.
        var createResult = SettingsEntity.Create(
            command.UserId,
            "light",
            "pt-PT",
            true);

        if (!createResult.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                createResult.Error);
        }

        var settings = createResult.Value!;

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.UserSettings
                    .AddAsync(settings);

                if (!addResult.IsSuccessful)
                {
                    return Result<SettingsEntity>.Failure(
                        addResult.Error);
                }

                return Result<SettingsEntity>.Success(settings);
            },
            "Erro ao criar as configurações padrão.");

        if (!saveResult.IsSuccessful)
        {
            return Result<UserSettingsResponseDto>.Failure(
                saveResult.Error);
        }

        return Result<UserSettingsResponseDto>.Success(
            settings.ToResponseDto());
    }
}
