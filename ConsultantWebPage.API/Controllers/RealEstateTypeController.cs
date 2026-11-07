using ConsultantWebPage.API.Contracts.Requests.RealEstateTypes;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateType.Commands.CreateRealEstateType;
using ConsultantWebPage.Application.UseCases.RealEstateType.Commands.DeleteRealEstateType;
using ConsultantWebPage.Application.UseCases.RealEstateType.Commands.UpdateRealEstateType;
using ConsultantWebPage.Application.UseCases.RealEstateType.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateType.Queries.CheckTypeNameExists;
using ConsultantWebPage.Application.UseCases.RealEstateType.Queries.GetAllRealEstateTypes;
using ConsultantWebPage.Application.UseCases.RealEstateType.Queries.GetRealEstateTypeById;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir
/// os tipos de imóveis disponíveis na plataforma.
///
/// Utilizo Queries para consultar os tipos existentes
/// e verificar se determinado nome já está registado.
///
/// Utilizo Commands para criar, atualizar
/// e eliminar tipos de imóveis.
///
/// Delego as regras de negócio à Application
/// e utilizo ResultExtensions para converter
/// os erros em respostas HTTP.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RealEstateTypeController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllRealEstateTypesQuery,
        Result<IReadOnlyList<RealEstateTypeResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetRealEstateTypeByIdQuery,
        Result<RealEstateTypeResponseDto>> _getById;

    private readonly IQueryHandler<
        CheckTypeNameExistsQuery,
        Result<bool>> _checkNameExists;

    private readonly ICommandHandler<
        CreateRealEstateTypeCommand,
        Result<RealEstateTypeResponseDto>> _create;

    private readonly ICommandHandler<
        UpdateRealEstateTypeCommand,
        Result<RealEstateTypeResponseDto>> _update;

    private readonly ICommandHandler<
        DeleteRealEstateTypeCommand,
        Result> _delete;

    /// <summary>
    /// Recebo os handlers através
    /// de injeção de dependências.
    /// </summary>
    public RealEstateTypeController(
        IQueryHandler<
            GetAllRealEstateTypesQuery,
            Result<IReadOnlyList<RealEstateTypeResponseDto>>> getAll,

        IQueryHandler<
            GetRealEstateTypeByIdQuery,
            Result<RealEstateTypeResponseDto>> getById,

        IQueryHandler<
            CheckTypeNameExistsQuery,
            Result<bool>> checkNameExists,

        ICommandHandler<
            CreateRealEstateTypeCommand,
            Result<RealEstateTypeResponseDto>> create,

        ICommandHandler<
            UpdateRealEstateTypeCommand,
            Result<RealEstateTypeResponseDto>> update,

        ICommandHandler<
            DeleteRealEstateTypeCommand,
            Result> delete)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _checkNameExists = checkNameExists
            ?? throw new ArgumentNullException(nameof(checkNameExists));

        _create = create
            ?? throw new ArgumentNullException(nameof(create));

        _update = update
            ?? throw new ArgumentNullException(nameof(update));

        _delete = delete
            ?? throw new ArgumentNullException(nameof(delete));
    }

    /// <summary>
    /// Consulta todos os tipos de imóveis disponíveis.
    ///
    /// Permito acesso público porque estes tipos
    /// são utilizados nos filtros do website.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllRealEstateTypesQuery();

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta um tipo de imóvel pelo identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetRealEstateTypeByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Verifica se já existe um tipo de imóvel
    /// com o nome indicado.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("exists")]
    public async Task<IActionResult> CheckNameExists(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var query = new CheckTypeNameExistsQuery(name);

        var result = await _checkNameExists.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            exists = result.Value
        });
    }

    /// <summary>
    /// Cria um novo tipo de imóvel.
    ///
    /// Apenas administradores e consultores
    /// podem executar esta operação.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] RealEstateTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRealEstateTypeCommand(
            request.TypeName);

        var result = await _create.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!;

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id = response.RealEstateTypeId
            },
            response);
    }

    /// <summary>
    /// Atualiza o nome de um tipo de imóvel existente.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] RealEstateTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRealEstateTypeCommand(
            id,
            request.TypeName);

        var result = await _update.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Elimina um tipo de imóvel existente.
    ///
    /// O CommandHandler deve verificar
    /// se existem imóveis dependentes.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRealEstateTypeCommand(id);

        var result = await _delete.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
