using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Category.Commands.DeleteCategory;

/// <summary>
/// Criei este handler para eliminar categorias.
///
/// Antes da eliminação, verifico se existem
/// subcategorias, imóveis associados ou artigos
/// que ainda dependem da categoria.
///
/// Evito remover categorias utilizadas
/// por outras funcionalidades da aplicação.
/// </summary>
public class DeleteCategoryCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteCategoryCommand, Result>
{
    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para validar
    /// e eliminar uma categoria sem remover
    /// acidentalmente dados relacionados.
    /// </summary>
    public async Task<Result> HandleAsync(
        DeleteCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CategoryId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria é inválido."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var categoryResult =
                    await _unitOfWork.Categories.GetByIdAsync(
                        command.CategoryId);

                if (!categoryResult.IsSuccessful)
                {
                    return Result.Failure(
                        categoryResult.Error);
                }

                // Verifico a existência de subcategorias.
                var hierarchyResult =
                    await _unitOfWork.Categories
                        .GetWithSubCategoriesAsync(
                            command.CategoryId);

                if (!hierarchyResult.IsSuccessful)
                {
                    return Result.Failure(
                        hierarchyResult.Error);
                }

                if (hierarchyResult.Value!.SubCategories.Any())
                {
                    return Result.Failure(
                        Error.BusinessRuleViolation(
                            ErrorCodes.Business.HasDependencies,
                            "A categoria possui subcategorias. " +
                            "Remove ou reorganiza-as antes de eliminar."));
                }

                // Verifico as associações a imóveis.
                var associationsResult =
                    await _unitOfWork.RealEstatesCategories
                        .GetByCategoryIdAsync(command.CategoryId);

                if (!associationsResult.IsSuccessful)
                {
                    return Result.Failure(
                        associationsResult.Error);
                }

                if (associationsResult.Value!.Any())
                {
                    return Result.Failure(
                        Error.BusinessRuleViolation(
                            ErrorCodes.Business.HasDependencies,
                            "A categoria está associada a imóveis."));
                }

                // Verifico os artigos que usam a categoria.
                // Mais tarde podemos otimizar esta consulta
                // com um método ExistsByCategoryIdAsync.
                var postsResult =
                    await _unitOfWork.Posts.GetAllAsync();

                if (!postsResult.IsSuccessful)
                {
                    return Result.Failure(
                        postsResult.Error);
                }

                bool hasPosts = postsResult.Value!
                    .Any(p => p.CategoryId == command.CategoryId);

                if (hasPosts)
                {
                    return Result.Failure(
                        Error.BusinessRuleViolation(
                            ErrorCodes.Business.HasDependencies,
                            "A categoria está associada a artigos."));
                }

                var removeResult =
                    await _unitOfWork.Categories.RemoveAsync(
                        categoryResult.Value!);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(
                        removeResult.Error);
                }

                return Result.Success(
                    "Categoria eliminada com sucesso.");
            },
            "Erro ao eliminar a categoria.");
    }
}
