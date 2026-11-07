using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostBySlug;

/// <summary>
/// Criei este handler para consultar
/// um artigo publicado através do slug.
///
/// Utilizo o método específico do repositório,
/// que exclui rascunhos e restringe
/// os resultados ao consultor indicado.
/// </summary>
public sealed class GetPostBySlugQueryHandler
    : IQueryHandler<GetPostBySlugQuery, Result<PostResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPostBySlugQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<PostResponseDto>> HandleAsync(
        GetPostBySlugQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.AuthorId <= 0 ||
            string.IsNullOrWhiteSpace(query.Slug))
        {
            return Result<PostResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O consultor e o slug são obrigatórios."));
        }

        var result = await _unitOfWork.Posts
            .GetPublishedBySlugAsync(
                query.AuthorId,
                query.Slug.Trim());

        if (!result.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                result.Error);
        }

        return Result<PostResponseDto>.Success(
            result.Value!.ToResponseDto());
    }
}
