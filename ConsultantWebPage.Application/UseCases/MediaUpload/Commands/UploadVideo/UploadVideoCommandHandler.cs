using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadVideo;

/// <summary>
/// Criei este handler para validar
/// e enviar vídeos para o Cloudinary.
///
/// Utilizo ICloudService para manter
/// os detalhes do fornecedor externo
/// na camada Infrastructure.
///
/// Valido o ficheiro antes do upload,
/// aplicando um limite máximo de 100 MB.
///
/// Devolvo Result<string> com o endereço
/// do vídeo armazenado.
/// </summary>
public sealed class UploadVideoCommandHandler
    : ICommandHandler<UploadVideoCommand, Result<string>>
{
    // Defini um limite de 100 MB para vídeos.
    private const long MaxSizeBytes = 100 * 1024 * 1024;

    private readonly ICloudService _cloudService;

    /// <summary>
    /// Criei este construtor para receber
    /// o serviço responsável pelo upload.
    /// </summary>
    public UploadVideoCommandHandler(ICloudService cloudService)
    {
        _cloudService = cloudService
            ?? throw new ArgumentNullException(
                nameof(cloudService));
    }

    /// <summary>
    /// Defini este método para validar
    /// e enviar um vídeo para armazenamento.
///
/// Permito ficheiros MP4, WebM e MOV.
///
/// Devolvo o URL do vídeo quando
/// a operação termina com sucesso.
/// </summary>
    public async Task<Result<string>> HandleAsync(
        UploadVideoCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Confirmo que recebi conteúdo.
        if (command.Content is null ||
            command.Length <= 0 ||
            !command.Content.CanRead)
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "Nenhum ficheiro de vídeo válido foi enviado."));
        }

        // Valido o tamanho máximo permitido.
        if (command.Length > MaxSizeBytes)
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O vídeo excede o tamanho máximo de 100 MB."));
        }

        // Valido a existência de um nome.
        if (string.IsNullOrWhiteSpace(command.FileName))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do ficheiro é obrigatório."));
        }

        string fileName = Path.GetFileName(
            command.FileName.Replace('\\', '/'));

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do ficheiro é inválido."));
        }

        // Confirmo que o tipo e a extensão
        // correspondem a formatos suportados.
        if (!IsSupportedVideo(fileName, command.ContentType))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Tipo de vídeo não suportado. " +
                    "Formatos aceites: MP4, WebM e MOV."));
        }

        // Delego o upload ao serviço da Infrastructure.
        string url = await _cloudService.UploadVideoAsync(
            command.Content,
            fileName,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(url))
        {
            return Result<string>.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    "Não foi possível concluir o upload do vídeo."));
        }

        return Result<string>.Success(url);
    }

    /// <summary>
    /// Criei este método auxiliar para validar
    /// as combinações de tipo MIME e extensão
    /// permitidas para vídeos.
    /// </summary>
    private static bool IsSupportedVideo(
        string fileName,
        string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        string extension = Path.GetExtension(fileName)
            .ToLowerInvariant();

        string mimeType = contentType.Trim()
            .ToLowerInvariant();

        return (mimeType, extension) switch
        {
            ("video/mp4", ".mp4") => true,
            ("video/webm", ".webm") => true,
            ("video/quicktime", ".mov") => true,
            _ => false
        };
    }
}
