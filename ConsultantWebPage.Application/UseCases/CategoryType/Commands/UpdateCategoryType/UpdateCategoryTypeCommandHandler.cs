using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CategoryTypeEntity = ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Commands.UpdateCategoryType;

/// <summary>
/// Criei este handler para atualizar
/// os tipos de categorias existentes.
///
/// Valido o identificador recebido,
/// confirmo a existência do registo
/// e verifico se o novo nome
/// já pertence a outro tipo.
///
/// Utilizo o método Update da entidade
/// para aplicar as regras do Domain.
///
/// Coordeno a persistência através
/// do UnitOfWork.
/// </summary>
public class UpdateCategoryTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          UpdateCategoryTypeCommand,
          Result<CategoryTypeEntity>>
{
    public UpdateCategoryTypeCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para validar
    /// e atualizar um tipo de categoria.
///
/// Preservo os erros devolvidos
/// pelo Domain e pelos repositórios.
///
/// Impede-se a utilização de um nome
/// que já pertença a outro registo.
/// </summary>
    public async Task<Result<CategoryTypeEntity>> HandleAsync(
        UpdateCategoryTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CategoryTypeId <= 0)
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo de categoria é inválido."));
        }

        // Procuro o tipo que pretendo atualizar.
        var existingResult =
            await _unitOfWork.CategoryTypes
                .GetByIdAsync(command.CategoryTypeId);

        if (!existingResult.IsSuccessful)
        {
            return Result<CategoryTypeEntity>.Failure(
                existingResult.Error);
        }

        CategoryTypeEntity existingType =
            existingResult.Value!;

        // Valido o novo nome através das regras
        // existentes na entidade CategoryType.
        // Ainda não modifico o registo original.
        var validationResult =
            CategoryTypeEntity.Create(command.TypeName);

        if (!validationResult.IsSuccessful)
        {
            return Result<CategoryTypeEntity>.Failure(
                validationResult.Error);
        }

        string normalizedName =
            validationResult.Value!.Name;

        // Verifico se o nome já está em utilização.
        var duplicateResult =
            await _unitOfWork.CategoryTypes
                .GetByNameAsync(normalizedName);

        if (duplicateResult.IsSuccessful &&
            duplicateResult.Value!.Id != command.CategoryTypeId)
        {
            return Result<CategoryTypeEntity>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe outro tipo de categoria com este nome."));
        }

        // Uma pesquisa sem correspondências é normal
        // quando estamos a atribuir um nome novo.
        if (!duplicateResult.IsSuccessful &&
            duplicateResult.Error.Type != ErrorType.NotFound)
        {
            return Result<CategoryTypeEntity>.Failure(
                duplicateResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Atualizo a entidade apenas depois
                // de iniciar a operação transacional.
                var updateResult =
                    existingType.Update(normalizedName);

                if (!updateResult.IsSuccessful)
                {
                    return Result<CategoryTypeEntity>.Failure(
                        updateResult.Error);
                }

                // Solicito a atualização ao repositório.
                var repositoryResult =
                    await _unitOfWork.CategoryTypes
                        .UpdateAsync(existingType);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result<CategoryTypeEntity>.Failure(
                        repositoryResult.Error);
                }

                return Result<CategoryTypeEntity>.Success(
                    existingType);
            },
            "Erro ao atualizar o tipo de categoria.");
    }
}
