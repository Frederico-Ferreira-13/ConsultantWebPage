using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos artigos.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IPostRepository para permitir
/// consultar artigos por autor, categoria,
/// estado de publicação e slug.
///
/// Nas consultas públicas, devolvo apenas
/// artigos publicados do autor indicado.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class PostsRepository
    : GenericRepository<Post>, IPostRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public PostsRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// os artigos publicados mais recentes
    /// de determinado consultor.
    ///
    /// Utilizo AuthorId para restringir
    /// os resultados ao respetivo website.
    ///
    /// Apenas devolvo artigos publicados
    /// e limito os resultados através de count.
    /// </summary>
    public async Task<Result<IEnumerable<Post>>>
        GetLatestPublishedPostsAsync(
            int authorId,
            int count)
    {
        if (authorId <= 0 || count <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor e a quantidade " +
                "de artigos devem ser superiores a zero."
            );
        }

        List<Post> posts = await _dbSet
            .AsNoTracking()
            .Where(p =>
                p.AuthorId == authorId &&
                p.IsPublished &&
                p.Status == "Published")
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Take(count)
            .ToListAsync();

        return Result<IEnumerable<Post>>.Success(posts);
    }

    /// <summary>
    /// Criei este método para obter
    /// os artigos publicados de uma categoria.
    ///
    /// Filtrei também pelo autor para impedir
    /// que os artigos de diferentes consultores
    /// sejam misturados no website.
    ///
    /// Utilizo AsNoTracking porque esta operação
    /// é destinada à leitura dos dados.
    /// </summary>
    public async Task<Result<IEnumerable<Post>>>
        GetPublishedByCategoryIdAsync(
            int authorId,
            int categoryId)
    {
        if (authorId <= 0 || categoryId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "Os identificadores do autor " +
                "e da categoria são inválidos."
            );
        }

        List<Post> posts = await _dbSet
            .AsNoTracking()
            .Where(p =>
                p.AuthorId == authorId &&
                p.CategoryId == categoryId &&
                p.IsPublished &&
                p.Status == "Published")
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return Result<IEnumerable<Post>>.Success(posts);
    }

    /// <summary>
    /// Criei este método para obter
    /// todos os artigos de determinado autor.
    ///
    /// Incluo tanto artigos publicados
    /// como rascunhos.
    ///
    /// Esta consulta destina-se à área
    /// de gestão de conteúdos.
    ///
    /// A Application deverá verificar
    /// a autorização do utilizador.
    /// </summary>
    public async Task<Result<IEnumerable<Post>>>
        GetPostsByAuthorIdAsync(int authorId)
    {
        if (authorId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor é inválido."
            );
        }

        List<Post> posts = await _dbSet
            .AsNoTracking()
            .Where(p => p.AuthorId == authorId)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return Result<IEnumerable<Post>>.Success(posts);
    }

    /// <summary>
    /// Criei este método para obter
    /// os artigos de um autor filtrados
    /// pelo estado de publicação.
    ///
    /// Aceito os estados Draft e Published,
    /// definidos na entidade Post.
    ///
    /// Verifico também IsPublished para
    /// devolver apenas estados consistentes.
    ///
    /// Esta consulta destina-se à área
    /// de gestão de conteúdos.
    /// </summary>
    public async Task<Result<IEnumerable<Post>>>
        GetPostsByAuthorIdAndStatusAsync(
            int authorId,
            string status)
    {
        if (authorId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor é inválido."
            );
        }

        string normalizedStatus =
            status?.Trim() ?? string.Empty;

        bool isDraft = normalizedStatus.Equals(
            "Draft",
            StringComparison.OrdinalIgnoreCase);

        bool isPublished = normalizedStatus.Equals(
            "Published",
            StringComparison.OrdinalIgnoreCase);

        if (!isDraft && !isPublished)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado deve ser Draft ou Published."
            );
        }

        normalizedStatus = isPublished
            ? "Published"
            : "Draft";

        List<Post> posts = await _dbSet
            .AsNoTracking()
            .Where(p =>
                p.AuthorId == authorId &&
                p.Status == normalizedStatus &&
                p.IsPublished == isPublished)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return Result<IEnumerable<Post>>.Success(posts);
    }

    /// <summary>
    /// Criei este método para localizar
    /// um artigo publicado através do slug.
    ///
    /// Utilizo AuthorId para garantir
    /// que o artigo pertence ao website
    /// do consultor indicado.
    ///
    /// Apenas devolvo artigos publicados.
    ///
    /// O slug deverá seguir a normalização
    /// definida na entidade Post.
    /// </summary>
    public async Task<Result<Post>>
        GetPublishedBySlugAsync(
            int authorId,
            string slug)
    {
        if (authorId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor é inválido."
            );
        }

        string normalizedSlug =
            slug?.Trim().ToLowerInvariant()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedSlug))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O slug do artigo é obrigatório."
            );
        }

        Post? post = await _dbSet
            .AsNoTracking()
            .SingleOrDefaultAsync(p =>
                p.AuthorId == authorId &&
                p.Slug == normalizedSlug &&
                p.IsPublished &&
                p.Status == "Published");

        if (post is null)
        {
            return Error.NotFound(
                "POST.NOT_FOUND",
                "O artigo publicado não foi encontrado."
            );
        }

        return Result<Post>.Success(post);
    }

    /// <summary>
    /// Criei este método para pesquisar
    /// artigos publicados de determinado autor.
    ///
    /// Procuro o termo no título,
    /// no resumo e no conteúdo.
    ///
    /// Não incluo artigos em rascunho
    /// nem conteúdos de outros consultores.
    ///
    /// A sensibilidade a maiúsculas e minúsculas
    /// depende da collation da base de dados.
    /// </summary>
    public async Task<Result<IEnumerable<Post>>>
        SearchPublishedPostsAsync(
            int authorId,
            string searchTerm)
    {
        if (authorId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do autor é inválido."
            );
        }

        string normalizedTerm =
            searchTerm?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedTerm))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O termo de pesquisa é obrigatório."
            );
        }

        List<Post> posts = await _dbSet
            .AsNoTracking()
            .Where(p =>
                p.AuthorId == authorId &&
                p.IsPublished &&
                p.Status == "Published" &&
                (
                    p.Title.Contains(normalizedTerm) ||
                    p.Summary.Contains(normalizedTerm) ||
                    p.Content.Contains(normalizedTerm)
                ))
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        return Result<IEnumerable<Post>>.Success(posts);
    }

    /// <summary>
    /// Criei este método para incrementar
    /// o número de visualizações de um artigo.
    ///
    /// Obtenho a entidade acompanhada pelo EF Core
    /// e utilizo o método IncrementView()
    /// definido no Domain.
    ///
    /// Apenas incremento artigos publicados.
    ///
    /// Não executo SaveChangesAsync,
    /// porque a confirmação das alterações
    /// pertence ao Unit of Work.
    /// </summary>
    public async Task<Result>
        IncrementViewCountAsync(int postId)
    {
        if (postId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do artigo é inválido."
            );
        }

        Post? post = await _dbSet.FindAsync(postId);

        if (post is null ||
            !post.IsPublished ||
            post.Status != "Published")
        {
            return Result.Failure(
                Error.NotFound(
                    "POST.NOT_FOUND",
                    "O artigo publicado não foi encontrado."
                )
            );
        }

        // Aplico o comportamento definido no Domain.
        post.IncrementView();

        // O Unit of Work irá guardar esta alteração.
        return Result.Success();
    }
}
