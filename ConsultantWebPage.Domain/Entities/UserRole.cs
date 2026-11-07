
using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os perfis
/// de acesso utilizados pelos utilizadores.
///
/// O objetivo é identificar os diferentes níveis
/// de acesso existentes na plataforma.
///
/// Atualmente utilizo os perfis ADMIN, CONSULTANT
/// e CLIENT, definidos na classe AppRoles.
///
/// Centralizei a validação dos nomes e impeço
/// a alteração de perfis já criados para proteger
/// a consistência das regras de autorização.
/// </summary>
public class UsersRole : Entity
{
    private const int MaxRoleNameLength = 50;

    public int UsersRoleId => Id;

    public string RoleName { get; private set; } = string.Empty;

    private UsersRole()
    {
    }

    private UsersRole(string roleName)
    {
        RoleName = roleName;
    }

    public static Result<UsersRole> Create(string? roleName)
    {
        // Normalizo o nome para utilizar
        // os mesmos valores definidos em AppRoles.
        string normalizedName =
            NormalizeRoleName(roleName);

        // Verifico se o nome é válido.
        Error? validationError =
            ValidateRoleName(normalizedName);

        if (validationError is not null)
        {
            return Result<UsersRole>.Failure(
                validationError.Value
            );
        }

        // Crio o perfil depois de validar o nome.
        var usersRole = new UsersRole(normalizedName);

        return Result<UsersRole>.Success(usersRole);
    }

    public Result Update(string? newRoleName)
    {
        // Normalizo e valido o nome recebido.
        string normalizedName =
            NormalizeRoleName(newRoleName);

        Error? validationError =
            ValidateRoleName(normalizedName);

        if (validationError is not null)
        {
            return Result.Failure(validationError.Value);
        }

        // Se o nome continuar igual,
        // não é necessário modificar a entidade.
        if (RoleName.Equals(
            normalizedName,
            StringComparison.Ordinal))
        {
            return Result.Success();
        }

        // Impede a alteração do significado
        // de um perfil de acesso existente.
        return Error.Conflict(
            ErrorCodes.Business.InvalidOperation,
            "Não é permitido alterar o nome de um perfil de acesso do sistema."
        );
    }

    private static string NormalizeRoleName(string? roleName)
    {
        return roleName?.Trim().ToUpperInvariant()
            ?? string.Empty;
    }

    private static Error? ValidateRoleName(string roleName)
    {
        // Verifico se foi indicado um nome.
        if (string.IsNullOrWhiteSpace(roleName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do perfil de acesso é obrigatório."
            );
        }

        // Verifico o comprimento máximo permitido.
        if (roleName.Length > MaxRoleNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do perfil não pode exceder {MaxRoleNameLength} caracteres."
            );
        }

        // Apenas aceito os perfis atualmente
        // reconhecidos pela aplicação.
        if (!AppRoles.IsValid(roleName))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O perfil de acesso indicado não é reconhecido pela aplicação."
            );
        }

        // O nome respeita as regras definidas.
        return null;
    }
}
