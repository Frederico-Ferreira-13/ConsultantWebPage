using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IRealEstateRepository : IGenericRepository<RealEstate>
{
     Task<Result<PagedResult<RealEstate>>> SearchAsync(
        int consultantId,
        string? searchTerm,
        int? cityId,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int? rooms,
        int page,
        int pageSize);

    Task<Result<IEnumerable<RealEstate>>> GetFeaturedAsync(
        int consultantId,
        int count);
}
