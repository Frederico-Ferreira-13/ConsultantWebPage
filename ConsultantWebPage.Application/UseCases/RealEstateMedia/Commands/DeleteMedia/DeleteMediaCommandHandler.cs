using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.DeleteMedia;

/// <summary>
/// Criei este handler para eliminar a associação
/// de uma imagem ou vídeo a um imóvel.
///
/// Confirmo que o utilizador pode gerir
/// o imóvel antes de remover o registo.
/// </summary>
public sealed class DeleteMediaCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<DeleteMediaCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public DeleteMediaCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result> HandleAsync(
        DeleteMediaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.MediaId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do media é inválido."));
        }

        var mediaResult =
            await _unitOfWork.RealEstatesMedia.GetByIdAsync(
                command.MediaId);

        if (!mediaResult.IsSuccessful)
            return Result.Failure(mediaResult.Error);

        var media = mediaResult.Value!;

        var propertyResult =
            await RealEstateMediaAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                media.RealEstateId);

        if (!propertyResult.IsSuccessful)
            return Result.Failure(propertyResult.Error);

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var removeResult =
                    await _unitOfWork.RealEstatesMedia.RemoveAsync(
                        media);

                if (!removeResult.IsSuccessful)
                    return Result.Failure(removeResult.Error);

                return Result.Success(
                    "Conteúdo multimédia removido com sucesso.");
            },
            "Erro ao eliminar o conteúdo multimédia.");
    }
}
