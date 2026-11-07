using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência das classificações
/// atribuídas pelos utilizadores aos imóveis.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IRatingRepository para consultar
/// classificações por utilizador e imóvel,
/// verificar se uma classificação já existe
/// e calcular médias de classificações.
///
/// Utilizo o Value Object StarRating
/// definido no Domain.
///
/// A criação e a atualização das classificações
/// são realizadas através dos métodos da entidade.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class RatingsRepository
    : GenericRepository<Rating>, IRatingRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor da classe base.
    /// </summary>
    public RatingsRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// a classificação atribuída
    /// por um utilizador a determinado imóvel.
    ///
    /// Utilizo UserId e RealEstateId para
    /// identificar uma classificação específica.
    ///
    /// Não utilizo AsNoTracking porque
    /// esta consulta também pode ser utilizada
    /// para atualizar uma classificação existente.
    ///
    /// Quando não encontro a classificação,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Rating>>
        GetByUserAndRealEstateAsync(
            int userId,
            int realEstateId)
    {
        if (userId <= 0 || realEstateId <= 0)
        {
            return Result<Rating>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores do utilizador " +
                    "e do imóvel devem ser válidos."
                )
            );
        }

        // Procuro a classificação correspondente.
        Rating? rating = await _dbSet
            .SingleOrDefaultAsync(r =>
                r.UserId == userId &&
                r.RealEstateId == realEstateId);

        if (rating is null)
        {
            return Result<Rating>.Failure(
                Error.NotFound(
                    "RATING.NOT_FOUND",
                    "A classificação do utilizador " +
                    "para o imóvel não foi encontrada."
                )
            );
        }

        return Result<Rating>.Success(rating);
    }

    /// <summary>
    /// Criei este método para obter
    /// todas as classificações de um imóvel.
    ///
    /// Utilizo RealEstateId para filtrar
    /// os resultados.
    ///
    /// Ordeno as classificações pelas mais recentes.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à consulta dos dados.
    ///
    /// Quando não existem classificações,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Rating>>>
        GetByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<IEnumerable<Rating>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        // Obtenho as classificações do imóvel.
        List<Rating> ratings = await _dbSet
            .AsNoTracking()
            .Where(r => r.RealEstateId == realEstateId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        return Result<IEnumerable<Rating>>.Success(
            ratings);
    }

    /// <summary>
    /// Criei este método para calcular
    /// a média das classificações de um imóvel.
    ///
    /// Utilizo o Value Object StarRating
    /// para obter o número de estrelas.
    ///
    /// Como RatingValue é persistido através
    /// de uma conversão do EF Core,
    /// obtenho primeiro os valores convertidos
    /// e calculo a média em memória.
    ///
    /// Quando o imóvel ainda não possui
    /// classificações, devolvo Success(0).
    /// </summary>
    public async Task<Result<double>>
        GetAverageByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Result<double>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        // Obtenho apenas os valores
        // das classificações do imóvel.
        List<StarRating> ratings = await _dbSet
            .AsNoTracking()
            .Where(r => r.RealEstateId == realEstateId)
            .Select(r => r.RatingValue)
            .ToListAsync();

        // Se não existirem classificações,
        // devolvo uma média igual a zero.
        if (ratings.Count == 0)
        {
            return Result<double>.Success(0);
        }

        // Calculo a média dos valores de 1 a 5.
        double average = ratings.Average(r => r.Value);

        return Result<double>.Success(average);
    }

    /// <summary>
    /// Criei este método para calcular
    /// a média das classificações dos imóveis
    /// pertencentes a determinado consultor.
    ///
    /// Utilizo a relação entre Rating
    /// e RealEstate para identificar
    /// o consultor responsável pelo imóvel.
    ///
    /// Considero todas as classificações
    /// dos imóveis desse consultor.
    ///
    /// Não confundo ConsultantId com RealEstateId.
    ///
    /// Quando não existem classificações,
    /// devolvo Success(0).
    /// </summary>
    public async Task<Result<double>>
        GetAverageByConsultantIdAsync(int consultantId)
    {
        if (consultantId <= 0)
        {
            return Result<double>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        // Obtenho as classificações
        // dos imóveis do consultor.
        List<StarRating> ratings = await _dbSet
            .AsNoTracking()
            .Where(r =>
                r.RealEstate != null &&
                r.RealEstate.ConsultantId == consultantId)
            .Select(r => r.RatingValue)
            .ToListAsync();

        if (ratings.Count == 0)
        {
            return Result<double>.Success(0);
        }

        // Calculo a média de todas
        // as classificações recebidas.
        double average = ratings.Average(r => r.Value);

        return Result<double>.Success(average);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se um utilizador já classificou
    /// determinado imóvel.
    ///
    /// Utilizo a combinação de UserId
    /// e RealEstateId para identificar
    /// a associação.
    ///
    /// Utilizo AnyAsync para realizar
    /// a verificação diretamente na base de dados.
    ///
    /// Devolvo Success(true) quando existe
    /// uma classificação e Success(false)
    /// quando não existe.
    ///
    /// Esta consulta ajuda a prevenir duplicados.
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

        // Verifico se o utilizador
        // já classificou o imóvel.
        bool exists = await _dbSet
            .AnyAsync(r =>
                r.UserId == userId &&
                r.RealEstateId == realEstateId);

        return Result<bool>.Success(exists);
    }
}
