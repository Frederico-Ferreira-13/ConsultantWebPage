using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task<Result<IEnumerable<Comment>>>
        GetVisibleByRealEstateIdAsync(
            int realEstateId);

    Task<Result<IEnumerable<Comment>>>
        GetPendingApprovalAsync();

    Task<Result<bool>> ExistsByRealEstateIdAsync(
        int realEstateId);
}
