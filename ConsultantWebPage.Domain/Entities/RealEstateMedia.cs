using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar as fotografias
/// e os vídeos associados aos imóveis.
///
/// O objetivo é permitir que cada imóvel possua
/// vários conteúdos multimédia, incluindo
/// uma fotografia principal.
///
/// Centralizei as regras de validação para garantir
/// que os dados são consistentes na criação
/// e na atualização.
/// </summary>
public class RealEstateMedia : Entity
{
    private const int MaxMediaUrlLength = 2000;
    private const int MaxMediaTypeLength = 50;

    // Defini os tipos de multimédia atualmente
    // suportados pelo website.
    private const string ImageType = "image";
    private const string VideoType = "video";

    public int MediaId => Id;

    public int RealEstateId { get; private set; }

    public string MediaUrl { get; private set; }
        = string.Empty;

    public string MediaType { get; private set; }
        = string.Empty;

    public bool IsMain { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    private RealEstateMedia()
    {
    }

    private RealEstateMedia(
        int realEstateId,
        string mediaUrl,
        string mediaType,
        bool isMain)
    {
        RealEstateId = realEstateId;
        MediaUrl = mediaUrl;
        MediaType = mediaType;
        IsMain = isMain;
    }

    public static Result<RealEstateMedia> Create(
        int realEstateId,
        string? mediaUrl,
        string? mediaType,
        bool isMain)
    {
        // Verifico o identificador do imóvel.
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        // Normalizo os dados recebidos.
        string normalizedUrl =
            mediaUrl?.Trim() ?? string.Empty;

        string normalizedType =
            mediaType?.Trim().ToLowerInvariant()
            ?? string.Empty;

        // Valido os dados da mídia.
        Error? error = Validate(
            normalizedUrl,
            normalizedType,
            isMain
        );

        if (error is not null)
        {
            return Result<RealEstateMedia>.Failure(
                error.Value
            );
        }

        // Crio a mídia apenas depois
        // de validar todos os seus valores.
        var media = new RealEstateMedia(
            realEstateId,
            normalizedUrl,
            normalizedType,
            isMain
        );

        return Result<RealEstateMedia>.Success(media);
    }

    public Result Update(
        string? mediaUrl,
        string? mediaType,
        bool isMain)
    {
        string normalizedUrl =
            mediaUrl?.Trim() ?? string.Empty;

        string normalizedType =
            mediaType?.Trim().ToLowerInvariant()
            ?? string.Empty;

        Error? error = Validate(
            normalizedUrl,
            normalizedType,
            isMain
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        // Atualizo apenas depois
        // de confirmar que os valores são válidos.
        MediaUrl = normalizedUrl;
        MediaType = normalizedType;
        IsMain = isMain;

        return Result.Success();
    }

    private static Error? Validate(
        string mediaUrl,
        string mediaType,
        bool isMain)
    {
        // Verifico se foi indicado um endereço.
        if (string.IsNullOrWhiteSpace(mediaUrl))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O endereço da mídia é obrigatório."
            );
        }

        if (mediaUrl.Length > MaxMediaUrlLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O endereço da mídia não pode exceder {MaxMediaUrlLength} caracteres."
            );
        }

        // Aceito endereços HTTP/HTTPS externos
        // ou caminhos locais iniciados por uma barra.
        bool validAbsoluteUrl =
            Uri.TryCreate(
                mediaUrl,
                UriKind.Absolute,
                out Uri? uri
            ) &&
            (uri.Scheme == Uri.UriSchemeHttp ||
             uri.Scheme == Uri.UriSchemeHttps);

        bool validLocalPath =
            mediaUrl.StartsWith("/", StringComparison.Ordinal) &&
            !mediaUrl.StartsWith("//", StringComparison.Ordinal) &&
            !mediaUrl.Contains('\\');

        if (!validAbsoluteUrl && !validLocalPath)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A mídia deve utilizar um endereço HTTP/HTTPS " +
                "ou um caminho local iniciado por '/'."
            );
        }

        // Verifico se o tipo foi indicado.
        if (string.IsNullOrWhiteSpace(mediaType))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O tipo de mídia é obrigatório."
            );
        }

        if (mediaType.Length > MaxMediaTypeLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O tipo de mídia é demasiado longo."
            );
        }

        // Aceito apenas os tipos suportados
        // atualmente pela aplicação.
        if (mediaType != ImageType &&
            mediaType != VideoType)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O tipo de mídia deve ser image ou video."
            );
        }

        // Impede que um vídeo seja utilizado
        // como fotografia principal do imóvel.
        if (isMain && mediaType != ImageType)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "Apenas uma imagem pode ser definida " +
                "como fotografia principal."
            );
        }

        return null;
    }
}
