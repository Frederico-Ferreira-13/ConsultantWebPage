using System.Threading;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.Common.Interfaces;

public interface IQueryHandler<TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
