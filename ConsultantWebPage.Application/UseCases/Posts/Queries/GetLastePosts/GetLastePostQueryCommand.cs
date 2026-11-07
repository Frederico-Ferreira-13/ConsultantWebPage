using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetLatestPosts;

/// <summary>
/// Criei este handler para consultar
/// os artigos publicados mais recentes.
///
/// Utilizo o método específico
/// GetLatestPublishedPostsAsync,
/// evitando carregar todos os artigos.
/// </summary>
public sealed class GetLatestPostsQueryHandler
    : IQueryHandler<
        GetLatestPostsQuery,
        Result<IReadOnlyList<PostResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLatestPostsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<PostResponseDto>>> HandleAsync(
        GetLatestPostsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.AuthorId <= 0 || query.Count <= 0)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O consultor e a quantidade devem ser válidos."));
        }

        var result = await _unitOfWork.Posts
            .GetLatestPublishedPostsAsync(
                query.AuthorId,
                query.Count);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                result.Error);
        }

        return Result<IReadOnlyList<PostResponseDto>>.Success(
            result.Value!.ToResponseDtos());
    }
}
