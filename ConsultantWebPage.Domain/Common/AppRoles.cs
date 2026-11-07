using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe para centralizar os perfis de utilizador
/// existentes na aplicação.
///
/// Desta forma, evito utilizar nomes de perfis escritos
/// diretamente em diferentes partes do projeto.
///
/// Estes valores devem corresponder aos perfis registados
/// na tabela UserRoles da base de dados.
/// </summary>
///
public static class AppRoles
{
     /// <summary>
    /// Perfil responsável pela administração da plataforma.
    /// </summary>
    public const string Admin = "Administrador";

    /// <summary>
    /// Perfil atribuído aos consultores imobiliários.
    /// </summary>
    public const string Consultant = "Consultor";

    /// <summary>
    /// Perfil atribuído aos clientes da plataforma.
    /// </summary>
    public const string Client = "Cliente";

    public const string AdminOrConsultant = Admin + "," + Consultant;

    /// <summary>
    /// Criei esta coleção para disponibilizar todos os perfis
    /// reconhecidos pela aplicação.
    ///
    /// Utilizo uma coleção apenas de leitura para impedir
    /// alterações acidentais aos perfis disponíveis.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
        Array.AsReadOnly(new[]
    {
        Admin,
        Consultant,
        Client
    });

    /// <summary>
    /// Criei este método para verificar se um determinado
    /// perfil corresponde a um dos perfis reconhecidos.
    ///
    /// A comparação ignora diferenças entre maiúsculas
    /// e minúsculas e espaços nas extremidades.
    /// </summary>
    public static bool IsValid(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return false;

        return All.Any(existingRole =>
            string.Equals(
                existingRole,
                role.Trim(),
                StringComparison.OrdinalIgnoreCase
            ));
    }
}
