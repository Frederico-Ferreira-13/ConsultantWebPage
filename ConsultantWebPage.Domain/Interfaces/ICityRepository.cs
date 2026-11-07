using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ICityRepository : IGenericRepository<City>
{
    Task<Result<City>> GetByNameAndDistrictAsync(
        string cityName,
        string districtName);

    Task<Result<IEnumerable<City>>> GetByDistrictNameAsync(
        string districtName);

    Task<Result<bool>> ExistsByNameAndDistrictAsync(
        string cityName,
        string districtName);
}
