using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ConsultantWebPage.Application.interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ConsultantWebPage.Infrastructure.Cloud;

/// <summary>
/// Criei este serviço para gerir o envio
/// de fotografias e vídeos para o Cloudinary.
///
/// Implementei ICloudService para disponibilizar
/// as operações de upload à Application.
///
/// Configurei a ligação ao Cloudinary através
/// das definições fornecidas pelo IConfiguration.
///
/// Utilizo ILogger para registar falhas
/// durante o envio dos ficheiros.
///
/// Quando um upload falha, devolvo uma string vazia
/// para que a Application consiga identificar o erro.
///
/// Não guardo referências aos ficheiros
/// na base de dados, porque essa responsabilidade
/// pertence aos casos de utilização da Application.
/// </summary>
public class CloudService : ICloudService
{
    private readonly Cloudinary _cloudinary;

    private readonly ILogger<CloudService> _logger;


    public CloudService(IConfiguration config, ILogger<CloudService> logger)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(logger);

        _logger = logger;

        string? cloudName =
            config["CloudinarySettings:CloudName"]
            ?? config["CLOUDINARY_CLOUD_NAME"];

        string? apiKey =
            config["CloudinarySettings:ApiKey"]
            ?? config["CLOUDINARY_API_KEY"];

        string? apiSecret =
            config["CloudinarySettings:ApiSecret"]
            ?? config["CLOUDINARY_API_SECRET"];

        if (string.IsNullOrWhiteSpace(cloudName) ||
            string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(apiSecret))
        {
            throw new InvalidOperationException(
                "Configurações do Cloudinary não encontradas. " +
                "Verifica as variáveis de ambiente " +
                "ou as configurações da aplicação.");
        }

        var account = new Account(cloudName, apiKey, apiSecret);
        _cloudinary = new Cloudinary(account);
        _cloudinary.Api.Secure = true; // Para forçar sempre URLs com https
    }

    public async Task<string> UploadImageAsync(
        Stream content,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (content is null ||
            !content.CanRead ||
            string.IsNullOrWhiteSpace(fileName))
        {
            return string.Empty;
        }

        try
        {
            if (content.CanSeek &&
                content.Position >= content.Length)
            {
                return string.Empty;
            }

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(
                    fileName,
                    content),

                Transformation = new Transformation()
                    .Width(800)
                    .Height(600)
                    .Crop("limit")
                    .Quality("auto")
                    .FetchFormat("auto"),

                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var uploadResult = await _cloudinary.UploadAsync(
                uploadParams,
                cancellationToken);

            string secureUrl =
                uploadResult.SecureUrl?.ToString()
                ?? string.Empty;

            bool isSuccessful =
                (int)uploadResult.StatusCode >= 200 &&
                (int)uploadResult.StatusCode < 300 &&
                uploadResult.Error is null &&
                !string.IsNullOrWhiteSpace(secureUrl);

            if (isSuccessful)
            {
                return secureUrl;
            }

            _logger.LogWarning(
                "Falha no upload da imagem {FileName}. " +
                "Status: {StatusCode}. Erro: {ErrorMessage}",
                fileName,
                uploadResult.StatusCode,
                uploadResult.Error?.Message);

            return string.Empty;
        }
         catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Registo a exceção para diagnóstico,
            // sem expor detalhes técnicos
            // aos consumidores do serviço.
            _logger.LogError(
                ex,
                "Erro no upload da imagem {FileName}.",
                fileName);

            return string.Empty;
        }
    }

    public async Task<string> UploadVideoAsync(
        Stream content,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (content is null ||
            !content.CanRead ||
            string.IsNullOrWhiteSpace(fileName))
        {
            return string.Empty;
        }

        try
        {
            // Verifico se existe conteúdo disponível.
            if (content.CanSeek &&
                content.Position >= content.Length)
            {
                return string.Empty;
            }

            var uploadParams = new VideoUploadParams
            {
                File = new FileDescription(
                    fileName,
                    content),

                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            // Envio o vídeo para o Cloudinary.
            var uploadResult = await _cloudinary.UploadAsync(
                uploadParams,
                cancellationToken);

            string secureUrl =
                uploadResult.SecureUrl?.ToString()
                ?? string.Empty;

            bool isSuccessful =
                (int)uploadResult.StatusCode >= 200 &&
                (int)uploadResult.StatusCode < 300 &&
                uploadResult.Error is null &&
                !string.IsNullOrWhiteSpace(secureUrl);

            if (isSuccessful)
            {
                return secureUrl;
            }

            // Registo as falhas devolvidas
            // pelo serviço externo.
            _logger.LogWarning(
                "Falha no upload do vídeo {FileName}. " +
                "Status: {StatusCode}. Erro: {ErrorMessage}",
                fileName,
                uploadResult.StatusCode,
                uploadResult.Error?.Message);

            return string.Empty;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Preservo o cancelamento solicitado.
            throw;
        }
        catch (Exception ex)
        {
            // Registo a falha sem expor
            // detalhes técnicos à Application.
            _logger.LogError(
                ex,
                "Erro no upload do vídeo {FileName}.",
                fileName);

            return string.Empty;
        }
    }
}
