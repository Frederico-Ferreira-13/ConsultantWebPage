using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IUsersRepository : IGenericRepository<Users>
{
    Task<Result<Users>> GetByEmailAsync(
        string email);

    Task<Result<Users>> GetByUserNameAsync(
        string userName);

    Task<Result<bool>> ExistsByEmailAsync(
        string email);
}
