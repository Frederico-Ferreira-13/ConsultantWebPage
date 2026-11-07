using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Cities.Commands.CreateCity;

public class CreateCityCommandHandler
    : TransactionalHandlerBase, ICommandHandler<CreateCityCommand, Result<City>>
{
    public CreateCityCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<Result<City>> HandleAsync(
        CreateCityCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Valido e normalizo os dados
        // através do factory method do Domain.
        var createResult = City.Create(
            command.CityName,
            command.DistrictName);

        if (!createResult.IsSuccessful)
        {
            return Result<City>.Failure(createResult.Error);
        }

        City city = createResult.Value!;

        // Verifico a combinação de cidade e distrito,
        // em vez de verificar apenas o nome.
        var existsResult = await _unitOfWork.Cities
            .ExistsByNameAndDistrictAsync(
                city.CityName,
                city.DistrictName);

        if (!existsResult.IsSuccessful)
        {
            return Result<City>.Failure(existsResult.Error);
        }

        if (existsResult.Value is true)
        {
            return Result<City>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Já existe uma cidade com este nome " +
                    "no distrito indicado."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var addResult = await _unitOfWork.Cities
                    .AddAsync(city);

                if (!addResult.IsSuccessful)
                {
                    return Result<City>.Failure(addResult.Error);
                }

                return Result<City>.Success(city);
            },
            "Erro ao criar a cidade.");
    }
}
