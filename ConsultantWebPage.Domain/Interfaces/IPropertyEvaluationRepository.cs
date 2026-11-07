using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IPropertyEvaluationRepository : IGenericRepository<PropertyEvaluations>
{
    Task<Result<IEnumerable<PropertyEvaluations>>>
        GetByConsultantIdAsync(int consultantId);

    Task<Result<IEnumerable<PropertyEvaluations>>>
        GetByConsultantIdAndStatusAsync(
            int consultantId,
            PropertyEvaluationStatus status);

    Task<Result<bool>> ExistsPendingByContactAsync(
        int consultantId,
        string clientContact);

    Task<Result<int>> GetPendingCountAsync(
        int consultantId);
}
