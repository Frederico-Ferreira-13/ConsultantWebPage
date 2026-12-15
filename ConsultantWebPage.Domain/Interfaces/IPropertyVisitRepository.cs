using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IPropertyVisitRepository
    : IGenericRepository<PropertyVisit>
{    
    Task<Result<IReadOnlyList<PropertyVisit>>> GetByStatusAsync(
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);


    Task<Result<int>> CountByStatusAsync(
        string status,
        CancellationToken cancellationToken = default);
}
