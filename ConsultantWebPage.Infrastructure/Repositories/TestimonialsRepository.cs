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
/// as operações de persistência dos testemunhos
/// deixados pelos clientes dos consultores.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei ITestimonialsRepository para
/// consultar testemunhos visíveis, recentes
/// e ocultos de cada consultor.
///
/// Utilizo ConsultantId para garantir
/// que não misturo testemunhos de
/// diferentes consultores imobiliários.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class TestimonialsRepository
    : GenericRepository<Testimonials>,
      ITestimonialsRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public TestimonialsRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// todos os testemunhos visíveis
    /// de determinado consultor.
    ///
    /// Utilizo ConsultantId para filtrar
    /// os testemunhos do respetivo website.
    ///
    /// Apenas devolvo testemunhos com
    /// IsVisible igual a true.
    ///
    /// Ordeno os resultados pelos mais recentes.
    ///
    /// Utilizo AsNoTracking porque esta consulta
    /// é destinada à apresentação pública.
    ///
    /// Quando não existem testemunhos visíveis,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Testimonials>>>
        GetVisibleByConsultantIdAsync(int consultantId)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Result<IEnumerable<Testimonials>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        // Obtenho apenas os testemunhos
        // visíveis do consultor indicado.
        List<Testimonials> testimonials = await _dbSet
            .AsNoTracking()
            .Where(t =>
                t.ConsultantId == consultantId &&
                t.IsVisible)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return Result<IEnumerable<Testimonials>>.Success(
            testimonials);
    }

    /// <summary>
    /// Criei este método para obter
    /// os testemunhos visíveis mais recentes
    /// de determinado consultor.
    ///
    /// Utilizo esta consulta para apresentar
    /// um número limitado de testemunhos
    /// na página inicial do website.
    ///
    /// Apenas considero testemunhos visíveis
    /// associados ao consultor indicado.
    ///
    /// Ordeno os resultados pela data de criação
    /// e limito a quantidade através de count.
    ///
    /// Quando não existem resultados,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Testimonials>>>
        GetLatestVisibleByConsultantIdAsync(
            int consultantId,
            int count)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Result<IEnumerable<Testimonials>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        // Valido a quantidade pretendida.
        if (count <= 0)
        {
            return Result<IEnumerable<Testimonials>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A quantidade de testemunhos deve " +
                    "ser superior a zero."
                )
            );
        }

        // Obtenho os testemunhos públicos
        // mais recentes do consultor.
        List<Testimonials> testimonials = await _dbSet
            .AsNoTracking()
            .Where(t =>
                t.ConsultantId == consultantId &&
                t.IsVisible)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Take(count)
            .ToListAsync();

        return Result<IEnumerable<Testimonials>>.Success(
            testimonials);
    }

    /// <summary>
    /// Criei este método para obter
    /// os testemunhos que não estão visíveis
    /// no website de determinado consultor.
    ///
    /// Utilizo ConsultantId para limitar
    /// os resultados ao consultor indicado.
    ///
    /// Apenas considero testemunhos com
    /// IsVisible igual a false.
    ///
    /// Estes testemunhos podem estar
    /// a aguardar aprovação ou ter sido
    /// ocultados posteriormente.
    ///
    /// Utilizo AsNoTracking porque esta
    /// operação é destinada à consulta.
    ///
    /// A Application deverá verificar
    /// a autorização do utilizador antes
    /// de disponibilizar estes dados.
    ///
    /// Quando não existem testemunhos ocultos,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Testimonials>>>
        GetNotVisibleByConsultantIdAsync(int consultantId)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Result<IEnumerable<Testimonials>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."
                )
            );
        }

        // Obtenho os testemunhos não visíveis
        // pertencentes ao consultor indicado.
        List<Testimonials> testimonials = await _dbSet
            .AsNoTracking()
            .Where(t =>
                t.ConsultantId == consultantId &&
                !t.IsVisible)
            .OrderBy(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToListAsync();

        return Result<IEnumerable<Testimonials>>.Success(
            testimonials);
    }
}
