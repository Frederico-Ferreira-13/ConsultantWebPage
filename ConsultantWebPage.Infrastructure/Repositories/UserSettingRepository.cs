using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência das configurações
/// pessoais dos utilizadores.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IUserSettingRepository para permitir
/// consultar as configurações através do UserId.
///
/// Cada utilizador pode possuir, no máximo,
/// um registo de configurações pessoais.
///
/// A criação das configurações iniciais
/// será coordenada pela Application,
/// utilizando a factory da entidade UserSettings.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class UserSettingRepository
    : GenericRepository<UserSettings>,
      IUserSettingRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor
    /// da classe GenericRepository.
    /// </summary>
    public UserSettingRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// as configurações pessoais de um utilizador.
    ///
    /// Utilizo UserId para localizar
    /// o registo associado ao utilizador indicado.
    ///
    /// Valido o identificador recebido
    /// antes de executar a consulta.
    ///
    /// Utilizo SingleOrDefaultAsync porque
    /// cada utilizador deve possuir,
    /// no máximo, um registo UserSettings.
    ///
    /// Não utilizo AsNoTracking porque
    /// esta consulta também poderá ser utilizada
    /// para atualizar as preferências do utilizador.
    ///
    /// Quando não encontro configurações,
    /// devolvo um resultado NotFound.
    ///
    /// A Application deverá garantir
    /// que o utilizador autenticado tem autorização
    /// para consultar estas configurações.
    /// </summary>
    public async Task<Result<UserSettings>>
        GetByUserIdAsync(int userId)
    {
        // Valido o identificador do utilizador.
        if (userId <= 0)
        {
            return Result<UserSettings>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."
                )
            );
        }

        // Procuro as configurações do utilizador.
        // A entidade fica acompanhada pelo EF Core.
        UserSettings? userSettings = await _dbSet
            .SingleOrDefaultAsync(
                settings => settings.UserId == userId);

        // Verifico se existem configurações.
        if (userSettings is null)
        {
            return Result<UserSettings>.Failure(
                Error.NotFound(
                    "USER_SETTINGS.NOT_FOUND",
                    "As configurações do utilizador " +
                    "não foram encontradas."
                )
            );
        }

        // Devolvo as configurações encontradas.
        return Result<UserSettings>.Success(
            userSettings);
    }
}
