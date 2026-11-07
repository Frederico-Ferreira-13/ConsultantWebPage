using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar o perfil
/// profissional e público de um consultor imobiliário.
///
/// O objetivo é permitir que cada consultor apresente
/// a sua experiência, biografia, fotografia e redes sociais.
///
/// Cada perfil está associado a um utilizador através
/// da propriedade UserId.
///
/// Utilizo métodos específicos para criar e atualizar
/// os dados, garantindo que as regras de validação
/// são respeitadas.
/// </summary>
public class AboutMe : Entity
{
    private const int MaxBioLength = 2000;
    private const int MaxUrlLength = 2048;

    public int UserId { get; private set; }

    public string Bio { get; private set; } = string.Empty;
    public string ProfileImageUrl { get; private set; } = string.Empty;
    public int YearsOfExperience { get; private set; }

    public string? LinkedInUrl { get; private set; }
    public string? InstagramUrl { get; private set; }
    public string? XUrl { get; private set; }
    public string? FacebookUrl { get; private set; }

    public virtual Users? User { get; private set; }

    private AboutMe() {}

   private AboutMe(int userId, string bio, string profileImageUrl, int yearsOfExperience,
        string? linkedIn, string? instagram, string? x, string? facebook)
    {
        UserId = userId;

        ApplyProfileData(
            bio,
            profileImageUrl,
            yearsOfExperience,
            linkedIn,
            instagram,
            x,
            facebook
        );
    }

    public static Result<AboutMe> Create(int userId, string bio, string profileImageUrl,
        int yearsOfExperience, string? linkedIn, string? instagram, string? x, string? facebook)
    {
        Error? error = Validate(
            userId,
            bio,
            profileImageUrl,
            yearsOfExperience,
            linkedIn,
            instagram,
            x,
            facebook
        );

        if (error is not null)
        {
            return Result<AboutMe>.Failure(error.Value);
        }

        var aboutMe = new AboutMe(
            userId,
            bio!,
            profileImageUrl,
            yearsOfExperience,
            linkedIn,
            instagram,
            x,
            facebook
        );

        return Result<AboutMe>.Success(aboutMe);
    }

    public Result Update(string bio, string profileImageUrl, int yearsOfExperience,
        string? linkedIn, string? instagram, string? x, string? facebook)
    {
        Error? error = Validate(
            UserId,
            bio,
            profileImageUrl,
            yearsOfExperience,
            linkedIn,
            instagram,
            x,
            facebook
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        ApplyProfileData(
            bio!,
            profileImageUrl,
            yearsOfExperience,
            linkedIn,
            instagram,
            x,
            facebook
        );

        return Result.Success();
    }

    private void ApplyProfileData(string bio, string? profileImageUrl, int yearsOfExperience,
        string? linkedIn, string? instagram, string? x, string? facebook)
    {
        Bio = bio.Trim();

        ProfileImageUrl =
            profileImageUrl?.Trim() ?? string.Empty;

        YearsOfExperience = yearsOfExperience;

        LinkedInUrl = NormalizeOptionalUrl(linkedIn);
        InstagramUrl = NormalizeOptionalUrl(instagram);
        XUrl = NormalizeOptionalUrl(x);
        FacebookUrl = NormalizeOptionalUrl(facebook);
    }

    private static string? NormalizeOptionalUrl(string? url)
    {
        return string.IsNullOrWhiteSpace(url)
            ? null
            : url.Trim();
    }

    private static bool IsValidSocialUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return true;
        }

        string normalized = url.Trim();

        if (normalized.Length > MaxUrlLength)
        {
            return false;
        }

        if (!Uri.TryCreate(
            normalized,
            UriKind.Absolute,
            out Uri? uri))
        {
            return false;
        }

        return uri.Scheme == Uri.UriSchemeHttp ||
               uri.Scheme == Uri.UriSchemeHttps;
    }

    private static Error? Validate(int userId, string? bio, string? profileImageUrl, int yearsOfExperience,
        string? linkedIn, string? instagram, string? x, string? facebook)
    {
        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        if (bio is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A biografia não pode ser nula."
            );
        }

        if (bio.Trim().Length > MaxBioLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A biografia não pode exceder {MaxBioLength} caracteres."
            );
        }

        if (yearsOfExperience < 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "Os anos de experiência não podem ser negativos."
            );
        }

        if (profileImageUrl?.Trim().Length > MaxUrlLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O endereço da imagem de perfil é demasiado longo."
            );
        }

        // Verifico as redes sociais através
        // do mesmo método de validação.
        var socialLinks = new (string Name, string? Url)[]
        {
            ("LinkedIn", linkedIn),
            ("Instagram", instagram),
            ("X", x),
            ("Facebook", facebook)
        };

        foreach (var (name, url) in socialLinks)
        {
            if (!IsValidSocialUrl(url))
            {
                return Error.Validation(
                    ErrorCodes.Input.Invalid,
                    $"O endereço de {name} deve ser uma URL HTTP ou HTTPS válida."
                );
            }
        }

        return null;
    }
}
