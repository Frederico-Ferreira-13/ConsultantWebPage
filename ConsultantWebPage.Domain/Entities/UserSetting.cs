using System;
using System.Globalization;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar as preferências
/// pessoais dos utilizadores da plataforma.
///
/// O objetivo é guardar o tema, o idioma
/// e a preferência de notificações.
///
/// Cada utilizador possui apenas um conjunto
/// de configurações pessoais.
///
/// Centralizei as validações para garantir
/// que os valores são consistentes na criação
/// e na atualização.
/// </summary>
public class UserSettings : Entity
{
    private const int MaxThemeLength = 50;
    private const int MaxLanguageLength = 10;

    private const string LightTheme = "light";
    private const string DarkTheme = "dark";

    private const string DefaultLanguage = "pt-PT";

    public int UserSettingsId => Id;

    public int UserId { get; private set; }

    public string Theme { get; private set; } = LightTheme;

    /// <summary>
    /// Guarda o idioma preferido do utilizador.
    ///
    /// Utilizo pt-PT como idioma inicial.
    /// </summary>
    public string Language { get; private set; }
        = DefaultLanguage;

    public bool ReceiveNotifications { get; private set; }

    public virtual Users? User { get; private set; }

    private UserSettings()
    {
    }

    private UserSettings(
        int userId,
        string theme,
        string language,
        bool receiveNotifications)
    {
        UserId = userId;
        Theme = theme;
        Language = language;
        ReceiveNotifications = receiveNotifications;
    }

    public static Result<UserSettings> Create(
        int userId,
        string? theme,
        string? language,
        bool receiveNotifications)
    {
        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        string normalizedTheme =
            NormalizeTheme(theme);

        Result<string> languageResult =
            NormalizeLanguage(language);

        if (languageResult.IsFailure)
        {
            return Result<UserSettings>.Failure(
                languageResult.Error
            );
        }

        Error? validationError =
            ValidateTheme(normalizedTheme);

        if (validationError is not null)
        {
            return Result<UserSettings>.Failure(
                validationError.Value
            );
        }

        var settings = new UserSettings(
            userId,
            normalizedTheme,
            languageResult.Value!,
            receiveNotifications
        );

        return Result<UserSettings>.Success(settings);
    }

    public Result Update(
        string? theme,
        string? language,
        bool receiveNotifications)
    {
        string normalizedTheme =
            NormalizeTheme(theme);

        Result<string> languageResult =
            NormalizeLanguage(language);

        if (languageResult.IsFailure)
        {
            return Result.Failure(
                languageResult.Error
            );
        }

        Error? validationError =
            ValidateTheme(normalizedTheme);

        if (validationError is not null)
        {
            return Result.Failure(
                validationError.Value
            );
        }

        Theme = normalizedTheme;
        Language = languageResult.Value!;
        ReceiveNotifications = receiveNotifications;

        return Result.Success();
    }

    public Result UpdateTheme(string? theme)
    {
        return Update(
            theme,
            Language,
            ReceiveNotifications
        );
    }

    public Result UpdateLanguage(string? language)
    {
        return Update(
            Theme,
            language,
            ReceiveNotifications
        );
    }

    public Result UpdateNotifications(bool enabled)
    {
        if (ReceiveNotifications == enabled)
        {
            return Result.Success();
        }

        ReceiveNotifications = enabled;

        return Result.Success();
    }

    private static string NormalizeTheme(string? theme)
    {
        return theme?.Trim().ToLowerInvariant()
            ?? string.Empty;
    }

    private static Error? ValidateTheme(string theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O tema é obrigatório."
            );
        }

        if (theme.Length > MaxThemeLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O nome do tema é demasiado longo."
            );
        }

        if (theme != LightTheme &&
            theme != DarkTheme)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O tema deve ser light ou dark."
            );
        }

        return null;
    }

    private static Result<string> NormalizeLanguage(
        string? language)
    {
        string normalized =
            language?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O idioma é obrigatório."
            );
        }

        if (normalized.Length > MaxLanguageLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do idioma é demasiado longo."
            );
        }

        try
        {
            CultureInfo culture =
                CultureInfo.GetCultureInfo(normalized);

            // Não aceito a cultura invariante
            // como preferência de idioma.
            if (string.IsNullOrEmpty(culture.Name))
            {
                return Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O idioma indicado é inválido."
                );
            }

            return Result<string>.Success(culture.Name);
        }
        catch (CultureNotFoundException)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O idioma indicado não é reconhecido."
            );
        }
    }
}
