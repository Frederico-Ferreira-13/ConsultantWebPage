
using ConsultantWebPage.API.Contracts.Requests.CategoryType;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.CategoryType.Commands.CreateCategoryType;
using ConsultantWebPage.Application.UseCases.CategoryType.Commands.UpdateCategoryType;
using ConsultantWebPage.Application.UseCases.CategoryType.Commands.DeleteCategoryType;
using ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetAllCategoryTypes;
using ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetCategoryTypeById;
using ConsultantWebPage.Application.UseCases.CategoryType.Queries.GetCategoryTypeByName;
using ConsultantWebPage.Application.UseCases.CategoryType.Mappings;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CategoryTypeEntity =
    ConsultantWebPage.Domain.Entities.CategoryType;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// os endpoints de gestão dos tipos de categorias.
///
/// Utilizo Queries para consultar os tipos existentes
/// e Commands para criar, atualizar ou eliminar.
///
/// Delego as regras de negócio aos handlers da Application
/// e converto as entidades em DTOs antes da resposta.
///
/// Permito consultas públicas, mas reservo as alterações
/// ao catálogo global aos administradores.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CategoryTypeController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllCategoryTypesQuery,
        Result<IEnumerable<CategoryTypeEntity>>> _getAll;

    private readonly IQueryHandler<
        GetCategoryTypeByIdQuery,
        Result<CategoryTypeEntity>> _getById;

    private readonly IQueryHandler<
        GetCategoryTypeByNameQuery,
        Result<CategoryTypeEntity>> _getByName;

    private readonly ICommandHandler<
        CreateCategoryTypeCommand,
        Result<CategoryTypeEntity>> _create;

    private readonly ICommandHandler<
        UpdateCategoryTypeCommand,
        Result<CategoryTypeEntity>> _update;

    private readonly ICommandHandler<
        DeleteCategoryTypeCommand,
        Result> _delete;

    public CategoryTypeController(
        IQueryHandler<
            GetAllCategoryTypesQuery,
            Result<IEnumerable<CategoryTypeEntity>>> getAll,

        IQueryHandler<
            GetCategoryTypeByIdQuery,
            Result<CategoryTypeEntity>> getById,

        IQueryHandler<
            GetCategoryTypeByNameQuery,
            Result<CategoryTypeEntity>> getByName,

        ICommandHandler<
            CreateCategoryTypeCommand,
            Result<CategoryTypeEntity>> create,

        ICommandHandler<
            UpdateCategoryTypeCommand,
            Result<CategoryTypeEntity>> update,

        ICommandHandler<
            DeleteCategoryTypeCommand,
            Result> delete)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByName = getByName
            ?? throw new ArgumentNullException(nameof(getByName));

        _create = create
            ?? throw new ArgumentNullException(nameof(create));

        _update = update
            ?? throw new ArgumentNullException(nameof(update));

        _delete = delete
            ?? throw new ArgumentNullException(nameof(delete));
    }

    /// <summary>
    /// Consulta todos os tipos de categorias disponíveis.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllCategoryTypesQuery();

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!
            .Select(type => type.ToResponseDto())
            .OrderBy(type => type.TypeName)
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Consulta um tipo de categoria pelo identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryTypeByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Pesquisa um tipo de categoria pelo nome.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("search")]
    public async Task<IActionResult> GetByName(
        [FromQuery] string? name,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest(new
            {
                code = ErrorCodes.Input.Missing,
                message = "O nome para pesquisa é obrigatório."
            });
        }

        var query = new GetCategoryTypeByNameQuery(
            name.Trim());

        var result = await _getByName.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Cria um novo tipo de categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCategoryTypeCommand(
            request.TypeName);

        var result = await _create.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!.ToResponseDto();

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.CategoryTypeId },
            response);
    }

    /// <summary>
    /// Atualiza o nome de um tipo de categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateCategoryTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCategoryTypeCommand(
            id,
            request.TypeName);

        var result = await _update.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Elimina um tipo de categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryTypeCommand(id);

        var result = await _delete.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
