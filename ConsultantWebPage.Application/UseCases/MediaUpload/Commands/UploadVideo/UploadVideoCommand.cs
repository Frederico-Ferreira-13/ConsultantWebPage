using System.IO;

namespace ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadVideo;

public sealed record UploadVideoCommand(
    Stream? Content,
    string? FileName,
    string? ContentType,
    long Length
);
