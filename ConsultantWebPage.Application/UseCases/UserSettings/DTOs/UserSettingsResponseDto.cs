namespace ConsultantWebPage.Application.UseCases.UserSettings.DTOs;

public sealed record UserSettingsResponseDto(
    int UserSettingsId,
    int UserId,
    string Theme,
    string Language,
    bool ReceiveNotifications
);
