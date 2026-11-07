
using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos tipos de categorias.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de consulta,
/// criação, atualização e remoção.
///
/// Implementei ICategoryTypeRepository para permitir
/// pesquisar tipos de categorias pelo nome
/// e verificar se já existem na base de dados.
///
/// Os tipos de categorias pertencem
/// a um catálogo global da plataforma.
///
/// A confirmação das alterações é realizada
/// através do Unit of Work.
/// </summary>
public class CategoryTypeRepository
    : GenericRepository<CategoryType>, ICategoryTypeRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor da classe base
    /// GenericRepository.
    /// </summary>
    public CategoryTypeRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// um tipo de categoria através do nome.
    ///
    /// Normalizo o valor recebido,
    /// removendo os espaços exteriores.
    ///
    /// Utilizo a propriedade Name da entidade,
    /// que substituiu a antiga TypeName.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta dos dados.
    ///
    /// Quando não encontro o tipo,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<CategoryType>> GetByNameAsync(
        string name)
    {
        // Normalizo o nome recebido.
        string normalizedName =
            name?.Trim() ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            return Result<CategoryType>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do tipo de categoria é obrigatório."
                )
            );
        }

        // Valido o tamanho permitido pela entidade.
        if (normalizedName.Length > 100)
        {
            return Result<CategoryType>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do tipo de categoria não pode exceder 100 caracteres."
                )
            );
        }

        // Procuro o tipo de categoria pelo nome.
        CategoryType? categoryType = await _dbSet
            .AsNoTracking()
            .SingleOrDefaultAsync(
                ct => ct.Name == normalizedName);

        // Verifico se foi encontrado.
        if (categoryType is null)
        {
            return Result<CategoryType>.Failure(
                Error.NotFound(
                    "CATEGORY_TYPE.NOT_FOUND",
                    $"O tipo de categoria '{normalizedName}' não existe."
                )
            );
        }

        return Result<CategoryType>.Success(
            categoryType);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se já existe um tipo de categoria
    /// com determinado nome.
    ///
    /// Utilizo esta consulta para ajudar
    /// a prevenir a criação de duplicados.
    ///
    /// Normalizo o nome recebido antes
    /// de executar a pesquisa.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência diretamente na base de dados,
    /// sem carregar a entidade completa.
    ///
    /// Devolvo true quando existe
    /// e false quando não existe.
    /// </summary>
    public async Task<Result<bool>> ExistsByNameAsync(
        string name)
    {
        // Normalizo o nome recebido.
        string normalizedName =
            name?.Trim() ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do tipo de categoria é obrigatório."
                )
            );
        }

        // Valido o tamanho permitido pela entidade.
        if (normalizedName.Length > 100)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do tipo de categoria não pode exceder 100 caracteres."
                )
            );
        }

        // Verifico se existe um registo
        // com o nome indicado.
        bool exists = await _dbSet
            .AnyAsync(ct => ct.Name == normalizedName);

        return Result<bool>.Success(exists);
    }
}
