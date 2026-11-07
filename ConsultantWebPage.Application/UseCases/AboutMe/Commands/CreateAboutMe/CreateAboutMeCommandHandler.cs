using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using AboutMeEntity = ConsultantWebPage.Domain.Entities.AboutMe;

namespace ConsultantWebPage.Application.UseCases.AboutMe.Commands.CreateAboutMe;

public class CreateAboutMeCommandHandler
    : TransactionalHandlerBase, ICommandHandler<CreateAboutMeCommand, Result<AboutMeEntity>>
{
    public CreateAboutMeCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<Result<AboutMeEntity>> HandleAsync(
        CreateAboutMeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.UserId <= 0)
        {
            return Result<AboutMeEntity>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        bool userExists = await _unitOfWork.Users
            .ExistsAsync(command.UserId);

        if (!userExists)
        {
            return Result<AboutMeEntity>.Failure(
                Error.NotFound(
                    "USER_NOT_FOUND",
                    "Não é possível criar um perfil para um utilizador inexistente."));
        }

        bool alreadyExists = await _unitOfWork.AboutMe
            .ExistsByUserIdAsync(command.UserId);

        if (alreadyExists)
        {
            return Result<AboutMeEntity>.Failure(
                Error.Conflict(
                    "PROFILE_ALREADY_EXISTS",
                    "Este utilizador já possui um perfil 'Sobre Mim'."));
        }

        Result<AboutMeEntity> createResult =
            AboutMeEntity.Create(
                command.UserId,
                command.Bio ?? string.Empty,
                command.ProfileImageUrl ?? string.Empty,
                command.YearsOfExperience,
                command.LinkedIn,
                command.Instagram,
                command.X,
                command.Facebook);

        if (!createResult.IsSuccessful)
        {
            return Result<AboutMeEntity>.Failure(
                createResult.Error);
        }

        AboutMeEntity profile = createResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                Result addResult = await _unitOfWork.AboutMe
                    .AddAsync(profile);

                if (!addResult.IsSuccessful)
                {
                    return Result<AboutMeEntity>.Failure(
                        addResult.Error);
                }

                return Result<AboutMeEntity>.Success(profile);
            },
            "Não foi possível criar o perfil 'Sobre Mim'.");
    }
}
