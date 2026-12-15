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
/// as operações de persistência dos imóveis.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IRealEstateRepository para permitir
/// pesquisar imóveis através de diferentes filtros
/// e consultar os imóveis em destaque.
///
/// Nas consultas públicas, considero apenas
/// os imóveis disponíveis do consultor indicado.
///
/// Utilizo PagedResult para devolver os resultados
/// da pesquisa com informações de paginação.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class RealEstateRepository
    : GenericRepository<RealEstate>, IRealEstateRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor da classe base.
    /// </summary>
    public RealEstateRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para pesquisar imóveis
    /// pertencentes a determinado consultor.
    ///
    /// Permito filtrar os imóveis pelo título,
    /// cidade, categoria, preço e tipologia.
    ///
    /// Aplico os filtros apenas quando
    /// os respetivos parâmetros são fornecidos.
    ///
    /// Apenas devolvo imóveis disponíveis.
    ///
    /// Considero também o estado histórico
    /// "Disponível" para manter compatibilidade
    /// com os dados existentes.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta pública.
    ///
    /// Ordeno os resultados antes de aplicar
    /// a paginação para garantir uma ordem estável.
    ///
    /// Devolvo PagedResult com os imóveis da página
    /// e o número total de resultados encontrados.
    /// </summary>
    public async Task<Result<PagedResult<RealEstate>>>
        SearchAsync(
            int consultantId,
            string? searchTerm,
            int? cityId,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            int? rooms,
            int page,
            int pageSize)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        // Valido os parâmetros da paginação.
        if (page <= 0 || pageSize <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A página e o tamanho da página " +
                "devem ser superiores a zero."
            );
        }

        // Evito ultrapassar o limite de inteiros
        // suportado pelo Skip do EF Core.
        long skip = ((long)page - 1) * pageSize;

        if (skip > int.MaxValue)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A página solicitada excede " +
                "o intervalo suportado."
            );
        }

        // Valido a cidade, quando indicada.
        if (cityId.HasValue && cityId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da cidade é inválido."
            );
        }

        // Valido a categoria, quando indicada.
        if (categoryId.HasValue && categoryId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da categoria é inválido."
            );
        }

        // Valido os preços indicados.
        if (minPrice.HasValue && minPrice.Value < 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O preço mínimo não pode ser negativo."
            );
        }

        if (maxPrice.HasValue && maxPrice.Value < 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O preço máximo não pode ser negativo."
            );
        }

        // Não permito um preço mínimo
        // superior ao preço máximo.
        if (minPrice.HasValue &&
            maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O preço mínimo não pode ser " +
                "superior ao preço máximo."
            );
        }

        // Aceito T0 como uma tipologia válida.
        if (rooms.HasValue && rooms.Value < 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A tipologia não pode ser negativa."
            );
        }

        // Preparo a consulta base.
        // Considero apenas os imóveis
        // disponíveis do consultor indicado.
        IQueryable<RealEstate> query = _dbSet
            .AsNoTracking()
            .Where(re =>
                re.ConsultantId == consultantId &&
                (
                    re.Status == "Available" ||
                    re.Status == "Disponível"
                ));

        // ==========================================
        // Filtro pelo título
        // ==========================================

        string normalizedSearchTerm =
            searchTerm?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(normalizedSearchTerm))
        {
            query = query.Where(re =>
                re.Title.Contains(normalizedSearchTerm));
        }

        // ==========================================
        // Filtro pela cidade
        // ==========================================

        if (cityId.HasValue)
        {
            int selectedCityId = cityId.Value;

            query = query.Where(re =>
                re.CityId == selectedCityId);
        }

        // ==========================================
        // Filtro pela categoria
        // ==========================================

        if (categoryId.HasValue)
        {
            int selectedCategoryId = categoryId.Value;

            query = query.Where(re =>
                re.RealEstateCategories.Any(rec =>
                    rec.CategoriesId == selectedCategoryId));
        }

        // ==========================================
        // Filtro pelo preço mínimo
        // ==========================================

        if (minPrice.HasValue)
        {
            decimal selectedMinPrice = minPrice.Value;

            query = query.Where(re =>
                re.Price.Amount >= selectedMinPrice);
        }

        // ==========================================
        // Filtro pelo preço máximo
        // ==========================================

        if (maxPrice.HasValue)
        {
            decimal selectedMaxPrice = maxPrice.Value;

            query = query.Where(re =>
                re.Price.Amount <= selectedMaxPrice);
        }

        // ==========================================
        // Filtro pela tipologia
        // ==========================================

        if (rooms.HasValue)
        {
            // Na estrutura atual, as tipologias
            // estão representadas por categorias
            // com nomes como T0, T1, T2 e T3.
            string typologyName = $"T{rooms.Value}";

            query = query.Where(re =>
                re.RealEstateCategories.Any(rec =>
                    rec.Category != null &&
                    rec.Category.Name == typologyName));
        }

        // ==========================================
        // Total de imóveis encontrados
        // ==========================================

        // Conto todos os resultados
        // antes de aplicar a paginação.
        int totalCount = await query.CountAsync();

        // ==========================================
        // Paginação
        // ==========================================

        // Ordeno primeiro pelos imóveis
        // mais recentes e utilizo Id
        // para desempatar datas iguais.
        List<RealEstate> items = await query
            .OrderByDescending(re => re.CreatedAt)
            .ThenByDescending(re => re.Id)
            .Skip((int)skip)
            .Take(pageSize)
            .ToListAsync();

        // Crio o resultado paginado
        // através da classe definida no Domain.
        var pagedResult = new PagedResult<RealEstate>(
            items,
            totalCount,
            page,
            pageSize
        );

        return Result<PagedResult<RealEstate>>.Success(
            pagedResult);
    }

    /// <summary>
    /// Pesquisa imóveis para a área de gestão.
    ///
    /// Ao contrário de SearchAsync, este método
    /// não exclui automaticamente imóveis inativos.
    ///
    /// O estado é opcional:
    /// - null: todos os estados;
    /// - Available: imóveis disponíveis;
    /// - Inactive: imóveis inativos.
    ///
    /// Nesta primeira implementação, a pesquisa
    /// continua limitada ao consultantId recebido.
    ///
    /// A autorização para consultar esses imóveis
    /// deve ser validada na camada Application.
    /// </summary>
    public async Task<Result<PagedResult<RealEstate>>>
        SearchForManagementAsync(
            int consultantId,
            string? searchTerm,
            int? cityId,
            string? status,
            int page,
            int pageSize)
    {
        // ==========================================
        // 1. VALIDAR CONSULTOR
        // ==========================================

        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido.");
        }

        // ==========================================
        // 2. VALIDAR PAGINAÇÃO
        // ==========================================

        if (page <= 0 || pageSize <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A página e o tamanho da página devem ser superiores a zero.");
        }

        long skip = ((long)page - 1) * pageSize;

        if (skip > int.MaxValue)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A página solicitada excede o intervalo suportado.");
        }

        // ==========================================
        // 3. VALIDAR CIDADE
        // ==========================================

        if (cityId.HasValue && cityId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da cidade é inválido.");
        }

        // ==========================================
        // 4. VALIDAR ESTADO
        // ==========================================

        string? normalizedStatus =
            string.IsNullOrWhiteSpace(status)
                ? null
                : status.Trim();

        if (normalizedStatus is not null &&
            !normalizedStatus.Equals(
                "Available",
                StringComparison.OrdinalIgnoreCase) &&
            !normalizedStatus.Equals(
                "Inactive",
                StringComparison.OrdinalIgnoreCase) &&
            !normalizedStatus.Equals(
                "Disponível",
                StringComparison.OrdinalIgnoreCase))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado indicado é inválido.");
        }

        // ==========================================
        // 5. CONSTRUIR CONSULTA ADMINISTRATIVA
        // ==========================================

        IQueryable<RealEstate> query = _dbSet
            .AsNoTracking()
            .Where(re =>
                re.ConsultantId == consultantId);

        // ==========================================
        // 6. FILTRAR POR TÍTULO
        // ==========================================

        string normalizedSearchTerm =
            searchTerm?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(normalizedSearchTerm))
        {
            query = query.Where(re =>
                re.Title.Contains(normalizedSearchTerm));
        }

        // ==========================================
        // 7. FILTRAR POR CIDADE
        // ==========================================

        if (cityId.HasValue)
        {
            int selectedCityId = cityId.Value;

            query = query.Where(re =>
                re.CityId == selectedCityId);
        }

        // ==========================================
        // 8. FILTRAR POR ESTADO
        // ==========================================

        if (normalizedStatus is not null)
        {
            if (normalizedStatus.Equals(
                "Available",
                StringComparison.OrdinalIgnoreCase) ||
                normalizedStatus.Equals(
                    "Disponível",
                    StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(re =>
                    re.Status == "Available" ||
                    re.Status == "Disponível");
            }
            else
            {
                query = query.Where(re =>
                    re.Status == "Inactive");
            }
        }

        // ==========================================
        // 9. TOTAL DE RESULTADOS
        // ==========================================

        int totalCount = await query.CountAsync();

        // ==========================================
        // 10. ORDENAÇÃO E PAGINAÇÃO
        // ==========================================

        List<RealEstate> items = await query
            .OrderByDescending(re => re.CreatedAt)
            .ThenByDescending(re => re.Id)
            .Skip((int)skip)
            .Take(pageSize)
            .ToListAsync();

        // ==========================================
        // 11. DEVOLVER RESULTADO
        // ==========================================

        var pagedResult = new PagedResult<RealEstate>(
            items,
            totalCount,
            page,
            pageSize);

        return Result<PagedResult<RealEstate>>.Success(
            pagedResult);
    }

    /// <summary>
    /// Criei este método para obter
    /// os imóveis em destaque de um consultor.
    ///
    /// Utilizo ConsultantId para garantir
    /// que apenas os imóveis do consultor
    /// indicado são apresentados.
    ///
    /// Apenas considero imóveis marcados
    /// como IsFeatured e que estejam disponíveis.
    ///
    /// Ordeno os imóveis pelos mais recentes
    /// e limito a quantidade através de count.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta pública.
    ///
    /// Quando não existem imóveis em destaque,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<RealEstate>>>
        GetFeaturedAsync(
            int consultantId,
            int count)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Result<IEnumerable<RealEstate>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        // Valido a quantidade pretendida.
        if (count <= 0)
        {
            return Result<IEnumerable<RealEstate>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A quantidade de imóveis deve " +
                    "ser superior a zero."
                )
            );
        }

        // Obtenho apenas os imóveis
        // disponíveis e destacados do consultor.
        List<RealEstate> featuredRealEstates =
            await _dbSet
                .AsNoTracking()
                .Where(re =>
                    re.ConsultantId == consultantId &&
                    re.IsFeatured &&
                    (
                        re.Status == "Available" ||
                        re.Status == "Disponível"
                    ))
                .OrderByDescending(re => re.CreatedAt)
                .ThenByDescending(re => re.Id)
                .Take(count)
                .ToListAsync();

        return Result<IEnumerable<RealEstate>>.Success(
            featuredRealEstates);
    }
}
