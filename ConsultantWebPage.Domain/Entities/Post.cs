using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os artigos
/// publicados pelos consultores imobiliários.
///
/// O objetivo é permitir criar, editar e publicar
/// conteúdos informativos no website.
///
/// Cada artigo pertence a um autor e a uma categoria.
///
/// Centralizei nesta entidade as regras de validação,
/// normalização do slug e controlo da publicação.
/// </summary>
public class Post : Entity
{
    private const int MaxTitleLength = 255;
    private const int MaxSlugLength = 255;
    private const int MaxSummaryLength = 500;

    private const string DraftStatus = "Draft";
    private const string PublishedStatus = "Published";

    public int PostId => Id;

    public int CategoryId { get; private set; }

    public int ViewCount { get; private set; }

    public int AuthorId { get; private set; }

    public string Status { get; private set; } = DraftStatus;

    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Identificador textual utilizado no endereço
    /// público do artigo.
    ///
    /// Exemplo: comprar-casa-em-lisboa
    /// </summary>
    public string Slug { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public string Summary { get; private set; } = string.Empty;

    public string ImageUrl { get; private set; } = string.Empty;

    public bool IsPublished { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime LastUpdatedAt { get; private set; }

    public virtual Users? Author { get; private set; }

    private Post()
    {
    }

    /// <summary>
    /// Criei este construtor para inicializar
    /// um artigo com os dados já validados.
    ///
    /// A criação normal deve utilizar Post.Create().
    /// </summary>
    private Post(int authorId, int categoryId, string title, string slug, string content,
        string summary, string imageUrl, bool isPublished)
    {
        AuthorId = authorId;
        CategoryId = categoryId;

        Title = title;
        Slug = slug;
        Content = content;
        Summary = summary;
        ImageUrl = imageUrl;

        // Defino os dois campos de publicação
        // de forma consistente.
        SetPublicationState(isPublished);

        ViewCount = 0;

        DateTime now = DateTime.UtcNow;

        CreatedAt = now;
        LastUpdatedAt = now;
    }

    public static Result<Post> Create(int authorId, int categoryId, string? title, string? slug, string? content,
        string? summary, string? imageUrl, string? status = DraftStatus)
    {
        // Normalizo os dados recebidos.
        string normalizedTitle = title?.Trim() ?? string.Empty;
        string normalizedSlug = NormalizeSlug(slug);
        string normalizedContent = content?.Trim() ?? string.Empty;
        string normalizedSummary = summary?.Trim() ?? string.Empty;
        string normalizedImageUrl = imageUrl?.Trim() ?? string.Empty;

        Error? error = Validate(
            authorId,
            categoryId,
            normalizedTitle,
            normalizedSlug,
            normalizedContent,
            normalizedSummary
        );

        if (error is not null)
        {
            return Result<Post>.Failure(error.Value);
        }

        // Valido o estado solicitado.
        string normalizedStatus = status?.Trim() ?? string.Empty;

        bool isDraft = normalizedStatus.Equals(
            DraftStatus,
            StringComparison.OrdinalIgnoreCase
        );

        bool isPublished = normalizedStatus.Equals(
            PublishedStatus,
            StringComparison.OrdinalIgnoreCase
        );

        if (!isDraft && !isPublished)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado do artigo deve ser Draft ou Published."
            );
        }

        // Crio o artigo apenas depois
        // de validar todos os dados.
        var post = new Post(
            authorId,
            categoryId,
            normalizedTitle,
            normalizedSlug,
            normalizedContent,
            normalizedSummary,
            normalizedImageUrl,
            isPublished
        );

        return Result<Post>.Success(post);
    }

    public Result UpdatePost(string? title, string? slug, string? content, string? summary,
        string? imageUrl, bool isPublished)
    {
        string normalizedTitle = title?.Trim() ?? string.Empty;
        string normalizedSlug = NormalizeSlug(slug);
        string normalizedContent = content?.Trim() ?? string.Empty;
        string normalizedSummary = summary?.Trim() ?? string.Empty;
        string normalizedImageUrl = imageUrl?.Trim() ?? string.Empty;

        // Confirmo que os novos dados são válidos.
        Error? error = Validate(
            AuthorId,
            CategoryId,
            normalizedTitle,
            normalizedSlug,
            normalizedContent,
            normalizedSummary
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        // Só altero as propriedades depois
        // de todas as validações terem sucesso.
        Title = normalizedTitle;
        Slug = normalizedSlug;
        Content = normalizedContent;
        Summary = normalizedSummary;
        ImageUrl = normalizedImageUrl;

        SetPublicationState(isPublished);

        LastUpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Criei este método privado para garantir
    /// que Status e IsPublished são sempre
    /// alterados em conjunto.
    ///
    /// Desta forma, evito estados contraditórios.
    /// </summary>
    private void SetPublicationState(bool isPublished)
    {
        IsPublished = isPublished;

        Status = isPublished
            ? PublishedStatus
            : DraftStatus;
    }

    /// <summary>
    /// Criei este método para normalizar o slug
    /// utilizado nos endereços dos artigos.
    ///
    /// Converto o texto para minúsculas,
    /// removo acentos e substituo sequências
    /// de caracteres especiais por hífenes.
    ///
    /// Exemplo:
    /// "Comprar Casa em Lisboa"
    /// torna-se "comprar-casa-em-lisboa".
    /// </summary>
    private static string NormalizeSlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return string.Empty;
        }

        string decomposed = slug.Trim()
            .Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();

        // Removo os sinais de acentuação.
        foreach (char character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character)
                != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        string normalized = builder.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        // Substituo sequências de caracteres que
        // não sejam letras ASCII ou números por hífenes.
        normalized = Regex.Replace(
            normalized,
            @"[^a-z0-9]+",
            "-"
        );

        // Removo hífenes no início e no fim.
        return normalized.Trim('-');
    }

    private static Error? Validate(int authorId, int categoryId, string title, string slug,
        string content, string summary)
    {
        if (authorId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor é inválido."
            );
        }

        if (categoryId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da categoria é inválido."
            );
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O título do artigo é obrigatório."
            );
        }

        if (title.Length > MaxTitleLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O título não pode exceder {MaxTitleLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O slug do artigo é obrigatório e deve conter letras ou números."
            );
        }

        if (slug.Length > MaxSlugLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O slug não pode exceder {MaxSlugLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O conteúdo do artigo é obrigatório."
            );
        }

        if (summary.Length > MaxSummaryLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O resumo não pode exceder {MaxSummaryLength} caracteres."
            );
        }

        return null;
    }

    /// <summary>
    /// Criei este método para registar
    /// uma nova visualização do artigo.
    ///
    /// Não altero LastUpdatedAt, porque
    /// uma visualização não modifica o conteúdo.
    /// </summary>
    public void IncrementView()
    {
        // Evito que o contador ultrapasse
        // o limite máximo permitido por int.
        if (ViewCount == int.MaxValue)
        {
            throw new InvalidOperationException(
                "O contador de visualizações atingiu o limite máximo."
            );
        }

        ViewCount++;
    }

    public bool GetIsActive()
    {
        return IsPublished;
    }
}
