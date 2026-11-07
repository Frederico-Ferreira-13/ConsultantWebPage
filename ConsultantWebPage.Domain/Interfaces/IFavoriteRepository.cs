using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IFavoriteRepository : IGenericRepository<Favorite>
{
    Task<Result<IEnumerable<Favorite>>> GetByUserIdAsync(
        int userId);

    Task<Result<Favorite>> GetByUserIdAndRealEstateIdAsync(
        int userId,
        int realEstateId);

    Task<Result<bool>> ExistsAsync(
        int userId,
        int realEstateId);

    Task<Result<int>> GetCountByRealEstateIdAsync(
        int realEstateId);

    Task<Result> RemoveAsync(
        int userId,
        int realEstateId);
}
