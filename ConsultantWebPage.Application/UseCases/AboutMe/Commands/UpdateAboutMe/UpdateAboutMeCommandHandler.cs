using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using AboutMeEntity = ConsultantWebPage.Domain.Entities.AboutMe;

namespace ConsultantWebPage.Application.UseCases.AboutMe.Commands.UpdateAboutMe;

/// <summary>
/// Criei este handler para atualizar
/// o perfil profissional de um consultor.
///
/// Procuro o perfil através do UserId
/// e utilizo o método Update da entidade
/// para validar e modificar os dados.
///
/// Coordeno a persistência através
/// do UnitOfWork e da classe
/// TransactionalHandlerBase.
/// </summary>
public class UpdateAboutMeCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateAboutMeCommand, Result<AboutMeEntity>>
{
    /// <summary>
    /// Criei este construtor para receber
    /// a unidade de trabalho utilizada
    /// nas operações de persistência.
    /// </summary>
    public UpdateAboutMeCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para procurar,
    /// validar e atualizar o perfil Sobre Mim.
///
/// Preservo os erros de consulta
/// e de validação do Domain.
///
/// Quando a atualização é válida,
/// confirmo a operação numa transação.
/// </summary>
    public async Task<Result<AboutMeEntity>> HandleAsync(
        UpdateAboutMeCommand command,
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

        Result<AboutMeEntity> existingResult =
            await _unitOfWork.AboutMe.GetByUserIdAsync(
                command.UserId);

        if (!existingResult.IsSuccessful)
        {
            return Result<AboutMeEntity>.Failure(
                existingResult.Error);
        }

        AboutMeEntity existingProfile =
            existingResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                Result updateResult = existingProfile.Update(
                    command.Bio ?? string.Empty,
                    command.ProfileImageUrl ?? string.Empty,
                    command.YearsOfExperience,
                    command.LinkedIn,
                    command.Instagram,
                    command.X,
                    command.Facebook);

                if (!updateResult.IsSuccessful)
                {
                    return Result<AboutMeEntity>.Failure(
                        updateResult.Error);
                }

                Result repositoryResult =
                    await _unitOfWork.AboutMe.UpdateAsync(
                        existingProfile);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result<AboutMeEntity>.Failure(
                        repositoryResult.Error);
                }

                return Result<AboutMeEntity>.Success(
                    existingProfile);
            },
            "Não foi possível atualizar o perfil 'Sobre Mim'.");
    }
}
