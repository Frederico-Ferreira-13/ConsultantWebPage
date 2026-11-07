using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IRealEstateTypeRepository : IGenericRepository<RealEstateType>
{
    Task<Result<RealEstateType>> GetByNameAsync(
        string typeName);

    Task<Result<IEnumerable<RealEstateTypeUsage>>>
        GetUsageStatisticsAsync();
}
