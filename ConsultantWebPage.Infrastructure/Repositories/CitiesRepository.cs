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
/// as operações de persistência das cidades.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de consulta,
/// criação, atualização e remoção.
///
/// Implementei ICityRepository para disponibilizar
/// consultas específicas por nome da cidade
/// e pelo respetivo distrito.
///
/// As cidades pertencem a um catálogo global
/// e podem ser utilizadas na localização
/// dos imóveis dos diferentes consultores.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class CitiesRepository
    : GenericRepository<City>, ICityRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public CitiesRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para procurar
    /// uma cidade através do nome e distrito.
    ///
    /// Utilizo os dois valores para distinguir
    /// localidades com nomes iguais
    /// em distritos diferentes.
    ///
    /// Removo espaços exteriores antes da pesquisa
    /// e utilizo AsNoTracking por ser
    /// uma operação de leitura.
    ///
    /// Quando a cidade não existe,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<City>> GetByNameAndDistrictAsync(
        string cityName,
        string districtName)
    {
        // Normalizo os valores recebidos.
        string normalizedCity =
            cityName?.Trim() ?? string.Empty;

        string normalizedDistrict =
            districtName?.Trim() ?? string.Empty;

        // Valido o nome da cidade.
        if (string.IsNullOrWhiteSpace(normalizedCity))
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome da cidade é obrigatório."
                )
            );
        }

        // Valido o nome do distrito.
        if (string.IsNullOrWhiteSpace(normalizedDistrict))
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do distrito é obrigatório."
                )
            );
        }

        // Respeito os limites definidos na entidade City.
        if (normalizedCity.Length > 100 ||
            normalizedDistrict.Length > 100)
        {
            return Result<City>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome da cidade e do distrito " +
                    "não pode exceder 100 caracteres."
                )
            );
        }

        // Procuro a cidade pelo nome e distrito.
        City? city = await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.CityName == normalizedCity &&
                c.DistrictName == normalizedDistrict);

        // Verifico se encontrei a cidade.
        if (city is null)
        {
            return Result<City>.Failure(
                Error.NotFound(
                    "CITY.NOT_FOUND",
                    $"A cidade '{normalizedCity}' " +
                    $"do distrito de '{normalizedDistrict}' " +
                    "não foi encontrada."
                )
            );
        }

        return Result<City>.Success(city);
    }

    /// <summary>
    /// Criei este método para obter
    /// as cidades de determinado distrito.
    ///
    /// Utilizo DistrictName para filtrar
    /// os registos diretamente na base de dados.
    ///
    /// Ordeno as cidades pelo nome
    /// para facilitar a apresentação
    /// em listas e formulários.
    ///
    /// Utilizo AsNoTracking porque
    /// não pretendo modificar as entidades.
    ///
    /// Quando não existem cidades no distrito,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<City>>>
        GetByDistrictNameAsync(string districtName)
    {
        // Normalizo o nome do distrito.
        string normalizedDistrict =
            districtName?.Trim() ?? string.Empty;

        // Valido o nome recebido.
        if (string.IsNullOrWhiteSpace(normalizedDistrict))
        {
            return Result<IEnumerable<City>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do distrito é obrigatório."
                )
            );
        }

        if (normalizedDistrict.Length > 100)
        {
            return Result<IEnumerable<City>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do distrito não pode " +
                    "exceder 100 caracteres."
                )
            );
        }

        // Obtenho as cidades pertencentes ao distrito.
        List<City> cities = await _dbSet
            .AsNoTracking()
            .Where(c =>
                c.DistrictName == normalizedDistrict)
            .OrderBy(c => c.CityName)
            .ToListAsync();

        // Devolvo a coleção,
        // mesmo quando não existem resultados.
        return Result<IEnumerable<City>>.Success(cities);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se já existe uma cidade com
    /// determinado nome e distrito.
    ///
    /// Utilizo esta consulta para ajudar
    /// a prevenir a criação de duplicados.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência diretamente na base de dados,
    /// sem carregar a entidade completa.
    ///
    /// Devolvo Success(true) quando existe
    /// e Success(false) quando não existe.
    /// </summary>
    public async Task<Result<bool>>
        ExistsByNameAndDistrictAsync(
            string cityName,
            string districtName)
    {
        // Normalizo os valores recebidos.
        string normalizedCity =
            cityName?.Trim() ?? string.Empty;

        string normalizedDistrict =
            districtName?.Trim() ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedCity) ||
            string.IsNullOrWhiteSpace(normalizedDistrict))
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome da cidade e do distrito " +
                    "são obrigatórios."
                )
            );
        }

        // Valido os limites definidos no Domain.
        if (normalizedCity.Length > 100 ||
            normalizedDistrict.Length > 100)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome da cidade e do distrito " +
                    "não pode exceder 100 caracteres."
                )
            );
        }

        // Verifico a existência da cidade
        // no distrito indicado.
        bool exists = await _dbSet
            .AnyAsync(c =>
                c.CityName == normalizedCity &&
                c.DistrictName == normalizedDistrict);

        return Result<bool>.Success(exists);
    }
}
