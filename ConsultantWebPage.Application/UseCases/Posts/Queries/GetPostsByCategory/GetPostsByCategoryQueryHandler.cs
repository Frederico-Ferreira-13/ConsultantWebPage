using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostsByCategory;

/// <summary>
/// Criei este handler para consultar
/// artigos publicados de uma categoria.
///
/// Utilizo o método
/// GetPublishedByCategoryIdAsync
/// para filtrar os resultados
/// diretamente na base de dados.
/// </summary>
public sealed class GetPostsByCategoryQueryHandler
    : IQueryHandler<
        GetPostsByCategoryQuery,
        Result<IReadOnlyList<PostResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPostsByCategoryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IReadOnlyList<PostResponseDto>>> HandleAsync(
        GetPostsByCategoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.AuthorId <= 0 || query.CategoryId <= 0)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores são inválidos."));
        }

        var result = await _unitOfWork.Posts
            .GetPublishedByCategoryIdAsync(
                query.AuthorId,
                query.CategoryId);

        if (!result.IsSuccessful)
        {
            return Result<IReadOnlyList<PostResponseDto>>.Failure(
                result.Error);
        }

        return Result<IReadOnlyList<PostResponseDto>>.Success(
            result.Value!.ToResponseDtos());
    }
}
