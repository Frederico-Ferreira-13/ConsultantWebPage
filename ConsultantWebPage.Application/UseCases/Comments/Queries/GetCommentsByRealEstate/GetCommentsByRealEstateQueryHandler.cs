using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Queries.GetCommentsByRealEstate;

/// <summary>
/// Criei este handler para consultar
/// os comentários públicos de um imóvel.
///
/// Utilizo o método específico
/// GetVisibleByRealEstateIdAsync
/// do ICommentRepository.
///
/// O repositório devolve apenas
/// comentários aprovados e não eliminados,
/// dispensando filtros adicionais
/// na camada Application.
/// </summary>
public class GetCommentsByRealEstateQueryHandler
    : IQueryHandler<
        GetCommentsByRealEstateQuery,
        Result<IEnumerable<CommentEntity>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCommentsByRealEstateQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));
    }

    /// <summary>
    /// Defini este método para obter
    /// os comentários visíveis
    /// de um imóvel identificado pelo ID.
///
/// Devolvo uma coleção vazia
/// quando o imóvel não possui
/// comentários públicos.
/// </summary>
    public Task<Result<IEnumerable<CommentEntity>>> HandleAsync(
        GetCommentsByRealEstateQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        return _unitOfWork.Comments
            .GetVisibleByRealEstateIdAsync(
                query.RealEstateId);
    }
}
