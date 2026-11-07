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
/// as operações de persistência dos pedidos
/// de avaliação imobiliária.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IPropertyEvaluationRepository
/// para consultar avaliações por consultor,
/// filtrar pelo estado e verificar pedidos pendentes.
///
/// Utilizo StatusValue nas consultas porque
/// é a propriedade persistida na base de dados.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class PropertyEvaluationRepository
    : GenericRepository<PropertyEvaluations>,
      IPropertyEvaluationRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public PropertyEvaluationRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// todas as avaliações de um consultor.
    ///
    /// Utilizo ConsultantId para garantir
    /// que a consulta devolve apenas pedidos
    /// associados ao consultor indicado.
    ///
    /// Ordeno os pedidos pelos mais recentes.
    ///
    /// Utilizo AsNoTracking porque
    /// esta operação é destinada à leitura.
    ///
    /// Quando não existem avaliações,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<PropertyEvaluations>>>
        GetByConsultantIdAsync(int consultantId)
    {
        if (consultantId <= 0)
        {
            return Result<IEnumerable<PropertyEvaluations>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        List<PropertyEvaluations> evaluations = await _dbSet
            .AsNoTracking()
            .Where(e => e.ConsultantId == consultantId)
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.Id)
            .ToListAsync();

        return Result<IEnumerable<PropertyEvaluations>>.Success(
            evaluations);
    }

    /// <summary>
    /// Criei este método para obter
    /// as avaliações de um consultor
    /// que se encontram num determinado estado.
    ///
    /// Recebo um PropertyEvaluationStatus
    /// para utilizar os estados definidos
    /// no Domain.
    ///
    /// Utilizo StatusValue na consulta
    /// porque é o campo persistido pelo EF Core.
    ///
    /// Filtro também por ConsultantId
    /// para não misturar pedidos
    /// de diferentes consultores.
    ///
    /// Quando não existem correspondências,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<PropertyEvaluations>>>
        GetByConsultantIdAndStatusAsync(
            int consultantId,
            PropertyEvaluationStatus status)
    {
        if (consultantId <= 0)
        {
            return Result<IEnumerable<PropertyEvaluations>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        if (status is null)
        {
            return Result<IEnumerable<PropertyEvaluations>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O estado da avaliação é inválido."
                )
            );
        }

        string statusValue = status.Value;

        List<PropertyEvaluations> evaluations = await _dbSet
            .AsNoTracking()
            .Where(e =>
                e.ConsultantId == consultantId &&
                e.StatusValue == statusValue)
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.Id)
            .ToListAsync();

        return Result<IEnumerable<PropertyEvaluations>>.Success(
            evaluations);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se determinado consultor já possui
    /// um pedido de avaliação pendente
    /// para o contacto indicado.
    ///
    /// Utilizo ConsultantId para limitar
    /// a verificação ao consultor responsável.
    ///
    /// Considero apenas as avaliações
    /// com o estado Pending.
    ///
    /// Normalizo os espaços exteriores
    /// do contacto recebido.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência sem carregar a entidade.
    ///
    /// Devolvo Success(true) quando existe
    /// pelo menos um pedido pendente.
    /// </summary>
    public async Task<Result<bool>>
        ExistsPendingByContactAsync(
            int consultantId,
            string clientContact)
    {
        if (consultantId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        string normalizedContact =
            clientContact?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedContact))
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O contacto do cliente é obrigatório."
                )
            );
        }

        if (normalizedContact.Length > 255)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O contacto do cliente não pode " +
                    "exceder 255 caracteres."
                )
            );
        }

        string pendingStatus =
            PropertyEvaluationStatus.Pending.Value;

        bool exists = await _dbSet
            .AnyAsync(e =>
                e.ConsultantId == consultantId &&
                e.ClientContact == normalizedContact &&
                e.StatusValue == pendingStatus);

        return Result<bool>.Success(exists);
    }

    /// <summary>
    /// Criei este método para contar
    /// os pedidos de avaliação pendentes
    /// de determinado consultor.
    ///
    /// Utilizo ConsultantId para garantir
    /// que a contagem pertence ao consultor.
    ///
    /// Considero apenas as avaliações
    /// com o estado Pending.
    ///
    /// Utilizo CountAsync para executar
    /// a contagem diretamente na base de dados.
    ///
    /// Quando não existem avaliações pendentes,
    /// devolvo Success(0).
    /// </summary>
    public async Task<Result<int>>
        GetPendingCountAsync(int consultantId)
    {
        if (consultantId <= 0)
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        string pendingStatus =
            PropertyEvaluationStatus.Pending.Value;

        int count = await _dbSet
            .CountAsync(e =>
                e.ConsultantId == consultantId &&
                e.StatusValue == pendingStatus);

        return Result<int>.Success(count);
    }
}
