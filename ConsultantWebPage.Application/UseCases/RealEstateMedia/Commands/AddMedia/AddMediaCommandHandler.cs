using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using RealEstateMediaEntity = ConsultantWebPage.Domain.Entities.RealEstateMedia;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMedia;

/// <summary>
/// Criei este handler para associar imagens e vídeos
/// a imóveis que o utilizador tem permissão para gerir.
///
/// Utilizo RealEstateMedia.Create para validar o conteúdo
/// e o UnitOfWork para confirmar a persistência.
/// </summary>
public sealed class AddMediaCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          AddMediaCommand,
          Result<RealEstateMediaResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public AddMediaCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<RealEstateMediaResponseDto>> HandleAsync(
        AddMediaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var propertyResult =
            await RealEstateMediaAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<RealEstateMediaResponseDto>.Failure(
                propertyResult.Error);
        }

        var createResult = RealEstateMediaEntity.Create(
            command.RealEstateId,
            command.MediaUrl,
            command.MediaType,
            command.IsMain);

        if (!createResult.IsSuccessful)
        {
            return Result<RealEstateMediaResponseDto>.Failure(
                createResult.Error);
        }

        if (command.IsMain)
        {
            // Impede adicionar outra imagem principal.
            // Para substituir a principal existente,
            // devemos utilizar SetMainImage.
            var currentMainResult =
                await _unitOfWork.RealEstatesMedia
                    .GetMainByRealEstateIdAsync(command.RealEstateId);

            if (currentMainResult.IsSuccessful)
            {
                return Result<RealEstateMediaResponseDto>.Failure(
                    Error.Conflict(
                        ErrorCodes.Common.AlreadyExists,
                        "O imóvel já possui uma imagem principal. " +
                        "Utiliza a operação de alteração da imagem principal."));
            }

            if (currentMainResult.Error.Type != ErrorType.NotFound)
            {
                return Result<RealEstateMediaResponseDto>.Failure(
                    currentMainResult.Error);
            }
        }

        RealEstateMediaEntity media = createResult.Value!;

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult =
                    await _unitOfWork.RealEstatesMedia.AddAsync(media);

                if (!addResult.IsSuccessful)
                    return Result<RealEstateMediaEntity>.Failure(addResult.Error);

                return Result<RealEstateMediaEntity>.Success(media);
            },
            "Erro ao associar o conteúdo multimédia.");

        if (!saveResult.IsSuccessful)
        {
            return Result<RealEstateMediaResponseDto>.Failure(
                saveResult.Error);
        }

        // Só crio o DTO depois do Commit,
        // quando o identificador já foi gerado.
        return Result<RealEstateMediaResponseDto>.Success(
            media.ToResponseDto());
    }
}
