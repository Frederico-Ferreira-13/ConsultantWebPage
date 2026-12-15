using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Commands.UpdatePropertyStatus;

/// <summary>
/// Criei este Handler para alterar o estado
/// de disponibilidade de um imóvel.
///
/// Confirmo que o utilizador autenticado
/// é um administrador ou o consultor
/// responsável pelo imóvel.
///
/// Delego a alteração à entidade RealEstate
/// e guardo-a através de uma transação.
/// </summary>
public sealed class UpdatePropertyStatusCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdatePropertyStatusCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdatePropertyStatusCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        UpdatePropertyStatusCommand command,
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

        // Identifico e valido quem está a executar
        // a alteração.
        var actorResult = await RealEstateAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        // Consulto o imóvel pretendido.
        var propertyResult = await _unitOfWork.RealEstates
            .GetByIdAsync(command.RealEstateId);

        if (!propertyResult.IsSuccessful)
            return Result.Failure(propertyResult.Error);

        var property = propertyResult.Value!;

        // Apenas o administrador ou o consultor
        // responsável podem modificar o imóvel.
        if (!actorResult.Value!.CanPublish(property))
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para ativar ou desativar imóveis."));
        }

        // Evito uma transação desnecessária.
        string expectedStatus = command.IsActive
            ? "Available"
            : "Inactive";

        if (property.Status == expectedStatus)
        {
            return Result.Success(
                "O imóvel já possui o estado pretendido.");
        }

        // A entidade está acompanhada pelo EF Core.
        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return Task.FromResult(
                    property.ChangeStatus(command.IsActive));
            },
            "Erro ao atualizar o estado do imóvel.");
    }
}
