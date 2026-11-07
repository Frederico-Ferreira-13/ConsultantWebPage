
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
/// as operações de persistência dos comentários
/// associados aos imóveis.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei ICommentRepository para permitir
/// consultar comentários públicos, identificar
/// comentários pendentes de aprovação e verificar
/// a existência de comentários num imóvel.
///
/// Respeito os estados IsApproved e IsDeleted
/// definidos na entidade Comment.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class CommentsRepository
    : GenericRepository<Comment>, ICommentRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor de GenericRepository.
    /// </summary>
    public CommentsRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// os comentários públicos de um imóvel.
    ///
    /// Utilizo RealEstateId para identificar
    /// o imóvel ao qual pertencem.
    ///
    /// Apenas devolvo comentários aprovados
    /// que não tenham sido eliminados logicamente.
    ///
    /// Ordeno os comentários pela data de criação,
    /// começando pelos mais antigos.
    ///
    /// Utilizo AsNoTracking porque esta consulta
    /// é destinada à apresentação pública.
    ///
    /// Quando não existem comentários visíveis,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Comment>>>
        GetVisibleByRealEstateIdAsync(int realEstateId)
    {
        // Valido o identificador do imóvel.
        if (realEstateId <= 0)
        {
            return Result<IEnumerable<Comment>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        // Obtenho apenas os comentários públicos.
        List<Comment> comments = await _dbSet
            .AsNoTracking()
            .Where(c =>
                c.RealEstateId == realEstateId &&
                c.IsApproved &&
                !c.IsDeleted)
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return Result<IEnumerable<Comment>>.Success(
            comments);
    }

    /// <summary>
    /// Criei este método para obter
    /// os comentários pendentes de aprovação.
    ///
    /// Considero pendentes os comentários
    /// que ainda não foram aprovados
    /// e que não estão eliminados.
    ///
    /// Incluo comentários novos e comentários
    /// editados que aguardam nova aprovação.
    ///
    /// Ordeno os resultados pela última
    /// atualização, começando pelos mais antigos.
    ///
    /// Esta consulta é global à plataforma.
    /// A Application deverá garantir que apenas
    /// utilizadores autorizados podem aceder
    /// à lista completa de moderação.
    ///
    /// Quando não existem comentários pendentes,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Comment>>>
        GetPendingApprovalAsync()
    {
        // Obtenho comentários não aprovados
        // e que não foram eliminados.
        List<Comment> comments = await _dbSet
            .AsNoTracking()
            .Where(c =>
                !c.IsApproved &&
                !c.IsDeleted)
            .OrderBy(c => c.LastUpdatedAt)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return Result<IEnumerable<Comment>>.Success(
            comments);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se determinado imóvel possui comentários.
    ///
    /// Considero todos os comentários
    /// que não foram eliminados logicamente,
    /// incluindo os que aguardam aprovação.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência diretamente na base de dados,
    /// sem carregar os comentários completos.
    ///
    /// Devolvo Success(true) quando existe
    /// pelo menos um comentário não eliminado.
    ///
    /// Devolvo Success(false) quando não existe.
    /// </summary>
    public async Task<Result<bool>>
        ExistsByRealEstateIdAsync(int realEstateId)
    {
        // Valido o identificador do imóvel.
        if (realEstateId <= 0)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."
                )
            );
        }

        // Verifico se existe pelo menos
        // um comentário não eliminado.
        bool exists = await _dbSet
            .AnyAsync(c =>
                c.RealEstateId == realEstateId &&
                !c.IsDeleted);

        return Result<bool>.Success(exists);
    }
}
