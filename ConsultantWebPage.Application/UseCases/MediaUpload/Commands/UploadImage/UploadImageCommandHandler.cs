using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.UseCases.MediaUpload.Commands.UploadImage;

/// <summary>
/// Criei este handler para validar
/// e enviar imagens para o armazenamento externo.
///
/// Utilizo ICloudService para não depender
/// diretamente da implementação Cloudinary.
///
/// Valido o conteúdo, o tamanho,
/// o tipo declarado e a extensão do ficheiro.
///
/// Devolvo Result<string> com o endereço
/// da imagem após o upload bem-sucedido.
///
/// Não fecho o Stream recebido porque
/// essa responsabilidade pertence à API.
/// </summary>
public sealed class UploadImageCommandHandler
    : ICommandHandler<UploadImageCommand, Result<string>>
{
    // Defini um limite de 10 MB para imagens.
    private const long MaxSizeBytes = 10 * 1024 * 1024;

    private readonly ICloudService _cloudService;

    /// <summary>
    /// Criei este construtor para receber
    /// o serviço de armazenamento através
    /// de injeção de dependências.
    /// </summary>
    public UploadImageCommandHandler(ICloudService cloudService)
    {
        _cloudService = cloudService
            ?? throw new ArgumentNullException(
                nameof(cloudService));
    }

    /// <summary>
    /// Defini este método para validar
    /// e realizar o upload de uma imagem.
///
/// Apenas permito ficheiros JPEG, PNG e WebP.
///
/// Quando o upload falha, devolvo
/// um resultado de erro estruturado.
/// </summary>
    public async Task<Result<string>> HandleAsync(
        UploadImageCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Confirmo que recebi conteúdo válido.
        if (command.Content is null ||
            command.Length <= 0 ||
            !command.Content.CanRead)
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "Nenhum ficheiro de imagem válido foi enviado."));
        }

        // Valido o limite máximo permitido.
        if (command.Length > MaxSizeBytes)
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A imagem excede o tamanho máximo de 10 MB."));
        }

        // Confirmo que o ficheiro tem um nome.
        if (string.IsNullOrWhiteSpace(command.FileName))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome do ficheiro é obrigatório."));
        }

        // Normalizo o nome para evitar
        // utilizar caminhos enviados pelo cliente.
        string fileName = Path.GetFileName(
            command.FileName.Replace('\\', '/'));

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome do ficheiro é inválido."));
        }

        // Verifico o tipo e a extensão
        // antes de enviar para a Cloud.
        if (!IsSupportedImage(fileName, command.ContentType))
        {
            return Result<string>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Tipo de imagem não suportado. " +
                    "Formatos aceites: JPEG, PNG e WebP."));
        }

        // Delego a operação ao ICloudService.
        // O Stream continua a pertencer à API.
        string url = await _cloudService.UploadImageAsync(
            command.Content,
            fileName,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(url))
        {
            return Result<string>.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    "Não foi possível concluir o upload da imagem."));
        }

        return Result<string>.Success(url);
    }

    /// <summary>
    /// Criei este método auxiliar para validar
    /// as combinações de tipo MIME e extensão
    /// permitidas para imagens.
    ///
    /// Esta verificação não substitui
    /// a análise do conteúdo real do ficheiro.
    /// </summary>
    private static bool IsSupportedImage(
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
            ("image/jpeg", ".jpg" or ".jpeg") => true,
            ("image/png", ".png") => true,
            ("image/webp", ".webp") => true,
            _ => false
        };
    }
}
