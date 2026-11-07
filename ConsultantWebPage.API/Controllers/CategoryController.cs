using ConsultantWebPage.API.Contracts.Requests.Categories;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Category.Commands.CreateCategory;
using ConsultantWebPage.Application.UseCases.Category.Commands.UpdateCategory;
using ConsultantWebPage.Application.UseCases.Category.Commands.DeleteCategory;
using ConsultantWebPage.Application.UseCases.Category.Queries.GetRootCategories;
using ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryById;
using ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryByName;
using ConsultantWebPage.Application.UseCases.Category.Queries.GetCategoryWithSubs;
using ConsultantWebPage.Application.UseCases.Category.Mappings;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CategoryEntity = ConsultantWebPage.Domain.Entities.Category;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// os endpoints relacionados com as categorias
/// da plataforma imobiliária.
///
/// Utilizo Queries para consultas e Commands
/// para criar, atualizar e eliminar categorias.
///
/// Delego as regras de negócio à Application
/// e devolvo DTOs ao frontend.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CategoryController : ControllerBase
{
    private readonly ICommandHandler<
        CreateCategoryCommand,
        Result<CategoryEntity>> _createCategory;

    private readonly ICommandHandler<
        UpdateCategoryCommand,
        Result<CategoryEntity>> _updateCategory;

    private readonly ICommandHandler<
        DeleteCategoryCommand,
        Result> _deleteCategory;

    private readonly IQueryHandler<
        GetRootCategoriesQuery,
        Result<IEnumerable<CategoryEntity>>> _getRootCategories;

    private readonly IQueryHandler<
        GetCategoryByIdQuery,
        Result<CategoryEntity>> _getById;

    private readonly IQueryHandler<
        GetCategoryByNameQuery,
        Result<CategoryEntity>> _getByName;

    private readonly IQueryHandler<
        GetCategoryWithSubsQuery,
        Result<CategoryEntity>> _getWithSubs;

    public CategoryController(
        ICommandHandler<
            CreateCategoryCommand,
            Result<CategoryEntity>> createCategory,

        ICommandHandler<
            UpdateCategoryCommand,
            Result<CategoryEntity>> updateCategory,

        ICommandHandler<
            DeleteCategoryCommand,
            Result> deleteCategory,

        IQueryHandler<
            GetRootCategoriesQuery,
            Result<IEnumerable<CategoryEntity>>> getRootCategories,

        IQueryHandler<
            GetCategoryByIdQuery,
            Result<CategoryEntity>> getById,

        IQueryHandler<
            GetCategoryByNameQuery,
            Result<CategoryEntity>> getByName,

        IQueryHandler<
            GetCategoryWithSubsQuery,
            Result<CategoryEntity>> getWithSubs)
    {
        _createCategory = createCategory
            ?? throw new ArgumentNullException(nameof(createCategory));

        _updateCategory = updateCategory
            ?? throw new ArgumentNullException(nameof(updateCategory));

        _deleteCategory = deleteCategory
            ?? throw new ArgumentNullException(nameof(deleteCategory));

        _getRootCategories = getRootCategories
            ?? throw new ArgumentNullException(nameof(getRootCategories));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByName = getByName
            ?? throw new ArgumentNullException(nameof(getByName));

        _getWithSubs = getWithSubs
            ?? throw new ArgumentNullException(nameof(getWithSubs));
    }

    /// <summary>
    /// Consulta todas as categorias principais.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("root")]
    public async Task<IActionResult> GetRootCategories(
        CancellationToken cancellationToken)
    {
        var query = new GetRootCategoriesQuery();

        var result = await _getRootCategories.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!
            .Select(category => category.ToResponseDto())
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Consulta uma categoria através do identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Pesquisa uma categoria pelo nome,
    /// tipo e categoria principal.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("by-name/{name}")]
    public async Task<IActionResult> GetByName(
        [FromRoute] string name,
        [FromQuery] int categoryTypeId,
        [FromQuery] int? parentCategoryId,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryByNameQuery(
            name,
            categoryTypeId,
            parentCategoryId);

        var result = await _getByName.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Consulta uma categoria com as suas
    /// subcategorias diretas.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}/with-subs")]
    public async Task<IActionResult> GetCategoryWithSubs(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryWithSubsQuery(id);

        var result = await _getWithSubs.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDtoWithSubs());
    }

    /// <summary>
    /// Cria uma nova categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(
            request.CategoryName,
            request.CategoryTypeId,
            request.ParentCategoryId);

        var result = await _createCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!.ToResponseDto();

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.CategoryId },
            response);
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCategoryCommand(
            id,
            request.CategoryName,
            request.CategoryTypeId,
            request.ParentCategoryId);

        var result = await _updateCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Elimina uma categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryCommand(id);

        var result = await _deleteCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
