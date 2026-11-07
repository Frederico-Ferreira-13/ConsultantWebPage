using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryWithSubs;

/// <summary>
/// Criei este handler para consultar
/// uma categoria com as suas subcategorias.
///
/// Utilizo o método específico do repositório
/// para obter as relações necessárias.
/// </summary>
public class GetCategoryWithSubsQueryHandler
    : IQueryHandler<GetCategoryWithSubsQuery, Result<CategoryEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryWithSubsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<CategoryEntity>> HandleAsync(
        GetCategoryWithSubsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (query.CategoryId <= 0)
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria é inválido."));
        }

        return await _unitOfWork.Categories
            .GetWithSubCategoriesAsync(query.CategoryId);
    }
}
