using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Result<Category>> GetByNameAsync(
        string categoryName,
        int categoryTypeId,
        int? parentCategoryId);

    Task<Result<IEnumerable<Category>>>
        GetRootCategoriesAsync();

    Task<Result<Category>> GetWithSubCategoriesAsync(
        int categoryId);
}
