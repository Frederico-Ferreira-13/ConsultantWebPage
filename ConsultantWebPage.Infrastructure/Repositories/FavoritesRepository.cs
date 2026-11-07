
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos favoritos.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IFavoriteRepository para permitir
/// consultar os favoritos de cada utilizador,
/// verificar associações entre utilizadores e imóveis,
/// contar favoritos e remover essas associações.
///
/// Cada utilizador só pode adicionar
/// o mesmo imóvel aos favoritos uma vez.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class FavoritesRepository
    : GenericRepository<Favorite>, IFavoriteRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor de GenericRepository.
    /// </summary>
    public FavoritesRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter todos
    /// os favoritos de determinado utilizador.
    ///
    /// Utilizo UserId para filtrar os resultados.
    ///
    /// Ordeno os favoritos pelos mais recentes
    /// e utilizo AsNoTracking porque esta consulta
    /// é destinada à leitura dos dados.
    ///
    /// Quando não existem favoritos,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Favorite>>>
        GetByUserIdAsync(int userId)
    {
        if (userId <= 0)
        {
            return Result<IEnumerable<Favorite>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."
                )
            );
        }

        // Obtenho os favoritos do utilizador.
        List<Favorite> favorites = await _dbSet
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ThenByDescending(f => f.Id)
            .ToListAsync();

        return Result<IEnumerable<Favorite>>.Success(
            favorites);
    }

    /// <summary>
    /// Criei este método para localizar
    /// um favorito através do utilizador
    /// e do imóvel associado.
    ///
    /// Utilizo a combinação de UserId
    /// e RealEstateId para identificar
    /// uma associação específica.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta dos dados.
    ///
    /// Quando não encontro a associação,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Favorite>>
        GetByUserIdAndRealEstateIdAsync(
            int userId,
            int realEstateId)
    {
        if (userId <= 0 || realEstateId <= 0)
        {
            return Result<Favorite>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do utilizador " +
                    "e do imóvel devem ser válidos."
                )
            );
        }

        // Procuro o favorito correspondente.
        Favorite? favorite = await _dbSet
            .AsNoTracking()
            .SingleOrDefaultAsync(f =>
                f.UserId == userId &&
                f.RealEstateId == realEstateId);

        if (favorite is null)
        {
            return Result<Favorite>.Failure(
                Error.NotFound(
                    "FAVORITE.NOT_FOUND",
                    "O imóvel não está nos favoritos " +
                    "do utilizador indicado."
                )
            );
        }

        return Result<Favorite>.Success(favorite);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se determinado utilizador já adicionou
    /// um imóvel aos seus favoritos.
    ///
    /// Utilizo AnyAsync para executar
    /// a verificação diretamente na base de dados.
    ///
    /// Devolvo Success(true) quando existe
    /// a associação e Success(false)
    /// quando não existe.
    ///
    /// Esta consulta ajuda a evitar duplicados.
    /// </summary>
    public async Task<Result<bool>> ExistsAsync(
        int userId,
        int realEstateId)
    {
        if (userId <= 0 || realEstateId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do utilizador " +
                    "e do imóvel devem ser válidos."
                )
            );
        }

        // Verifico a existência da associação.
        bool exists = await _dbSet
            .AnyAsync(f =>
                f.UserId == userId &&
                f.RealEstateId == realEstateId);

        return Result<bool>.Success(exists);
    }

    /// <summary>
    /// Criei este método para contar
    /// quantos utilizadores adicionaram
    /// determinado imóvel aos favoritos.
    ///
    /// Utilizo CountAsync para obter
    /// a contagem diretamente na base de dados.
    ///
    /// Quando não existem favoritos,
    /// devolvo Success(0).
    /// </summary>
    public async Task<Result<int>>
        GetCountByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        // Conto as associações ao imóvel.
        int count = await _dbSet
            .CountAsync(f =>
                f.RealEstateId == realEstateId);

        return Result<int>.Success(count);
    }

    /// <summary>
    /// Criei este método para remover
    /// um imóvel dos favoritos de um utilizador.
    ///
    /// Identifico a associação através
    /// de UserId e RealEstateId.
    ///
    /// Quando encontro o favorito,
    /// marco a entidade para remoção física.
    ///
    /// Não executo SaveChangesAsync,
    /// porque a confirmação das alterações
    /// pertence ao Unit of Work.
    ///
    /// Quando não encontro o favorito,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result> RemoveAsync(
        int userId,
        int realEstateId)
    {
        if (userId <= 0 || realEstateId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do utilizador " +
                    "e do imóvel devem ser válidos."
                )
            );
        }

        // Procuro a associação a remover.
        Favorite? favorite = await _dbSet
            .SingleOrDefaultAsync(f =>
                f.UserId == userId &&
                f.RealEstateId == realEstateId);

        if (favorite is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "FAVORITE.NOT_FOUND",
                    "O favorito indicado não foi encontrado."
                )
            );
        }

        // Marco a associação para remoção.
        _dbSet.Remove(favorite);

        // A operação só será persistida no CommitAsync.
        return Result.Success();
    }
}
