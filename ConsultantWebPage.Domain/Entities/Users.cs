using System;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os utilizadores
/// registados na plataforma ConsultantWebPage.
///
/// O objetivo é guardar os dados de identificação,
/// contactos, perfil de acesso e informações públicas
/// de cada utilizador.
///
/// Também controlo a aprovação, ativação
/// e desativação das contas.
///
/// Utilizo ContactInfo para garantir a consistência
/// dos contactos e ISoftDeletable para permitir
/// a desativação sem eliminar o registo da base de dados.
/// </summary>
public class Users : Entity, ISoftDeletable
{
    private const int MaxFullNameLength = 255;
    private const int MaxUserNameLength = 255;
    private const int MaxSocialUrlLength = 2000;

    public int UserId => Id;

    public int UsersRoleId { get; private set; }

    public virtual UsersRole? Role { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool IsDeleted => DeletedAt.HasValue;

    public bool IsApproved { get; private set; } = false;

    public string FullName { get; private set; } = string.Empty;

    public string UserName { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string Salt { get; private set; } = string.Empty;

    public ContactInfo Contact { get; private set; } = null!;

    public string? ProfilePicture { get; private set; }

    public string? FacebookUrl { get; private set; }

    public string? InstagramUrl { get; private set; }

    public string? XUrl { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastUpdatedAt { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    private Users()
    {
    }

    private Users(
        string name,
        string userName,
        ContactInfo contact,
        int roleId)
    {
        FullName = name;
        UserName = userName;
        Contact = contact;
        UsersRoleId = roleId;

        IsActive = true;
        IsApproved = false;

        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Users> Create(
        string? name,
        string? userName,
        ContactInfo? contact,
        int roleId)
    {
        string normalizedName =
            name?.Trim() ?? string.Empty;

        string normalizedUserName =
            userName?.Trim() ?? string.Empty;

        Error? nameError = ValidateName(
            normalizedName,
            "nome completo",
            MaxFullNameLength
        );

        if (nameError is not null)
        {
            return Result<Users>.Failure(nameError.Value);
        }

        Error? userNameError = ValidateName(
            normalizedUserName,
            "nome de utilizador",
            MaxUserNameLength
        );

        if (userNameError is not null)
        {
            return Result<Users>.Failure(userNameError.Value);
        }

        if (contact is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A informação de contacto é obrigatória."
            );
        }

        if (roleId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do perfil de acesso é inválido."
            );
        }

        var user = new Users(
            normalizedName,
            normalizedUserName,
            contact,
            roleId
        );

        return Result<Users>.Success(user);
    }

    public Result UpdateFullName(string? newName)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        string normalizedName =
            newName?.Trim() ?? string.Empty;

        Error? error = ValidateName(
            normalizedName,
            "nome completo",
            MaxFullNameLength
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        if (FullName == normalizedName)
        {
            return Result.Success();
        }

        FullName = normalizedName;
        Touch();

        return Result.Success();
    }

    public Result UpdateContact(ContactInfo? newContact)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        if (newContact is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A informação de contacto é obrigatória."
            );
        }

        if (Contact.Equals(newContact))
        {
            return Result.Success();
        }

        Contact = newContact;
        Touch();

        return Result.Success();
    }

    public Result UpdateUserName(string? newUserName)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        string normalizedUserName =
            newUserName?.Trim() ?? string.Empty;

        Error? error = ValidateName(
            normalizedUserName,
            "nome de utilizador",
            MaxUserNameLength
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        if (UserName == normalizedUserName)
        {
            return Result.Success();
        }

        UserName = normalizedUserName;
        Touch();

        return Result.Success();
    }

    public Result SetPassword(string passwordHash, string salt)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) ||
            string.IsNullOrWhiteSpace(salt))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "As credenciais geradas são inválidas."));
        }

        PasswordHash = passwordHash;
        Salt = salt;

        return Result.Success();
    }

    public Result ChangeRole(int newRoleId)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        if (newRoleId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do perfil de acesso é inválido."
            );
        }

        if (UsersRoleId == newRoleId)
        {
            return Result.Success();
        }

        UsersRoleId = newRoleId;
        Touch();

        return Result.Success();
    }

    public Result UpdateSocialLinks(
        string? fb,
        string? insta,
        string? twitter)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        string? facebook = NormalizeOptionalText(fb);
        string? instagram = NormalizeOptionalText(insta);
        string? x = NormalizeOptionalText(twitter);

        Error? facebookError =
            ValidateSocialUrl(facebook, "Facebook");

        if (facebookError is not null)
        {
            return Result.Failure(facebookError.Value);
        }

        Error? instagramError =
            ValidateSocialUrl(instagram, "Instagram");

        if (instagramError is not null)
        {
            return Result.Failure(instagramError.Value);
        }

        Error? xError = ValidateSocialUrl(x, "X");

        if (xError is not null)
        {
            return Result.Failure(xError.Value);
        }

        if (FacebookUrl == facebook &&
            InstagramUrl == instagram &&
            XUrl == x)
        {
            return Result.Success();
        }

        FacebookUrl = facebook;
        InstagramUrl = instagram;
        XUrl = x;

        Touch();

        return Result.Success();
    }

    public Result UpdateProfilePicture(string? fileName)
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        string? normalizedPicture =
            NormalizeOptionalText(fileName);

        if (ProfilePicture == normalizedPicture)
        {
            return Result.Success();
        }

        ProfilePicture = normalizedPicture;
        Touch();

        return Result.Success();
    }

    public Result Approve()
    {
        if (!IsActive)
        {
            return InactiveUserError();
        }

        if (IsApproved)
        {
            return Result.Success();
        }

        IsApproved = true;
        Touch();

        return Result.Success();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        DateTime now = DateTime.UtcNow;

        IsActive = false;
        DeletedAt = now;
        LastUpdatedAt = now;
    }

    public void Delete()
    {
        Deactivate();
    }

    public void Activate()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
        DeletedAt = null;

        Touch();
    }

    private void Touch()
    {
        LastUpdatedAt = DateTime.UtcNow;
    }

    private static Error? ValidateName(
        string value,
        string fieldName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                $"O {fieldName} é obrigatório."
            );
        }

        if (value.Length > maxLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O {fieldName} não pode exceder {maxLength} caracteres."
            );
        }

        return null;
    }

    private static string? NormalizeOptionalText(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static Error? ValidateSocialUrl(
        string? url,
        string platform)
    {
        if (url is null)
        {
            return null;
        }

        if (url.Length > MaxSocialUrlLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O endereço de {platform} não pode exceder {MaxSocialUrlLength} caracteres."
            );
        }

        bool validUrl = Uri.TryCreate(
            url,
            UriKind.Absolute,
            out Uri? uri
        ) &&
        (uri.Scheme == Uri.UriSchemeHttp ||
         uri.Scheme == Uri.UriSchemeHttps);

        if (!validUrl)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O endereço de {platform} deve ser uma URL HTTP/HTTPS válida."
            );
        }

        return null;
    }

    private static Error InactiveUserError()
    {
        return Error.Conflict(
            ErrorCodes.Business.InvalidOperation,
            "Não é possível alterar uma conta inativa."
        );
    }
}
