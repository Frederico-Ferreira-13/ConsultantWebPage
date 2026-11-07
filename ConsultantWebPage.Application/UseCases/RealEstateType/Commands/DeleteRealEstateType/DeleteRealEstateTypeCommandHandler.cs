using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateType.Commands.DeleteRealEstateType;

public sealed class DeleteRealEstateTypeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteRealEstateTypeCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteRealEstateTypeCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        DeleteRealEstateTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.RealEstateTypeId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do tipo é inválido."));
        }

        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        if (!actorResult.Value!.IsAdministrator)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas administradores podem eliminar tipos de imóveis."));
        }

        var typeResult = await _unitOfWork.RealEstatesTypes
            .GetByIdAsync(command.RealEstateTypeId);

        if (!typeResult.IsSuccessful)
        {
            // Mantenho a eliminação idempotente
            // quando o tipo já não existe.
            if (typeResult.Error.Type == ErrorType.NotFound)
            {
                return Result.Success(
                    "O tipo de imóvel já não existe.");
            }

            return Result.Failure(typeResult.Error);
        }

        var type = typeResult.Value!;

        // O repositório já sabe contar
        // os imóveis associados a cada tipo.
        var statisticsResult =
            await _unitOfWork.RealEstatesTypes
                .GetUsageStatisticsAsync();

        if (!statisticsResult.IsSuccessful)
            return Result.Failure(statisticsResult.Error);

        var usage = statisticsResult.Value!
            .FirstOrDefault(item =>
                item.TypeId == command.RealEstateTypeId);

        if (usage is not null && usage.Count > 0)
        {
            return Result.Failure(
                Error.BusinessRuleViolation(
                    ErrorCodes.Business.HasDependencies,
                    "Não é possível eliminar este tipo porque " +
                    "existem imóveis associados."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult = await _unitOfWork.RealEstatesTypes
                    .RemoveAsync(type);

                if (!removeResult.IsSuccessful)
                    return Result.Failure(removeResult.Error);

                return Result.Success(
                    "Tipo de imóvel eliminado com sucesso.");
            },
            "Erro ao eliminar o tipo de imóvel.");
    }
}
