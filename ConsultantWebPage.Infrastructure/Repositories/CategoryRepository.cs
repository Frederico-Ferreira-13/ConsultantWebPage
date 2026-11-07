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
/// as operações de persistência das categorias.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de consulta,
/// criação, atualização e remoção.
///
/// Implementei ICategoryRepository para disponibilizar
/// consultas específicas das categorias,
/// incluindo a pesquisa por nome,
/// as categorias principais e as subcategorias.
///
/// As categorias pertencem a um catálogo global,
/// pelo que não utilizo filtros por utilizador
/// ou por conta.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class CategoryRepository
    : GenericRepository<Category>, ICategoryRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor
    /// da classe GenericRepository.
    /// </summary>
    public CategoryRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para pesquisar uma categoria
    /// pelo nome, tipo e categoria principal.
    ///
    /// Utilizo estes três elementos para distinguir
    /// categorias com nomes iguais que pertençam
    /// a diferentes tipos ou hierarquias.
    ///
    /// Quando ParentCategoryId é null,
    /// procuro uma categoria principal.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta dos dados.
    ///
    /// Quando não existe uma correspondência,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Category>> GetByNameAsync(
        string categoryName,
        int categoryTypeId,
        int? parentCategoryId)
    {
        // Normalizo o nome recebido,
        // de acordo com a entidade Category.
        string normalizedName =
            categoryName?.Trim() ?? string.Empty;

        // Verifico se o nome foi preenchido.
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            return Result<Category>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome da categoria é obrigatório."
                )
            );
        }

        // Verifico se o tipo de categoria é válido.
        if (categoryTypeId <= 0)
        {
            return Result<Category>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo de categoria é inválido."
                )
            );
        }

        // Valido a categoria principal,
        // quando foi indicada.
        if (parentCategoryId.HasValue &&
            parentCategoryId.Value <= 0)
        {
            return Result<Category>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria principal é inválido."
                )
            );
        }

        // Pesquiso a categoria utilizando
        // o nome, o tipo e a categoria principal.
        Category? category = await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.Name == normalizedName &&
                c.CategoryTypeId == categoryTypeId &&
                c.ParentCategoryId == parentCategoryId);

        // Verifico se encontrei a categoria.
        if (category is null)
        {
            return Result<Category>.Failure(
                Error.NotFound(
                    "CATEGORY.NOT_FOUND",
                    "Categoria não encontrada."
                )
            );
        }

        return Result<Category>.Success(category);
    }

    /// <summary>
    /// Criei este método para obter
    /// todas as categorias principais.
    ///
    /// Considero categorias principais aquelas
    /// que não possuem ParentCategoryId.
    ///
    /// Incluo o respetivo CategoryType
    /// para disponibilizar o tipo associado.
    ///
    /// Ordeno os resultados pelo nome
    /// e utilizo AsNoTracking porque
    /// esta operação é apenas de leitura.
    ///
    /// Quando não existem categorias principais,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Category>>>
        GetRootCategoriesAsync()
    {
        List<Category> categories = await _dbSet
            .AsNoTracking()
            .Where(c => c.ParentCategoryId == null)
            .Include(c => c.CategoryType)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return Result<IEnumerable<Category>>.Success(
            categories);
    }

    /// <summary>
    /// Criei este método para obter
    /// uma categoria e as suas subcategorias diretas.
    ///
    /// Utilizo Id para localizar a categoria,
    /// respeitando a identidade herdada de Entity.
    ///
    /// Incluo a coleção SubCategories
    /// e o respetivo CategoryType.
    ///
    /// Este método carrega apenas um nível
    /// de subcategorias, não toda a hierarquia.
    ///
    /// Utilizo AsNoTracking porque esta consulta
    /// é destinada à apresentação dos dados.
    ///
    /// Quando a categoria não existe,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Category>>
        GetWithSubCategoriesAsync(int categoryId)
    {
        // Valido o identificador da categoria.
        if (categoryId <= 0)
        {
            return Result<Category>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria é inválido."
                )
            );
        }

        // Obtenho a categoria com as respetivas
        // subcategorias e o tipo de categoria.
        Category? category = await _dbSet
            .AsNoTracking()
            .Include(c => c.SubCategories)
            .Include(c => c.CategoryType)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        // Verifico se a categoria existe.
        if (category is null)
        {
            return Result<Category>.Failure(
                Error.NotFound(
                    "CATEGORY.NOT_FOUND",
                    $"Categoria com ID {categoryId} não encontrada."
                )
            );
        }

        return Result<Category>.Success(category);
    }
}
