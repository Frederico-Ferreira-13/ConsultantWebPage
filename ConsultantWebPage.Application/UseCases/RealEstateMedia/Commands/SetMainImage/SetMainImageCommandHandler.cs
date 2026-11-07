using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.SetMainImage;

public sealed class SetMainImageCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<SetMainImageCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public SetMainImageCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        SetMainImageCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.MediaId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do conteúdo multimédia é inválido."));
        }

        var propertyResult =
            await RealEstateMediaAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
            return Result.Failure(propertyResult.Error);

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var result =
                    await _unitOfWork.RealEstatesMedia.SetMainAsync(
                        command.RealEstateId,
                        command.MediaId);

                if (!result.IsSuccessful)
                    return Result.Failure(result.Error);

                return Result.Success(
                    "Imagem principal atualizada com sucesso.");
            },
            "Erro ao definir a imagem principal.");
    }
}
