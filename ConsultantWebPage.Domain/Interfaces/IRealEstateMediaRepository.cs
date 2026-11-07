using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IRealEstateMediaRepository : IGenericRepository<RealEstateMedia>
{
    Task<Result<IEnumerable<RealEstateMedia>>>
        GetByRealEstateIdAsync(int realEstateId);

    Task<Result<RealEstateMedia>>
        GetMainByRealEstateIdAsync(int realEstateId);

    Task<Result> SetMainAsync(
        int realEstateId,
        int mediaId);

    Task<Result<int>> GetCountByRealEstateIdAsync(
        int realEstateId);
}
