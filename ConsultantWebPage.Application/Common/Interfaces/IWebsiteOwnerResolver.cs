using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.Common.Interfaces;

/// <summary>
/// Identifica e valida o proprietário
/// principal do website.
/// </summary>
public interface IWebsiteOwnerResolver
{
    Task<Result<int>> ResolveOwnerUserIdAsync(
        CancellationToken cancellationToken = default);
}
