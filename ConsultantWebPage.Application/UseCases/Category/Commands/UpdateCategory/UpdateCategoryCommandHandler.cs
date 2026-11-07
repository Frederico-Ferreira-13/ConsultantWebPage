using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.Application.UseCases.Category.Commands.UpdateCategory;

/// <summary>
/// Criei este handler para atualizar categorias.
///
/// Verifico a existência das referências,
/// impeço ciclos na hierarquia
/// e utilizo o método Update do Domain.
/// </summary>
public class UpdateCategoryCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateCategoryCommand, Result<CategoryEntity>>
{
    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para atualizar
    /// os dados de uma categoria existente,
    /// respeitando as regras do Domain
    /// e a integridade da hierarquia.
    /// </summary>
    public async Task<Result<CategoryEntity>> HandleAsync(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CategoryId <= 0)
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da categoria é inválido."));
        }

        var existingResult =
            await _unitOfWork.Categories.GetByIdAsync(
                command.CategoryId);

        if (!existingResult.IsSuccessful)
        {
            return Result<CategoryEntity>.Failure(
                existingResult.Error);
        }

        CategoryEntity existingCategory =
            existingResult.Value!;

        // Valido os novos dados através do Domain,
        // utilizando uma entidade temporária,
        // sem modificar antecipadamente a entidade
        // que está a ser acompanhada pelo EF Core.
        var validationResult = CategoryEntity.Create(
            command.CategoryName,
            command.CategoryTypeId,
            command.ParentCategoryId);

        if (!validationResult.IsSuccessful)
        {
            return Result<CategoryEntity>.Failure(
                validationResult.Error);
        }

        if (command.ParentCategoryId == command.CategoryId)
        {
            return Result<CategoryEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Business.RuleViolation,
                    "Uma categoria não pode ser pai de si própria."));
        }

        bool typeExists =
            await _unitOfWork.CategoryTypes.ExistsAsync(
                command.CategoryTypeId);

        if (!typeExists)
        {
            return Result<CategoryEntity>.Failure(
                Error.NotFound(
                    "CATEGORY_TYPE_NOT_FOUND",
                    "O tipo de categoria não existe."));
        }

        // Percorro os ascendentes para impedir
        // que uma categoria fique dependente
        // de uma das suas próprias descendentes.
        int? parentId = command.ParentCategoryId;
        var visitedIds = new HashSet<int>();

        while (parentId.HasValue)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (parentId.Value == command.CategoryId ||
                !visitedIds.Add(parentId.Value))
            {
                return Result<CategoryEntity>.Failure(
                    Error.Validation(
                        ErrorCodes.Business.RuleViolation,
                        "A hierarquia das categorias não pode conter ciclos."));
            }

            var parentResult =
                await _unitOfWork.Categories.GetByIdAsync(
                    parentId.Value);

            if (!parentResult.IsSuccessful)
            {
                return Result<CategoryEntity>.Failure(
                    parentResult.Error);
            }

            CategoryEntity parent = parentResult.Value!;

            if (parent.CategoryTypeId != command.CategoryTypeId)
            {
                return Result<CategoryEntity>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "A categoria principal e os seus " +
                        "ascendentes devem pertencer ao mesmo tipo."));
            }

            parentId = parent.ParentCategoryId;
        }

        // Impede alterar o tipo de uma categoria
        // deixando subcategorias de outro tipo.
        var childrenResult =
            await _unitOfWork.Categories.GetWithSubCategoriesAsync(
                command.CategoryId);

        if (!childrenResult.IsSuccessful)
        {
            return Result<CategoryEntity>.Failure(
                childrenResult.Error);
        }

        foreach (CategoryEntity child in
                 childrenResult.Value!.SubCategories)
        {
            if (child.CategoryTypeId != command.CategoryTypeId)
            {
                return Result<CategoryEntity>.Failure(
                    Error.Validation(
                        ErrorCodes.Business.RuleViolation,
                        "Não é possível alterar o tipo enquanto " +
                        "existirem subcategorias de outro tipo."));
            }
        }

        var duplicateResult =
            await _unitOfWork.Categories.GetByNameAsync(
                validationResult.Value!.Name,
                command.CategoryTypeId,
                command.ParentCategoryId);

        if (duplicateResult.IsSuccessful &&
            duplicateResult.Value!.Id != command.CategoryId)
        {
            return Result<CategoryEntity>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe outra categoria com estes dados."));
        }

        if (!duplicateResult.IsSuccessful &&
            duplicateResult.Error.Type != ErrorType.NotFound)
        {
            return Result<CategoryEntity>.Failure(
                duplicateResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var updateResult = existingCategory.Update(
                    command.CategoryName,
                    command.CategoryTypeId,
                    command.ParentCategoryId);

                if (!updateResult.IsSuccessful)
                {
                    return Result<CategoryEntity>.Failure(
                        updateResult.Error);
                }

                var repositoryResult =
                    await _unitOfWork.Categories.UpdateAsync(
                        existingCategory);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result<CategoryEntity>.Failure(
                        repositoryResult.Error);
                }

                return Result<CategoryEntity>.Success(
                    existingCategory);
            },
            "Erro ao atualizar a categoria.");
    }
}
