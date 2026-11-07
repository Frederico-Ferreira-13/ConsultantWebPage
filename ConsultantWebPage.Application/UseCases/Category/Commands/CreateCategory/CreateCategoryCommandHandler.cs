using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Commands.CreateCategory;

/// <summary>
/// Criei este handler para gerir a criação de categorias.
///
/// Utilizo o Domain para validar os dados,
/// verifico as referências existentes
/// e delego a persistência ao UnitOfWork.
/// </summary>
public class CreateCategoryCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<CreateCategoryCommand, Result<CategoryEntity>>
{
    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para validar e criar
    /// uma categoria, impedindo referências inválidas
    /// e categorias duplicadas.
    /// </summary>
    public async Task<Result<CategoryEntity>> HandleAsync(
        CreateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        var createResult = CategoryEntity.Create(
            command.CategoryName,
            command.CategoryTypeId,
            command.ParentCategoryId);

        if (!createResult.IsSuccessful)
        {
            return Result<CategoryEntity>.Failure(
                createResult.Error);
        }

        bool categoryTypeExists =
            await _unitOfWork.CategoryTypes.ExistsAsync(
                command.CategoryTypeId);

        if (!categoryTypeExists)
        {
            return Result<CategoryEntity>.Failure(
                Error.NotFound(
                    "CATEGORY_TYPE_NOT_FOUND",
                    "O tipo de categoria não existe."));
        }

        if (command.ParentCategoryId.HasValue)
        {
            var parentResult =
                await _unitOfWork.Categories.GetByIdAsync(
                    command.ParentCategoryId.Value);

            if (!parentResult.IsSuccessful)
            {
                return Result<CategoryEntity>.Failure(
                    parentResult.Error);
            }

            // Garanto que a subcategoria pertence
            // ao mesmo tipo da categoria principal.
            if (parentResult.Value!.CategoryTypeId !=
                command.CategoryTypeId)
            {
                return Result<CategoryEntity>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "A categoria principal deve pertencer " +
                        "ao mesmo tipo de categoria."));
            }
        }

        var duplicateResult =
            await _unitOfWork.Categories.GetByNameAsync(
                createResult.Value!.Name,
                command.CategoryTypeId,
                command.ParentCategoryId);

        if (duplicateResult.IsSuccessful)
        {
            return Result<CategoryEntity>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe uma categoria com estes dados."));
        }

        if (duplicateResult.Error.Type != ErrorType.NotFound)
        {
            return Result<CategoryEntity>.Failure(
                duplicateResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var addResult =
                    await _unitOfWork.Categories.AddAsync(
                        createResult.Value!);

                if (!addResult.IsSuccessful)
                {
                    return Result<CategoryEntity>.Failure(
                        addResult.Error);
                }

                return Result<CategoryEntity>.Success(
                    createResult.Value!);
            },
            "Erro ao criar a categoria.");
    }
}
