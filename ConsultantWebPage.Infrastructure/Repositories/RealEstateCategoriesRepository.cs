using System;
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
/// as operações de persistência das associações
/// entre imóveis e categorias.
///
/// Implementei diretamente IRealEstateCategoryRepository
/// porque esta associação utiliza uma chave composta.
///
/// A chave é formada por RealEstateId e CategoriesId.
///
/// Utilizo ApplicationDbContext para consultar,
/// adicionar e remover as associações.
///
/// Não executo SaveChangesAsync neste repositório,
/// porque a confirmação das alterações pertence
/// ao Unit of Work.
/// </summary>
public class RealEstateCategoriesRepository
    : IRealEstateCategoryRepository
{
    private readonly ApplicationDbContext _context;

    private readonly DbSet<RealEstateCategory> _dbSet;

    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public RealEstateCategoriesRepository(
        ApplicationDbContext context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));

        _dbSet = _context.RealEstateCategories;
    }

    /// <summary>
    /// Criei este método para obter
    /// as categorias associadas a um imóvel.
    ///
    /// Incluo a entidade Category para permitir
    /// consultar os dados de cada categoria.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à leitura dos dados.
    ///
    /// Quando não existem associações,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<RealEstateCategory>>>
        GetByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<IEnumerable<RealEstateCategory>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        List<RealEstateCategory> categories = await _dbSet
            .AsNoTracking()
            .Include(rec => rec.Category)
            .Where(rec => rec.RealEstateId == realEstateId)
            .OrderBy(rec => rec.CategoriesId)
            .ToListAsync();

        return Result<IEnumerable<RealEstateCategory>>.Success(
            categories);
    }

    /// <summary>
    /// Criei este método para obter
    /// os imóveis associados a uma categoria.
    ///
    /// Incluo a entidade RealEstate para permitir
    /// consultar os dados dos imóveis associados.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à leitura dos dados.
    ///
    /// Quando não existem associações,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<RealEstateCategory>>>
        GetByCategoryIdAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            return Result<IEnumerable<RealEstateCategory>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria é inválido."
                )
            );
        }

        List<RealEstateCategory> realEstates = await _dbSet
            .AsNoTracking()
            .Include(rec => rec.RealEstate)
            .Where(rec => rec.CategoriesId == categoryId)
            .OrderBy(rec => rec.RealEstateId)
            .ToListAsync();

        return Result<IEnumerable<RealEstateCategory>>.Success(
            realEstates);
    }

    /// <summary>
    /// Criei este método para obter
    /// uma associação específica entre
    /// determinado imóvel e categoria.
    ///
    /// Utilizo FindAsync com os dois identificadores
    /// que formam a chave primária composta.
    ///
    /// A entidade fica acompanhada pelo EF Core.
    ///
    /// Quando a associação não existe,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<RealEstateCategory>>
        GetByRealEstateIdAndCategoryIdAsync(
            int realEstateId,
            int categoryId)
    {
        if (realEstateId <= 0 || categoryId <= 0)
        {
            return Result<RealEstateCategory>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e da categoria devem ser válidos."
                )
            );
        }

        RealEstateCategory? association = await _dbSet
            .FindAsync(realEstateId, categoryId);

        if (association is null)
        {
            return Result<RealEstateCategory>.Failure(
                Error.NotFound(
                    "REALESTATE_CATEGORY.NOT_FOUND",
                    "A associação entre o imóvel " +
                    "e a categoria não foi encontrada."
                )
            );
        }

        return Result<RealEstateCategory>.Success(
            association);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se um imóvel já pertence a uma categoria.
    ///
    /// Utilizo a combinação RealEstateId
    /// e CategoriesId para identificar
    /// a associação.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência diretamente na base de dados.
    ///
    /// Esta consulta ajuda a evitar duplicados,
    /// mas a garantia de unicidade pertence
    /// à chave primária composta.
    /// </summary>
    public async Task<Result<bool>> ExistsAsync(
        int realEstateId,
        int categoryId)
    {
        if (realEstateId <= 0 || categoryId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e da categoria devem ser válidos."
                )
            );
        }

        bool exists = await _dbSet
            .AnyAsync(rec =>
                rec.RealEstateId == realEstateId &&
                rec.CategoriesId == categoryId);

        return Result<bool>.Success(exists);
    }

    /// <summary>
    /// Criei este método para preparar
    /// a criação de uma associação
    /// entre um imóvel e uma categoria.
    ///
    /// Recebo uma entidade criada através
    /// de RealEstateCategory.Create().
    ///
    /// Utilizo AddAsync para adicionar
    /// a associação ao contexto.
    ///
    /// Não executo SaveChangesAsync,
    /// porque a persistência será confirmada
    /// pelo Unit of Work.
    /// </summary>
    public async Task<Result> AddAsync(
        RealEstateCategory realEstateCategory)
    {
        ArgumentNullException.ThrowIfNull(
            realEstateCategory);

        if (realEstateCategory.RealEstateId <= 0 ||
            realEstateCategory.CategoriesId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A associação possui identificadores inválidos."
                )
            );
        }

        await _dbSet.AddAsync(realEstateCategory);

        return Result.Success();
    }

    /// <summary>
    /// Criei este método para remover
    /// uma associação específica entre
    /// um imóvel e uma categoria.
    ///
    /// Procuro a associação através
    /// dos dois identificadores da chave composta.
    ///
    /// Quando a encontro, marco a entidade
    /// para remoção física.
    ///
    /// Não executo SaveChangesAsync.
    ///
    /// A confirmação pertence ao Unit of Work.
    /// </summary>
    public async Task<Result> RemoveAsync(
        int realEstateId,
        int categoryId)
    {
        if (realEstateId <= 0 || categoryId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do imóvel " +
                    "e da categoria devem ser válidos."
                )
            );
        }

        RealEstateCategory? association = await _dbSet
            .FindAsync(realEstateId, categoryId);

        if (association is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "REALESTATE_CATEGORY.NOT_FOUND",
                    "A associação entre o imóvel " +
                    "e a categoria não foi encontrada."
                )
            );
        }

        _dbSet.Remove(association);

        return Result.Success();
    }

    /// <summary>
    /// Criei este método para remover
    /// todas as associações de categorias
    /// pertencentes a determinado imóvel.
    ///
    /// Utilizo RealEstateId para localizar
    /// as associações existentes.
    ///
    /// Marco as entidades para remoção
    /// através de RemoveRange.
    ///
    /// Quando não existem associações,
    /// devolvo sucesso sem efetuar alterações.
    ///
    /// A confirmação pertence ao Unit of Work.
    /// </summary>
    public async Task<Result>
        RemoveAllByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        List<RealEstateCategory> associations = await _dbSet
            .Where(rec => rec.RealEstateId == realEstateId)
            .ToListAsync();

        if (associations.Count == 0)
        {
            return Result.Success();
        }

        _dbSet.RemoveRange(associations);

        return Result.Success();
    }
}
