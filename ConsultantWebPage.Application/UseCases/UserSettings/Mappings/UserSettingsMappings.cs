using ConsultantWebPage.Application.UseCases.UserSettings.DTOs;
using SettingsEntity = ConsultantWebPage.Domain.Entities.UserSettings;

namespace ConsultantWebPage.Application.UseCases.UserSettings.Mappings;

public static class UserSettingsMappings
{
    public static UserSettingsResponseDto ToResponseDto(
        this SettingsEntity settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return new UserSettingsResponseDto(
            settings.UserSettingsId,
            settings.UserId,
            settings.Theme,
            settings.Language,
            settings.ReceiveNotifications);
    }
}
