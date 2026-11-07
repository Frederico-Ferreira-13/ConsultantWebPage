using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetAllPosts;

/// <summary>
/// Criei este handler para consultar
/// os artigos públicos de um consultor.
///
/// Excluo os rascunhos e devolvo
/// os artigos através de DTOs.
/// </summary>
public sealed class GetAllPostsQueryHandler
    : IQueryHandler<
        GetAllPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllPostsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<PostResponseDto>>> HandleAsync(
        GetAllPostsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.AuthorId <= 0)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do consultor é inválido."));
        }

        var result = await _unitOfWork.Posts
            .GetPostsByAuthorIdAsync(query.AuthorId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                result.Error);
        }

        // Excluo os artigos que ainda
        // se encontram em rascunho.
        var publishedPosts = result.Value!
            .Where(post =>
                post.IsPublished &&
                post.Status == "Published");

        IReadOnlyList<PostResponseDto> posts =
            publishedPosts.ToResponseDtos();

        return Result<IReadOnlyList<PostResponseDto>>.Success(
            posts);
    }
}
