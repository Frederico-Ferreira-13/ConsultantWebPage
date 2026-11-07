namespace ConsultantWebPage.Application.UseCases.UserSettings.Commands.UpdateUserSettings;

public sealed record UpdateUserSettingsCommand(
    int UserId,
    string Theme,
    string Language,
    bool ReceiveNotifications
);
