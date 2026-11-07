using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IAboutMeRepository : IGenericRepository<AboutMe>
{
    Task<Result<AboutMe>> GetByUserIdAsync(int userId);
    Task<bool> ExistsByUserIdAsync(int userId);
}
