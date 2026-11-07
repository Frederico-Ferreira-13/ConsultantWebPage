using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadImage;
using ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadVideo;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para permitir o upload
/// de imagens e vídeos na plataforma imobiliária.
///
/// Utilizo Commands para delegar o processamento
/// dos ficheiros à camada Application.
///
/// A Infrastructure é responsável pelo envio
/// dos ficheiros para o serviço de armazenamento.
///
/// Exijo autenticação para todas as operações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MediaUploadController : ControllerBase
{
    private readonly ICommandHandler<
        UploadImageCommand,
        Result<string>> _uploadImage;

    private readonly ICommandHandler<
        UploadVideoCommand,
        Result<string>> _uploadVideo;

    private const long MaxImageSizeBytes = 10 * 1024 * 1024;
    private const long MaxVideoSizeBytes = 100 * 1024 * 1024;

    public MediaUploadController(
        ICommandHandler<UploadImageCommand, Result<string>> uploadImage,
        ICommandHandler<UploadVideoCommand, Result<string>> uploadVideo)
    {
        _uploadImage = uploadImage
            ?? throw new ArgumentNullException(nameof(uploadImage));

        _uploadVideo = uploadVideo
            ?? throw new ArgumentNullException(nameof(uploadVideo));
    }

    /// <summary>
    /// Recebe uma imagem através de multipart/form-data.
    ///
    /// A API valida a existência do ficheiro.
    /// O CommandHandler executa as restantes
    /// validações e solicita o armazenamento.
    /// </summary>
    [HttpPost("image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxImageSizeBytes)]
    public async Task<IActionResult> UploadImage(
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(
                "Nenhum ficheiro de imagem foi enviado.");
        }

        if (file.Length > MaxImageSizeBytes)
        {
            return BadRequest(
                "A imagem excede o tamanho máximo de 10 MB.");
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadImageCommand(
            stream,
            file.FileName,
            file.ContentType,
            file.Length);

        var result = await _uploadImage.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            url = result.Value
        });
    }

    /// <summary>
    /// Recebe um vídeo através de multipart/form-data.
    ///
    /// A API valida a existência do ficheiro.
    /// O CommandHandler executa as restantes
    /// validações e solicita o armazenamento.
    /// </summary>
    [HttpPost("video")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxVideoSizeBytes)]
    public async Task<IActionResult> UploadVideo(
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(
                "Nenhum ficheiro de vídeo foi enviado.");
        }

        if (file.Length > MaxVideoSizeBytes)
        {
            return BadRequest(
                "O vídeo excede o tamanho máximo de 100 MB.");
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadVideoCommand(
            stream,
            file.FileName,
            file.ContentType,
            file.Length);

        var result = await _uploadVideo.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            url = result.Value
        });
    }
}
