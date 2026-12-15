using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Define as operações de persistência e consulta
/// do histórico de atribuições das Leads.
///
/// O Domain conhece o contrato, mas não conhece
/// o Entity Framework Core.
/// </summary>
public interface ILeadAssignmentHistoryRepository
    : IGenericRepository<LeadAssignmentHistory>
{
    /// <summary>
    /// Devolve o histórico de atribuições
    /// de uma determinada Lead.
    /// </summary>
    Task<Result<IReadOnlyList<LeadAssignmentHistory>>>
        GetByLeadIdAsync(int leadId);
}
