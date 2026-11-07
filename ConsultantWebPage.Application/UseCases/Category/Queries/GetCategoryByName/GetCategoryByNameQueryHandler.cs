using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryByName;

/// <summary>
/// Criei este handler para procurar categorias
/// através do nome, tipo e categoria principal.
///
/// Utilizo GetByNameAsync, disponibilizado
/// pelo ICategoryRepository.
/// </summary>
public class GetCategoryByNameQueryHandler
    : IQueryHandler<GetCategoryByNameQuery, Result<CategoryEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryByNameQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<CategoryEntity>> HandleAsync(
        GetCategoryByNameQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.CategoryName))
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome da categoria é obrigatório."));
        }

        if (query.CategoryTypeId <= 0 ||
            (query.ParentCategoryId.HasValue &&
             query.ParentCategoryId.Value <= 0))
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Os identificadores fornecidos são inválidos."));
        }

        return await _unitOfWork.Categories.GetByNameAsync(
            query.CategoryName.Trim(),
            query.CategoryTypeId,
            query.ParentCategoryId);
    }
}
