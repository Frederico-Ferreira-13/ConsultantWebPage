using System;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos perfis
/// de acesso dos utilizadores.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IUsersRoleRepository para permitir
/// consultar perfis através do nome
/// e verificar se estão associados a utilizadores.
///
/// Utilizo ApplicationDbContext para executar
/// as consultas através do Entity Framework Core.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class UsersRoleRepository
    : GenericRepository<UsersRole>,
      IUsersRoleRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor
    /// da classe GenericRepository.
    /// </summary>
    public UsersRoleRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// um perfil de acesso através do nome.
    ///
    /// Normalizo o nome recebido,
    /// removendo espaços exteriores
    /// e convertendo-o para maiúsculas.
    ///
    /// Aplico a mesma normalização
    /// utilizada pela entidade UsersRole.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada apenas à consulta.
    ///
    /// Utilizo SingleOrDefaultAsync porque
    /// cada nome de perfil deve ser único.
    ///
    /// Quando não encontro o perfil,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<UsersRole>> GetByNameAsync(
        string roleName)
    {
        // Normalizo o nome recebido.
        string normalizedRoleName =
            roleName?.Trim().ToUpperInvariant()
            ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedRoleName))
        {
            return Result<UsersRole>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do perfil de acesso é obrigatório."
                )
            );
        }

        // Valido o comprimento máximo
        // definido na entidade UsersRole.
        if (normalizedRoleName.Length > 50)
        {
            return Result<UsersRole>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do perfil de acesso não pode " +
                    "exceder 50 caracteres."
                )
            );
        }

        // Procuro o perfil pelo nome normalizado.
        UsersRole? role = await _dbSet
            .AsNoTracking()
            .SingleOrDefaultAsync(r =>
                r.RoleName == normalizedRoleName);

        // Verifico se o perfil existe.
        if (role is null)
        {
            return Result<UsersRole>.Failure(
                Error.NotFound(
                    "USER_ROLE.NOT_FOUND",
                    $"O perfil '{normalizedRoleName}' " +
                    "não foi encontrado."
                )
            );
        }

        return Result<UsersRole>.Success(role);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se um perfil de acesso está associado
    /// a algum utilizador da plataforma.
    ///
    /// Utilizo UsersRoleId para identificar
    /// os utilizadores com o perfil indicado.
    ///
    /// Consulto a tabela Users,
    /// e não a tabela UsersRoles.
    ///
    /// Considero também as contas inativas,
    /// porque continuam a existir na base de dados
    /// e mantêm a associação ao perfil.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência sem carregar os utilizadores.
    ///
    /// Devolvo Success(true) quando existe
    /// pelo menos um utilizador associado.
    ///
    /// Devolvo Success(false) quando
    /// não existem associações.
    /// </summary>
    public async Task<Result<bool>> IsInUseAsync(
        int roleId)
    {
        // Valido o identificador do perfil.
        if (roleId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do perfil " +
                    "de acesso é inválido."
                )
            );
        }

        // Verifico se existem utilizadores
        // associados ao perfil indicado.
        bool isInUse = await _context.Users
            .AnyAsync(u =>
                u.UsersRoleId == roleId);

        return Result<bool>.Success(isInUse);
    }
}
