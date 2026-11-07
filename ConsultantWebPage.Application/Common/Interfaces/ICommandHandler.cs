using System.Threading;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.Common.Interfaces;

public interface ICommandHandler<TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
