using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.SyncPropertyCategories;

/// <summary>
/// Criei este handler para sincronizar
/// as categorias associadas a um imóvel.
///
/// Valido os identificadores e confirmo
/// que o utilizador pode gerir o imóvel.
///
/// Comparo as categorias existentes
/// com as categorias pretendidas.
///
/// Removo apenas as associações que deixaram
/// de ser necessárias e acrescento as novas.
///
/// Utilizo uma transação para garantir
/// que todas as alterações são confirmadas
/// em conjunto.
/// </summary>
public sealed class SyncPropertyCategoriesCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<SyncPropertyCategoriesCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public SyncPropertyCategoriesCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        SyncPropertyCategoriesCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do imóvel é inválido."));
        }

        if (command.CategoryIds is null)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "A lista de categorias é obrigatória."));
        }

        // Materializo a coleção uma única vez,
        // removendo identificadores repetidos.
        int[] desiredIds = command.CategoryIds
            .Distinct()
            .ToArray();

        if (desiredIds.Any(id => id <= 0))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "Todos os identificadores de categorias " +
                    "devem ser positivos."));
        }

        // Confirmo as permissões de gestão.
        var propertyResult =
            await RealEstateCategoryAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result.Failure(propertyResult.Error);
        }

        // Confirmo que todas as categorias
        // pretendidas existem na base de dados.
        foreach (int categoryId in desiredIds)
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool categoryExists =
                await _unitOfWork.Categories.ExistsAsync(
                    categoryId);

            if (!categoryExists)
            {
                return Result.Failure(
                    Error.NotFound(
                        ErrorCodes.Common.NotFound,
                        $"A categoria {categoryId} não existe."));
            }
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Consulto as associações atuais.
                var currentResult =
                    await _unitOfWork.RealEstatesCategories
                        .GetByRealEstateIdAsync(
                            command.RealEstateId);

                if (!currentResult.IsSuccessful)
                {
                    return Result.Failure(currentResult.Error);
                }

                // Comparo as categorias por identificador,
                // não por referência de objeto.
                var currentIds = currentResult.Value!
                    .Select(association => association.CategoriesId)
                    .ToHashSet();

                var desiredSet = desiredIds.ToHashSet();

                // Determino as associações a remover.
                int[] idsToRemove = currentIds
                    .Except(desiredSet)
                    .ToArray();

                // Determino as novas associações.
                int[] idsToAdd = desiredSet
                    .Except(currentIds)
                    .ToArray();

                // Removo apenas as categorias
                // que deixaram de estar selecionadas.
                foreach (int categoryId in idsToRemove)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var removeResult =
                        await _unitOfWork.RealEstatesCategories
                            .RemoveAsync(
                                command.RealEstateId,
                                categoryId);

                    if (!removeResult.IsSuccessful)
                    {
                        return Result.Failure(removeResult.Error);
                    }
                }

                // Crio apenas as novas associações.
                foreach (int categoryId in idsToAdd)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var createResult = RealEstateCategory.Create(
                        command.RealEstateId,
                        categoryId);

                    if (!createResult.IsSuccessful)
                    {
                        return Result.Failure(createResult.Error);
                    }

                    var addResult =
                        await _unitOfWork.RealEstatesCategories
                            .AddAsync(createResult.Value!);

                    if (!addResult.IsSuccessful)
                    {
                        return Result.Failure(addResult.Error);
                    }
                }

                return Result.Success(
                    "Categorias do imóvel sincronizadas com sucesso.");
            },
            "Erro ao sincronizar as categorias do imóvel.");
    }
}
