using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.Commands.CreatePost;
using ConsultantWebPage.Application.UseCases.Posts.Commands.UpdatePost;
using ConsultantWebPage.Application.UseCases.Posts.Commands.DeletePost;
using ConsultantWebPage.Application.UseCases.Posts.Commands.IncrementPostView;
using ConsultantWebPage.Application.UseCases.Posts.Queries.GetAllPosts;
using ConsultantWebPage.Application.UseCases.Posts.Queries.GetLatestPosts;
using ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostBySlug;
using ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostsByCategory;
using ConsultantWebPage.Application.UseCases.Posts.Queries.SearchPosts;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// os endpoints relacionados com os artigos
/// publicados na plataforma imobiliária.
///
/// Utilizo Queries para consultar e pesquisar artigos
/// e Commands para criar, atualizar, eliminar
/// e registar visualizações.
///
/// Delego as regras de negócio aos handlers
/// da camada Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class PostsController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetLatestPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>> _getLatest;

    private readonly IQueryHandler<
        GetPostBySlugQuery,
        Result<PostResponseDto>> _getBySlug;

    private readonly IQueryHandler<
        GetPostsByCategoryQuery,
        Result<IReadOnlyList<PostResponseDto>>> _getByCategory;

    private readonly IQueryHandler<
        SearchPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>> _search;

    private readonly ICommandHandler<
        IncrementPostViewCommand,
        Result> _incrementView;

    private readonly ICommandHandler<
        CreatePostCommand,
        Result<PostResponseDto>> _createPost;

    private readonly ICommandHandler<
        UpdatePostCommand,
        Result<PostResponseDto>> _updatePost;

    private readonly ICommandHandler<
        DeletePostCommand,
        Result> _deletePost;

    /// <summary>
    /// Recebo os handlers através de injeção de dependências.
    /// </summary>
    public PostsController(
        IQueryHandler<GetAllPostsQuery,
            Result<IReadOnlyList<PostResponseDto>>> getAll,

        IQueryHandler<GetLatestPostsQuery,
            Result<IReadOnlyList<PostResponseDto>>> getLatest,

        IQueryHandler<GetPostBySlugQuery,
            Result<PostResponseDto>> getBySlug,

        IQueryHandler<GetPostsByCategoryQuery,
            Result<IReadOnlyList<PostResponseDto>>> getByCategory,

        IQueryHandler<SearchPostsQuery,
            Result<IReadOnlyList<PostResponseDto>>> search,

        ICommandHandler<IncrementPostViewCommand,
            Result> incrementView,

        ICommandHandler<CreatePostCommand,
            Result<PostResponseDto>> createPost,

        ICommandHandler<UpdatePostCommand,
            Result<PostResponseDto>> updatePost,

        ICommandHandler<DeletePostCommand,
            Result> deletePost)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getLatest = getLatest
            ?? throw new ArgumentNullException(nameof(getLatest));

        _getBySlug = getBySlug
            ?? throw new ArgumentNullException(nameof(getBySlug));

        _getByCategory = getByCategory
            ?? throw new ArgumentNullException(nameof(getByCategory));

        _search = search
            ?? throw new ArgumentNullException(nameof(search));

        _incrementView = incrementView
            ?? throw new ArgumentNullException(nameof(incrementView));

        _createPost = createPost
            ?? throw new ArgumentNullException(nameof(createPost));

        _updatePost = updatePost
            ?? throw new ArgumentNullException(nameof(updatePost));

        _deletePost = deletePost
            ?? throw new ArgumentNullException(nameof(deletePost));
    }

    /// <summary>
    /// Consulta os artigos publicados de um consultor.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int authorId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllPostsQuery(authorId);

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os artigos publicados mais recentes.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest(
        [FromQuery] int authorId,
        [FromQuery] int count = 5,
        CancellationToken cancellationToken = default)
    {
        var query = new GetLatestPostsQuery(
            authorId,
            count);

        var result = await _getLatest.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta um artigo publicado através do slug.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(
        [FromRoute] string slug,
        [FromQuery] int authorId,
        CancellationToken cancellationToken)
    {
        var query = new GetPostBySlugQuery(
            authorId,
            slug);

        var result = await _getBySlug.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os artigos publicados de uma categoria.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategory(
        [FromRoute] int categoryId,
        [FromQuery] int authorId,
        CancellationToken cancellationToken)
    {
        var query = new GetPostsByCategoryQuery(
            authorId,
            categoryId);

        var result = await _getByCategory.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Pesquisa artigos publicados de um consultor.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] int authorId,
        [FromQuery] string term,
        CancellationToken cancellationToken)
    {
        var query = new SearchPostsQuery(
            authorId,
            term);

        var result = await _search.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Regista uma visualização de um artigo.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("{id:int}/view")]
    public async Task<IActionResult> IncrementView(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new IncrementPostViewCommand(id);

        var result = await _incrementView.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Cria um artigo associado ao utilizador autenticado.
    /// Apenas administradores podem criar artigos.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePostCommand(
            request.CategoryId,
            request.Title,
            request.Slug,
            request.Content,
            request.Summary,
            request.ImageUrl,
            request.Status ?? "Draft");

        var result = await _createPost.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var post = result.Value!;

        return CreatedAtAction(
            nameof(GetBySlug),
            new
            {
                slug = post.Slug,
                authorId = post.AuthorId
            },
            post);
    }

    /// <summary>
    /// Atualiza um artigo existente.
    /// Apenas administradores podem editar artigos.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdatePostRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdatePostCommand(
            id,
            request.Title,
            request.Slug,
            request.Content,
            request.Summary,
            request.ImageUrl,
            request.IsPublished);

        var result = await _updatePost.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Elimina um artigo existente.
    /// Apenas administradores podem eliminar artigos.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeletePostCommand(id);

        var result = await _deletePost.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
