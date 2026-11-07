using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Task<Result<int>> GetCurrentUserIdAsync();
}
