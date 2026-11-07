using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IUserSettingRepository : IGenericRepository<UserSettings>
{
    Task<Result<UserSettings>> GetByUserIdAsync(
        int userId);
}
