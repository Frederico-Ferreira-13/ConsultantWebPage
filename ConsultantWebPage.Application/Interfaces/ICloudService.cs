using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.interfaces;

public interface ICloudService
{
    Task<string> UploadImageAsync(
        Stream content,
        string fileName,
        CancellationToken cancellationToken = default);

    Task<string> UploadVideoAsync(
        Stream content,
        string fileName,
        CancellationToken cancellationToken = default);
}
