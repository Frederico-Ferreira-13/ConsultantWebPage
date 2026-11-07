using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IUsersRoleRepository : IGenericRepository<UsersRole>
{
    Task<Result<UsersRole>> GetByNameAsync(
        string roleName);

    Task<Result<bool>> IsInUseAsync(
        int roleId);
}
