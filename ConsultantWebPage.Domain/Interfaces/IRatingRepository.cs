using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IRatingRepository : IGenericRepository<Rating>
{
    Task<Result<Rating>> GetByUserAndRealEstateAsync(
        int userId,
        int realEstateId);

    Task<Result<IEnumerable<Rating>>> GetByRealEstateIdAsync(
        int realEstateId);

    Task<Result<double>> GetAverageByRealEstateIdAsync(
        int realEstateId);

    Task<Result<double>> GetAverageByConsultantIdAsync(
        int consultantId);

    Task<Result<bool>> ExistsAsync(
        int userId,
        int realEstateId);
}
