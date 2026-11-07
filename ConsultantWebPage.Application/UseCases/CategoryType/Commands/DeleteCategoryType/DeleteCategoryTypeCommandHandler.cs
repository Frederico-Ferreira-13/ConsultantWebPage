using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.CategoryType.Commands.DeleteCategoryType;

/// <summary>
/// Criei este handler para gerir
/// a eliminação de tipos de categorias.
///
/// Antes de eliminar o registo,
/// verifico se existem categorias
/// associadas ao tipo.
///
/// Impede-se assim a remoção
/// de tipos que ainda estão
/// a ser utilizados na aplicação.
///
/// Utilizo TransactionalHandlerBase
/// para coordenar a operação.
/// </summary>
public class DeleteCategoryTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteCategoryTypeCommand, Result>
{
    public DeleteCategoryTypeCommandHandler(
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para eliminar
    /// um tipo de categoria existente.
///
/// Valido o identificador, consulto
/// o registo e verifico as suas dependências.
///
/// Apenas permito a eliminação
/// quando não existem categorias associadas.
/// </summary>
    public async Task<Result> HandleAsync(
        DeleteCategoryTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CategoryTypeId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo de categoria é inválido."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                // Procuro o tipo de categoria.
                var existingResult =
                    await _unitOfWork.CategoryTypes
                        .GetByIdAsync(command.CategoryTypeId);

                if (!existingResult.IsSuccessful)
                {
                    return Result.Failure(existingResult.Error);
                }

                cancellationToken.ThrowIfCancellationRequested();

                // Consulto as categorias para verificar
                // se alguma utiliza este tipo.
                var categoriesResult =
                    await _unitOfWork.Categories.GetAllAsync();

                if (!categoriesResult.IsSuccessful)
                {
                    return Result.Failure(categoriesResult.Error);
                }

                bool hasDependencies =
                    categoriesResult.Value!.Any(category =>
                        category.CategoryTypeId ==
                        command.CategoryTypeId);

                if (hasDependencies)
                {
                    return Result.Failure(
                        Error.BusinessRuleViolation(
                            ErrorCodes.Business.HasDependencies,
                            "Não é possível eliminar este tipo " +
                            "porque existem categorias associadas."));
                }

                // Removo o registo depois
                // de validar as dependências.
                var removeResult =
                    await _unitOfWork.CategoryTypes
                        .RemoveAsync(existingResult.Value!);

                if (!removeResult.IsSuccessful)
                {
                    return Result.Failure(removeResult.Error);
                }

                return Result.Success(
                    "Tipo de categoria eliminado com sucesso.");
            },
            "Erro ao eliminar o tipo de categoria.");
    }
}
