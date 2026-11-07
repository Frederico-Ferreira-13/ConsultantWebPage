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
/// as operações de persistência dos tipos de imóveis.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de consulta,
/// criação, atualização e remoção.
///
/// Implementei IRealEstateTypeRepository
/// para pesquisar tipos de imóveis pelo nome
/// e obter estatísticas da sua utilização.
///
/// Os tipos de imóveis pertencem a um catálogo
/// global da plataforma, partilhado
/// pelos diferentes consultores.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class RealEstateTypeRepository
    : GenericRepository<RealEstateType>,
      IRealEstateTypeRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor
    /// da classe GenericRepository.
    /// </summary>
    public RealEstateTypeRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// um tipo de imóvel através do nome.
    ///
    /// Normalizo o nome recebido
    /// removendo os espaços exteriores.
    ///
    /// Utilizo TypeName para localizar
    /// o tipo de imóvel pretendido.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta dos dados.
    ///
    /// Quando o tipo não existe,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<RealEstateType>>
        GetByNameAsync(string typeName)
    {
        // Normalizo o nome recebido.
        string normalizedName =
            typeName?.Trim() ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            return Result<RealEstateType>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do tipo de imóvel é obrigatório."
                )
            );
        }

        // Respeito o limite definido
        // na entidade RealEstateType.
        if (normalizedName.Length > 100)
        {
            return Result<RealEstateType>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do tipo de imóvel não pode " +
                    "exceder 100 caracteres."
                )
            );
        }

        // Procuro o tipo de imóvel pelo nome.
        RealEstateType? realEstateType = await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(ret =>
                ret.TypeName == normalizedName);

        // Verifico se o tipo foi encontrado.
        if (realEstateType is null)
        {
            return Result<RealEstateType>.Failure(
                Error.NotFound(
                    "REAL_ESTATE_TYPE.NOT_FOUND",
                    $"O tipo de imóvel '{normalizedName}' " +
                    "não foi encontrado."
                )
            );
        }

        return Result<RealEstateType>.Success(
            realEstateType);
    }

    /// <summary>
    /// Criei este método para obter
    /// estatísticas de utilização
    /// dos diferentes tipos de imóveis.
    ///
    /// Utilizo RealEstateTypeUsage para representar
    /// o identificador do tipo, o seu nome
    /// e a quantidade de imóveis associados.
    ///
    /// Inicio a consulta pelos tipos de imóveis,
    /// garantindo que também obtenho os tipos
    /// que ainda não possuem imóveis registados.
    ///
    /// Utilizo Count para contabilizar
    /// os imóveis associados a cada tipo
    /// diretamente na base de dados.
    ///
    /// Nesta fase, as estatísticas são globais
    /// e incluem todos os imóveis registados,
    /// independentemente do seu estado.
    ///
    /// Quando não existem tipos de imóveis,
    /// devolvo uma coleção vazia.
    ///
    /// A Application deverá controlar
    /// o acesso às estatísticas globais.
    /// </summary>
    public async Task<Result<IEnumerable<RealEstateTypeUsage>>>
        GetUsageStatisticsAsync()
    {
        // Obtenho todos os tipos de imóveis
        // e conto os imóveis associados
        // a cada um deles.
        var usageData = await _dbSet
            .AsNoTracking()
            .OrderBy(ret => ret.TypeName)
            .ThenBy(ret => ret.Id)
            .Select(ret => new
            {
                TypeId = ret.Id,
                ret.TypeName,

                Count = _context.RealEstates.Count(
                    re => re.RealEstateTypeId == ret.Id)
            })
            .ToListAsync();

        // Converto os resultados da consulta
        // para o modelo definido no Domain.
        List<RealEstateTypeUsage> statistics = usageData
            .Select(item => new RealEstateTypeUsage(
                item.TypeId,
                item.TypeName,
                item.Count))
            .ToList();

        // Devolvo as estatísticas,
        // incluindo tipos com zero imóveis.
        return Result<IEnumerable<RealEstateTypeUsage>>.Success(
            statistics);
    }
}
