using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ICategoryTypeRepository : IGenericRepository<CategoryType>
{
    Task<Result<CategoryType>> GetByNameAsync(
        string name
    );

    Task<Result<bool>> ExistsByNameAsync(
        string name
    );
}
