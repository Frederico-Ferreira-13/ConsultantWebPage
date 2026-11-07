using ConsultantWebPage.API.Contracts.Requests.City;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Cities.Commands.CreateCity;
using ConsultantWebPage.Application.UseCases.Cities.Commands.UpdateCity;
using ConsultantWebPage.Application.UseCases.Cities.Queries.GetCityById;
using ConsultantWebPage.Application.UseCases.Cities.Queries.GetCityByName;
using ConsultantWebPage.Application.UseCases.Cities.Queries.GetByDistrict;
using ConsultantWebPage.Application.UseCases.Cities.Queries.GetAllCities;
using ConsultantWebPage.Application.UseCases.Cities.Queries.GetAllDistricts;
using ConsultantWebPage.Application.UseCases.Cities.Mappings;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CityEntity = ConsultantWebPage.Domain.Entities.City;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// os endpoints relacionados com as cidades
/// e os distritos da plataforma imobiliária.
///
/// Utilizo Queries para consultar dados geográficos
/// e Commands para criar e atualizar cidades.
///
/// Delego as regras de negócio à Application
/// e devolvo DTOs em vez de entidades do Domain.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CitiesController : ControllerBase
{
    private readonly ICommandHandler<
        CreateCityCommand,
        Result<CityEntity>> _createCity;

    private readonly ICommandHandler<
        UpdateCityCommand,
        Result> _updateCity;

    private readonly IQueryHandler<
        GetCityByIdQuery,
        Result<CityEntity>> _getById;

    private readonly IQueryHandler<
        GetCityByNameQuery,
        Result<CityEntity>> _getByName;

    private readonly IQueryHandler<
        GetByDistrictQuery,
        Result<IEnumerable<CityEntity>>> _getByDistrict;

    private readonly IQueryHandler<
        GetAllCitiesQuery,
        Result<IEnumerable<CityEntity>>> _getAllCities;

    private readonly IQueryHandler<
        GetAllDistrictsQuery,
        Result<IEnumerable<string>>> _getAllDistricts;

    public CitiesController(
        ICommandHandler<
            CreateCityCommand,
            Result<CityEntity>> createCity,

        ICommandHandler<
            UpdateCityCommand,
            Result> updateCity,

        IQueryHandler<
            GetCityByIdQuery,
            Result<CityEntity>> getById,

        IQueryHandler<
            GetCityByNameQuery,
            Result<CityEntity>> getByName,

        IQueryHandler<
            GetByDistrictQuery,
            Result<IEnumerable<CityEntity>>> getByDistrict,

        IQueryHandler<
            GetAllCitiesQuery,
            Result<IEnumerable<CityEntity>>> getAllCities,

        IQueryHandler<
            GetAllDistrictsQuery,
            Result<IEnumerable<string>>> getAllDistricts)
    {
        _createCity = createCity
            ?? throw new ArgumentNullException(nameof(createCity));

        _updateCity = updateCity
            ?? throw new ArgumentNullException(nameof(updateCity));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByName = getByName
            ?? throw new ArgumentNullException(nameof(getByName));

        _getByDistrict = getByDistrict
            ?? throw new ArgumentNullException(nameof(getByDistrict));

        _getAllCities = getAllCities
            ?? throw new ArgumentNullException(nameof(getAllCities));

        _getAllDistricts = getAllDistricts
            ?? throw new ArgumentNullException(nameof(getAllDistricts));
    }

    /// <summary>
    /// Consulta todas as cidades disponíveis.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllCitiesQuery();

        var result = await _getAllCities.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!
            .Select(city => city.ToResponseDto())
            .OrderBy(city => city.CityName)
            .ThenBy(city => city.DistrictName)
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Consulta uma cidade pelo identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCityByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Pesquisa uma cidade pelo nome e distrito.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("search")]
    public async Task<IActionResult> GetByName(
        [FromQuery] string? name,
        [FromQuery] string? districtName,
        CancellationToken cancellationToken)
    {
        var query = new GetCityByNameQuery(
            name ?? string.Empty,
            districtName ?? string.Empty);

        var result = await _getByName.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Consulta as cidades de um distrito.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("district/{districtName}")]
    public async Task<IActionResult> GetByDistrict(
        [FromRoute] string districtName,
        CancellationToken cancellationToken)
    {
        var query = new GetByDistrictQuery(districtName);

        var result = await _getByDistrict.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!
            .Select(city => city.ToResponseDto())
            .OrderBy(city => city.CityName)
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Consulta a lista de distritos existentes.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("districts")]
    public async Task<IActionResult> GetAllDistricts(
        CancellationToken cancellationToken)
    {
        var query = new GetAllDistrictsQuery();

        var result = await _getAllDistricts.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma cidade no catálogo global.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCityRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCityCommand(
            request.CityName,
            request.DistrictName);

        var result = await _createCity.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!.ToResponseDto();

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.CityId },
            response);
    }

    /// <summary>
    /// Atualiza uma cidade existente.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateCityRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCityCommand(
            id,
            request.CityName,
            request.DistrictName);

        var result = await _updateCity.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = result.Message
        });
    }
}
