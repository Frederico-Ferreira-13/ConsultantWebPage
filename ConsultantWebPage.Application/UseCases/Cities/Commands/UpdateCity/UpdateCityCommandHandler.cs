using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Cities.Commands.UpdateCity;

/// <summary>
/// Criei este handler para atualizar
/// as informações de uma cidade.
///
/// Verifico a existência do registo,
/// valido os novos dados
/// e impeço duplicados no catálogo.
///
/// Utilizo o método Update da entidade
/// para aplicar as regras do Domain.
/// </summary>
public class UpdateCityCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateCityCommand, Result>
{
    public UpdateCityCommandHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    /// <summary>
    /// Defini este método para atualizar
    /// o nome e o distrito de uma cidade.
    /// </summary>
    public async Task<Result> HandleAsync(
        UpdateCityCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        if (command.CityId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador da cidade é inválido."));
        }

        var existingResult = await _unitOfWork.Cities
            .GetByIdAsync(command.CityId);

        if (!existingResult.IsSuccessful)
        {
            return Result.Failure(existingResult.Error);
        }

        City cityToUpdate = existingResult.Value!;

        // Valido os novos dados sem alterar
        // imediatamente a entidade persistida.
        var validationResult = City.Create(
            command.CityName,
            command.DistrictName);

        if (!validationResult.IsSuccessful)
        {
            return Result.Failure(validationResult.Error);
        }

        City validatedCity = validationResult.Value!;

        // Procuro outra cidade com o mesmo nome
        // e distrito, usando o método real
        // disponibilizado pelo ICityRepository.
        var duplicateResult = await _unitOfWork.Cities
            .GetByNameAndDistrictAsync(
                validatedCity.CityName,
                validatedCity.DistrictName);

        if (duplicateResult.IsSuccessful)
        {
            if (duplicateResult.Value!.CityId != command.CityId)
            {
                return Result.Failure(
                    Error.Conflict(
                        ErrorCodes.Common.AlreadyExists,
                        "Já existe outra cidade com este nome " +
                        "no distrito indicado."));
            }
        }
        else if (duplicateResult.Error.Type != ErrorType.NotFound)
        {
            return Result.Failure(duplicateResult.Error);
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var updateResult = cityToUpdate.Update(
                    validatedCity.CityName,
                    validatedCity.DistrictName);

                if (!updateResult.IsSuccessful)
                {
                    return Result.Failure(updateResult.Error);
                }

                var repositoryResult = await _unitOfWork.Cities
                    .UpdateAsync(cityToUpdate);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result.Failure(repositoryResult.Error);
                }

                return Result.Success(
                    "Cidade atualizada com sucesso.");
            },
            "Erro ao atualizar a cidade.");
    }
}
