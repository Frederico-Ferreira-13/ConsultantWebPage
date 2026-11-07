using ConsultantWebPage.API.Contracts.Requests.RealEstateCategories;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.AssignCategoryToProperty;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.RemoveCategoryFromProperty;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.SyncPropertyCategories;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetCategoriesByProperty;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetPropertiesByCategory;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.IsPropertyInCategory;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir
/// as associações entre imóveis e categorias.
///
/// Utilizo Queries para consultar as categorias
/// associadas aos imóveis e pesquisar imóveis
/// através das respetivas categorias.
///
/// Utilizo Commands para associar, remover
/// e sincronizar as categorias dos imóveis.
///
/// Delego as regras de negócio à Application
/// e utilizo ResultExtensions para converter
/// os erros em respostas HTTP.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RealEstateCategoriesController : ControllerBase
{
    private readonly IQueryHandler<
        GetCategoriesByPropertyQuery,
        Result<IReadOnlyList<PropertyCategoryDto>>> _getByProperty;

    private readonly IQueryHandler<
        GetPropertiesByCategoryQuery,
        Result<IReadOnlyList<RealEstateResponseDto>>> _getByCategory;

    private readonly IQueryHandler<
        IsPropertyInCategoryQuery,
        Result<bool>> _checkAssignment;

    private readonly ICommandHandler<
        AssignCategoryToPropertyCommand,
        Result> _assignCategory;

    private readonly ICommandHandler<
        SyncPropertyCategoriesCommand,
        Result> _syncCategories;

    private readonly ICommandHandler<
        RemoveCategoryFromPropertyCommand,
        Result> _removeCategory;

    /// <summary>
    /// Recebo os handlers através do sistema
    /// de injeção de dependências.
    /// </summary>
    public RealEstateCategoriesController(
        IQueryHandler<
            GetCategoriesByPropertyQuery,
            Result<IReadOnlyList<PropertyCategoryDto>>> getByProperty,

        IQueryHandler<
            GetPropertiesByCategoryQuery,
            Result<IReadOnlyList<RealEstateResponseDto>>> getByCategory,

        IQueryHandler<
            IsPropertyInCategoryQuery,
            Result<bool>> checkAssignment,

        ICommandHandler<
            AssignCategoryToPropertyCommand,
            Result> assignCategory,

        ICommandHandler<
            SyncPropertyCategoriesCommand,
            Result> syncCategories,

        ICommandHandler<
            RemoveCategoryFromPropertyCommand,
            Result> removeCategory)
    {
        _getByProperty = getByProperty
            ?? throw new ArgumentNullException(nameof(getByProperty));

        _getByCategory = getByCategory
            ?? throw new ArgumentNullException(nameof(getByCategory));

        _checkAssignment = checkAssignment
            ?? throw new ArgumentNullException(nameof(checkAssignment));

        _assignCategory = assignCategory
            ?? throw new ArgumentNullException(nameof(assignCategory));

        _syncCategories = syncCategories
            ?? throw new ArgumentNullException(nameof(syncCategories));

        _removeCategory = removeCategory
            ?? throw new ArgumentNullException(nameof(removeCategory));
    }

    /// <summary>
    /// Consulta as categorias associadas
    /// a determinado imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}")]
    public async Task<IActionResult> GetCategoriesByProperty(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoriesByPropertyQuery(
            realEstateId);

        var result = await _getByProperty.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os imóveis de determinado consultor
    /// associados a uma categoria.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("category/{categoryId:int}/properties")]
    public async Task<IActionResult> GetPropertiesByCategory(
        [FromRoute] int categoryId,
        [FromQuery] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetPropertiesByCategoryQuery(
            consultantId,
            categoryId);

        var result = await _getByCategory.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Verifica se determinado imóvel
    /// está associado a uma categoria.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}/category/{categoryId:int}/exists")]
    public async Task<IActionResult> CheckCategoryAssignment(
        [FromRoute] int realEstateId,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        var query = new IsPropertyInCategoryQuery(
            realEstateId,
            categoryId);

        var result = await _checkAssignment.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            isAssigned = result.Value
        });
    }

    /// <summary>
    /// Associa uma categoria a determinado imóvel.
    /// Apenas administradores podem executar
    /// esta operação.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("property/{realEstateId:int}/category/{categoryId:int}")]
    public async Task<IActionResult> AssignCategory(
        [FromRoute] int realEstateId,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        var command = new AssignCategoryToPropertyCommand(
            realEstateId,
            categoryId);

        var result = await _assignCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                realEstateId,
                categoryId
            });
    }

    /// <summary>
    /// Sincroniza as categorias de um imóvel.
    ///
    /// O CommandHandler é responsável
    /// por adicionar e remover associações
    /// conforme os identificadores recebidos.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("property/{realEstateId:int}/sync")]
    public async Task<IActionResult> SyncCategories(
        [FromRoute] int realEstateId,
        [FromBody] SyncCategoriesRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SyncPropertyCategoriesCommand(
            realEstateId,
            request.CategoryIds);

        var result = await _syncCategories.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Remove a associação entre
    /// um imóvel e uma categoria.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("property/{realEstateId:int}/category/{categoryId:int}")]
    public async Task<IActionResult> RemoveCategory(
        [FromRoute] int realEstateId,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveCategoryFromPropertyCommand(
            realEstateId,
            categoryId);

        var result = await _removeCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
