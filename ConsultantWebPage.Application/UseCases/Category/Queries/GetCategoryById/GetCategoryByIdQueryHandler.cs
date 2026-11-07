using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryById;

/// <summary>
/// Criei este handler para consultar
/// uma categoria através do respetivo ID.
///
/// Utilizo o repositório e preservo
/// os resultados de sucesso ou erro.
/// </summary>
public class GetCategoryByIdQueryHandler
    : IQueryHandler<GetCategoryByIdQuery, Result<CategoryEntity>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Result<CategoryEntity>> HandleAsync(
        GetCategoryByIdQuery query,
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

        return await _unitOfWork.Categories.GetByIdAsync(
            query.CategoryId);
    }
}
