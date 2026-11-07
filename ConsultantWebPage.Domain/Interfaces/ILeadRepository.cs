using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ILeadRepository : IGenericRepository<Lead>
{
    Task<Result<IEnumerable<Lead>>> GetByConsultantIdAsync(
        int consultantId);

    Task<Result<IEnumerable<Lead>>> GetByRealEstateIdAsync(
        int realEstateId);

    Task<Result<int>> GetCountByRealEstateIdAsync(
        int realEstateId);

    Task<Result<IEnumerable<Lead>>>
        GetByConsultantIdAndStatusAsync(
            int consultantId,
            LeadStatus status);

    Task<Result<bool>> HasRecentByEmailAsync(
        string email,
        int? realEstateId,
        DateTime sinceUtc);

    Task<Result<bool>> ExistsByEmailAndRealEstateAsync(
        string email,
        int? realEstateId);
}
