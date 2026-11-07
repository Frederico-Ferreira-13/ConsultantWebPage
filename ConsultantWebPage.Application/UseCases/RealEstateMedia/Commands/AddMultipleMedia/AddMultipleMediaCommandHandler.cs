using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Common;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using RealEstateMediaEntity = ConsultantWebPage.Domain.Entities.RealEstateMedia;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMultipleMedia;

/// <summary>
/// Criei este handler para adicionar vários ficheiros
/// multimédia à mesma propriedade.
///
/// Valido todos os itens antes de iniciar a transação.
/// Assim, uma entrada inválida impede a criação parcial.
/// </summary>
public sealed class AddMultipleMediaCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<
          AddMultipleMediaCommand,
          Result<IReadOnlyList<RealEstateMediaResponseDto>>>
{
    private readonly ICurrentUserService _currentUserService;

    public AddMultipleMediaCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<IReadOnlyList<RealEstateMediaResponseDto>>>
        HandleAsync(
            AddMultipleMediaCommand command,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.Items is null || command.Items.Count == 0)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Missing,
                        "É necessário indicar pelo menos um ficheiro."));
        }

        var propertyResult =
            await RealEstateMediaAccess.GetManageablePropertyAsync(
                _unitOfWork,
                _currentUserService,
                command.RealEstateId);

        if (!propertyResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    propertyResult.Error);
        }

        if (command.Items.Count(item => item is not null && item.IsMain) > 1)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "Só uma imagem pode ser definida como principal."));
        }

        // Valido cada ficheiro através da entidade.
        var mediaList = new List<RealEstateMediaEntity>();

        foreach (var item in command.Items)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (item is null)
            {
                return Result<
                    IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                        Error.Validation(
                            ErrorCodes.Input.Invalid,
                            "A lista contém um item inválido."));
            }

            var createResult = RealEstateMediaEntity.Create(
                command.RealEstateId,
                item.MediaUrl,
                item.MediaType,
                item.IsMain);

            if (!createResult.IsSuccessful)
            {
                return Result<
                    IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                        createResult.Error);
            }

            mediaList.Add(createResult.Value!);
        }

        if (mediaList.Any(media => media.IsMain))
        {
            var currentMainResult =
                await _unitOfWork.RealEstatesMedia
                    .GetMainByRealEstateIdAsync(command.RealEstateId);

            if (currentMainResult.IsSuccessful)
            {
                return Result<
                    IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                        Error.Conflict(
                            ErrorCodes.Common.AlreadyExists,
                            "O imóvel já possui uma imagem principal."));
            }

            if (currentMainResult.Error.Type != ErrorType.NotFound)
            {
                return Result<
                    IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                        currentMainResult.Error);
            }
        }

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                foreach (var media in mediaList)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var addResult =
                        await _unitOfWork.RealEstatesMedia.AddAsync(media);

                    if (!addResult.IsSuccessful)
                    {
                        return Result<List<RealEstateMediaEntity>>.Failure(
                            addResult.Error);
                    }
                }

                return Result<List<RealEstateMediaEntity>>.Success(
                    mediaList);
            },
            "Erro ao associar os conteúdos multimédia.");

        if (!saveResult.IsSuccessful)
        {
            return Result<
                IReadOnlyList<RealEstateMediaResponseDto>>.Failure(
                    saveResult.Error);
        }

        return Result<
            IReadOnlyList<RealEstateMediaResponseDto>>.Success(
                mediaList.ToResponseDtos());
    }
}
