using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Queries.GetRootCategories;

/// <summary>
/// Criei este handler para consultar
/// todas as categorias principais.
///
/// Utilizo o método específico
/// GetRootCategoriesAsync do repositório,
/// evitando carregar todas as categorias
/// para as filtrar em memória.
/// </summary>
public class GetRootCategoriesQueryHandler
    : IQueryHandler<
        GetRootCategoriesQuery,
        Result<IEnumerable<CategoryEntity>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRootCategoriesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<IEnumerable<CategoryEntity>>> HandleAsync(
        GetRootCategoriesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        return await _unitOfWork.Categories
            .GetRootCategoriesAsync();
    }
}
