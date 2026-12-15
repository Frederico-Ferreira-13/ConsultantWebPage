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
/// Implementa a persistência do histórico
/// de atribuições através do EF Core.
/// </summary>
public sealed class LeadAssignmentHistoryRepository
    : GenericRepository<LeadAssignmentHistory>,
      ILeadAssignmentHistoryRepository
{
    private readonly ApplicationDbContext _context;

    public LeadAssignmentHistoryRepository(
        ApplicationDbContext context)
        : base(context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Consulta os movimentos de uma Lead,
    /// ordenados cronologicamente.
    ///
    /// AsNoTracking evita o acompanhamento
    /// de entidades que apenas serão consultadas.
    /// </summary>
    public async Task<
        Result<IReadOnlyList<LeadAssignmentHistory>>>
        GetByLeadIdAsync(int leadId)
    {
        if (leadId <= 0)
        {
            return Result<
                IReadOnlyList<LeadAssignmentHistory>>
                .Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O identificador da lead é inválido."
                    )
                );
        }

        IReadOnlyList<LeadAssignmentHistory> history =
            await _context.LeadAssignmentHistories
                .AsNoTracking()
                .Where(h => h.LeadId == leadId)
                .OrderBy(h => h.AssignedAtUtc)
                .ThenBy(h => h.Id)
                .ToListAsync();

        return Result<
            IReadOnlyList<LeadAssignmentHistory>>
            .Success(history);
    }
}
