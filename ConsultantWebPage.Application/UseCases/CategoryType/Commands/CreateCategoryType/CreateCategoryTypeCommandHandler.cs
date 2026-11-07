using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Commands.CreateCategoryType;

/// <summary>
/// Criei este handler para executar
/// a criação de tipos de categorias.
///
/// Utilizo o método Create da entidade
/// para validar e normalizar o nome.
///
/// Antes de adicionar o registo,
/// verifico se já existe um tipo
/// de categoria com o mesmo nome.
///
/// Utilizo TransactionalHandlerBase
/// para gerir a persistência.
/// </summary>
public class CreateCategoryTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          CreateCategoryTypeCommand,
          Result<CategoryTypeEntity>>
{
    public CreateCategoryTypeCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para validar,
    /// verificar duplicados e criar
    /// um novo tipo de categoria.
    /// </summary>
    public async Task<Result<CategoryTypeEntity>> HandleAsync(
        CreateCategoryTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        var createResult =
            CategoryTypeEntity.Create(command.TypeName);

        if (!createResult.IsSuccessful)
        {
            return Result<CategoryTypeEntity>.Failure(
                createResult.Error);
        }

        CategoryTypeEntity categoryType =
            createResult.Value!;

        // Verifico se já existe um tipo
        // com o nome normalizado.
        var existsResult =
            await _unitOfWork.CategoryTypes
                .ExistsByNameAsync(categoryType.Name);

        if (!existsResult.IsSuccessful)
        {
            return Result<CategoryTypeEntity>.Failure(
                existsResult.Error);
        }

        if (existsResult.Value)
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe um tipo de categoria com este nome."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var addResult =
                    await _unitOfWork.CategoryTypes
                        .AddAsync(categoryType);

                if (!addResult.IsSuccessful)
                {
                    return Result<CategoryTypeEntity>.Failure(
                        addResult.Error);
                }

                return Result<CategoryTypeEntity>.Success(
                    categoryType);
            },
            "Erro ao criar o tipo de categoria.");
    }
}
