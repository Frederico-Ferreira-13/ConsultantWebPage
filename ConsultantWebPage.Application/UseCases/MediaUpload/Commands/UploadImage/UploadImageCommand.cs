using System.IO;

namespace ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadImage;

public sealed record UploadImageCommand(
    Stream? Content,
    string? FileName,
    string? ContentType,
    long Length
);
