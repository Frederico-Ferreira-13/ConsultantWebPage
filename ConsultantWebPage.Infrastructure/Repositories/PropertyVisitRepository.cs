using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

public sealed class PropertyVisitRepository
    : GenericRepository<PropertyVisit>,
      IPropertyVisitRepository
{
    public PropertyVisitRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Result<IReadOnlyList<PropertyVisit>>>
        GetByStatusAsync(
            string? status,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0 || pageSize > 100)
        {
            return Result<IReadOnlyList<PropertyVisit>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A paginação é inválida."));
        }

        string? normalizedStatus =
            string.IsNullOrWhiteSpace(status)
                ? null
                : status.Trim();

        if (normalizedStatus is not null &&
            normalizedStatus != "Pending" &&
            normalizedStatus != "Confirmed" &&
            normalizedStatus != "Rejected" &&
            normalizedStatus != "Cancelled")
        {
            return Result<IReadOnlyList<PropertyVisit>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O estado da visita é inválido."));
        }

        IQueryable<PropertyVisit> query = _dbSet
            .AsNoTracking();

        if (normalizedStatus is not null)
        {
            query = query.Where(
                visit => visit.Status == normalizedStatus);
        }

        int skip = (page - 1) * pageSize;

        List<PropertyVisit> visits = await query
            .OrderByDescending(visit => visit.CreatedAt)
            .ThenByDescending(visit => visit.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PropertyVisit>>.Success(
            visits);
    }

    // ==============================================
    // 2. CONTAGEM POR ESTADO
    // ==============================================

    public async Task<Result<int>> CountByStatusAsync(
        string status,
        CancellationToken cancellationToken = default)
    {
        string normalizedStatus =
            status?.Trim() ?? string.Empty;

        if (normalizedStatus != "Pending" &&
            normalizedStatus != "Confirmed" &&
            normalizedStatus != "Rejected" &&
            normalizedStatus != "Cancelled")
        {
            return Result<int>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O estado da visita é inválido."));
        }

        int count = await _dbSet
            .AsNoTracking()
            .CountAsync(
                visit => visit.Status == normalizedStatus,
                cancellationToken);

        return Result<int>.Success(count);
    }
}
