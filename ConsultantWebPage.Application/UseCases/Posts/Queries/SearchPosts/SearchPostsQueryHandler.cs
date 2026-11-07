using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.SearchPosts;

/// <summary>
/// Criei este handler para pesquisar
/// artigos publicados do website.
///
/// Delego a pesquisa ao IPostRepository,
/// que filtra os artigos por autor,
/// estado de publicação e termo recebido.
/// </summary>
public sealed class SearchPostsQueryHandler
    : IQueryHandler<
        SearchPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchPostsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<PostResponseDto>>> HandleAsync(
        SearchPostsQuery query,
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

        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O termo de pesquisa é obrigatório."));
        }

        var result = await _unitOfWork.Posts
            .SearchPublishedPostsAsync(
                query.AuthorId,
                query.SearchTerm.Trim());

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                result.Error);
        }

        return Result<IReadOnlyList<PostResponseDto>>.Success(
            result.Value!.ToResponseDtos());
    }
}
