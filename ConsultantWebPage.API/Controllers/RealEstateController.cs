using ConsultantWebPage.API.Contracts.Requests.RealEstate;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Application.UseCases.Comments.Commands.CreateComment;
using ConsultantWebPage.Application.UseCases.Comments.Queries.GetCommentsByRealEstate;
using ConsultantWebPage.Application.UseCases.RealEstate.Commands.CreateRealEstate;
using ConsultantWebPage.Application.UseCases.RealEstate.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetAllActivePropertyDetails;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.GetPropertyDetails;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.ImportFromUrl;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchProperties;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.AssignCategoryToProperty;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.RemoveCategoryFromProperty;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Commands.SyncPropertyCategories;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateCategories.Queries.GetCategoriesByProperty;
using ConsultantWebPage.Application.UseCases.RealEstate.Commands.UpdatePropertyStatus;
using ConsultantWebPage.Application.UseCases.RealEstate.Queries.SearchManagementProperties;
using ConsultantWebPage.Application.UseCases.PropertyVisits.Commands.RequestPropertyVisit;
using ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;
using ConsultantWebPage.API.Contracts.Requests.Leads;
using ConsultantWebPage.Application.UseCases.Leads.Commands.CreateLead;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// as operações relacionadas com imóveis.
///
/// Utilizo Queries para consultas, pesquisas
/// e importação de dados externos.
///
/// Utilizo Commands para criar imóveis
/// e gerir comentários e categorias.
///
/// Delego a lógica de negócio à Application
/// e centralizo os erros em ResultExtensions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RealEstateController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllActivePropertyDetailsQuery,
        Result<PagedResult<RealEstateResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetPropertyDetailsQuery,
        Result<RealEstateResponseDto>> _getById;

    private readonly IQueryHandler<
        SearchPropertiesQuery,
        Result<PagedResult<RealEstateResponseDto>>> _search;

    private readonly ICommandHandler<
        CreateRealEstateCommand,
        Result<RealEstateManagementDto>> _create;

    private readonly IQueryHandler<
        ImportFromUrlQuery,
        Result<ImportedPropertyData>> _import;

    private readonly IQueryHandler<
        GetCommentsByRealEstateQuery,
        Result<IEnumerable<Comment>>> _getComments;

    private readonly ICommandHandler<
        CreateCommentCommand,
        Result<Comment>> _createComment;

    private readonly IQueryHandler<
        GetCategoriesByPropertyQuery,
        Result<IReadOnlyList<PropertyCategoryDto>>> _getCategories;

    private readonly ICommandHandler<
        AssignCategoryToPropertyCommand,
        Result> _assignCategory;

    private readonly ICommandHandler<
        RemoveCategoryFromPropertyCommand,
        Result> _removeCategory;

    private readonly ICommandHandler<
        SyncPropertyCategoriesCommand,
        Result> _syncCategories;

    private readonly ICommandHandler<
        UpdatePropertyStatusCommand,
        Result> _updateStatus;

    private readonly IQueryHandler<
        SearchManagementPropertiesQuery,
        Result<PagedResult<RealEstateManagementDto>>> _searchManagement;

    private readonly ICommandHandler<
        RequestPropertyVisitCommand,
        Result<PropertyVisitResponseDto>> _requestPropertyVisit;

    private readonly ICommandHandler<
        CreateLeadCommand, Result> _createLead;

    /// <summary>
    /// Recebo os handlers através de injeção
    /// de dependências.
    /// </summary>
    public RealEstateController(
        IQueryHandler<
            GetAllActivePropertyDetailsQuery,
            Result<PagedResult<RealEstateResponseDto>>> getAll,

        IQueryHandler<
            GetPropertyDetailsQuery,
            Result<RealEstateResponseDto>> getById,

        IQueryHandler<
            SearchPropertiesQuery,
            Result<PagedResult<RealEstateResponseDto>>> search,

        ICommandHandler<
            CreateRealEstateCommand,
            Result<RealEstateManagementDto>> create,

        IQueryHandler<
            ImportFromUrlQuery,
            Result<ImportedPropertyData>> import,

        IQueryHandler<
            GetCommentsByRealEstateQuery,
            Result<IEnumerable<Comment>>> getComments,

        ICommandHandler<
            CreateCommentCommand,
            Result<Comment>> createComment,

        IQueryHandler<
            GetCategoriesByPropertyQuery,
            Result<IReadOnlyList<PropertyCategoryDto>>> getCategories,

        ICommandHandler<
            AssignCategoryToPropertyCommand,
            Result> assignCategory,

        ICommandHandler<
            RemoveCategoryFromPropertyCommand,
            Result> removeCategory,

        ICommandHandler<
            SyncPropertyCategoriesCommand,
            Result> syncCategories,

        ICommandHandler<
            UpdatePropertyStatusCommand,
            Result> updateStatus,
            
        IQueryHandler<
            SearchManagementPropertiesQuery,
            Result<PagedResult<RealEstateManagementDto>>> searchManagement,
        
        ICommandHandler<
            RequestPropertyVisitCommand,
            Result<PropertyVisitResponseDto>> requestPropertyVisit,
        
        ICommandHandler<
            CreateLeadCommand, Result> createLead)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _search = search
            ?? throw new ArgumentNullException(nameof(search));

        _create = create
            ?? throw new ArgumentNullException(nameof(create));

        _import = import
            ?? throw new ArgumentNullException(nameof(import));

        _getComments = getComments
            ?? throw new ArgumentNullException(nameof(getComments));

        _createComment = createComment
            ?? throw new ArgumentNullException(nameof(createComment));

        _getCategories = getCategories
            ?? throw new ArgumentNullException(nameof(getCategories));

        _assignCategory = assignCategory
            ?? throw new ArgumentNullException(nameof(assignCategory));

        _removeCategory = removeCategory
            ?? throw new ArgumentNullException(nameof(removeCategory));

        _syncCategories = syncCategories
            ?? throw new ArgumentNullException(nameof(syncCategories));

        _updateStatus = updateStatus
            ?? throw new ArgumentNullException(nameof(updateStatus));

        _searchManagement = searchManagement
            ?? throw new ArgumentNullException(nameof(searchManagement));

        _requestPropertyVisit = requestPropertyVisit
            ?? throw new ArgumentNullException(
                nameof(requestPropertyVisit));

        _createLead = createLead
            ?? throw new ArgumentNullException(
                nameof(createLead));
    }

    /// <summary>
    /// Consulta os imóveis ativos de determinado
    /// consultor, utilizando paginação.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllRealEstates(
        [FromQuery] int consultantId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine(
            $"[DEBUG CONTROLLER] " +
            $"QueryString={Request.QueryString}, " +
            $"ConsultantId={consultantId}, " +
            $"Page={page}, " +
            $"PageSize={pageSize}");
            
        var query = new GetAllActivePropertyDetailsQuery(
            consultantId,
            page,
            pageSize);

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os detalhes públicos de um imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        [FromQuery] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetPropertyDetailsQuery(
            consultantId,
            id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Pesquisa imóveis por texto, localização,
    /// categoria, preço e número de quartos.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("search")]
    public async Task<IActionResult> SearchProperties(
        [FromQuery] int consultantId,
        [FromQuery] string? searchTerm,
        [FromQuery] int? cityId,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? rooms,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new SearchPropertiesQuery(
            ConsultantId: consultantId,
            SearchTerm: searchTerm,
            CityId: cityId,
            CategoryId: categoryId,
            MinPrice: minPrice,
            MaxPrice: maxPrice,
            Rooms: rooms,
            Page: page,
            PageSize: pageSize);

        var result = await _search.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os imóveis associados
    /// a determinada categoria.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategoryId(
        [FromRoute] int categoryId,
        [FromQuery] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new SearchPropertiesQuery(
            ConsultantId: consultantId,
            CategoryId: categoryId);

        var result = await _search.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo imóvel.
    ///
    /// O CommandHandler deve associar o imóvel
    /// ao consultor autenticado e verificar
    /// as respetivas permissões.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRealEstateRequest request,
        CancellationToken cancellationToken)
    {
        var address = new RealEstateAddressInput(
            request.Street,
            request.Number,
            request.City,
            request.PostalCode,
            request.Country,
            request.Complement);

        var command = new CreateRealEstateCommand(
            request.RealEstateTypeId,
            request.CityId,
            request.Title,
            request.Description,
            request.ThumbnailUrl,
            request.ExternalSourceUrl,
            request.ExternalReferenceId,
            request.Price,
            request.Currency ?? "EUR",
            address,
            request.IsFeatured);

        var result = await _create.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Atualiza o estado de um imóvel.
    ///
    /// Pendente: concluir o respetivo
    /// CommandHandler na Application.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id,
        [FromBody] UpdateStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdatePropertyStatusCommand(
            id,
            request.IsActive);

        var result = await _updateStatus.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }    

    /// <summary>
    /// Permite solicitar o agendamento
    /// de uma visita a um imóvel.
    ///
    /// Pendente: criar o respetivo Use Case.
    /// </summary>
    [Authorize]
    [HttpPost("{id:int}/visit")]
    public async Task<IActionResult> ScheduleVisit(
        [FromRoute] int id,
        [FromBody] ScheduleVisitRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RequestPropertyVisitCommand(
            id,
            request.PreferredDate);

        var result = await _requestPropertyVisit.HandleAsync(
            command,
            cancellationToken);

         if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Consulta os comentários públicos
    /// de determinado imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}/comments")]
    public async Task<IActionResult> GetComments(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCommentsByRealEstateQuery(id);

        var result = await _getComments.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Adiciona um comentário a determinado imóvel.
    ///
    /// A identificação do autor é realizada
    /// pelo CommandHandler.
    /// </summary>
    [Authorize]
    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(
        [FromRoute] int id,
        [FromBody] AddCommentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCommentCommand(
            id,
            request.CommentText,
            null);

        var result = await _createComment.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Consulta as categorias associadas
    /// a determinado imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}/categories")]
    public async Task<IActionResult> GetCategories(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoriesByPropertyQuery(id);

        var result = await _getCategories.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Associa uma categoria a um imóvel.
    ///
    /// O Handler deve verificar se o utilizador
    /// pode modificar o imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost("{id:int}/categories/{categoryId:int}")]
    public async Task<IActionResult> AssignCategory(
        [FromRoute] int id,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        var command = new AssignCategoryToPropertyCommand(
            id,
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
                realEstateId = id,
                categoryId
            });
    }

    /// <summary>
    /// Remove uma categoria de um imóvel.
    ///
    /// O Handler deve verificar as permissões
    /// do utilizador autenticado.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpDelete("{id:int}/categories/{categoryId:int}")]
    public async Task<IActionResult> RemoveCategory(
        [FromRoute] int id,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveCategoryFromPropertyCommand(
            id,
            categoryId);

        var result = await _removeCategory.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Sincroniza todas as categorias
    /// associadas a determinado imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPut("{id:int}/categories")]
    public async Task<IActionResult> SyncCategories(
        [FromRoute] int id,
        [FromBody] RealEstateSyncCategoriesRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SyncPropertyCategoriesCommand(
            id,
            request.CategoryIds);

        var result = await _syncCategories.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Importa os dados de um anúncio externo
    /// sem os guardar na base de dados.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost("import")]
    public async Task<IActionResult> ImportFromUrl(
        [FromBody] ImportPropertyRequest request,
        CancellationToken cancellationToken)
    {
        var query = new ImportFromUrlQuery(
            request.Url);

        var result = await _import.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }


    /// <summary>
    /// Consulta os imóveis associados ao utilizador
    /// autenticado para a área de gestão.
    ///
    /// Ao contrário da pesquisa pública,
    /// permite devolver imóveis ativos e inativos.
    ///
    /// O Handler determina o âmbito da consulta
    /// e valida as permissões do utilizador.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet("management")]
    public async Task<IActionResult> GetManagementProperties(
        [FromQuery] string? searchTerm,
        [FromQuery] int? cityId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new SearchManagementPropertiesQuery(
            SearchTerm: searchTerm,
            CityId: cityId,
            Status: status,
            Page: page,
            PageSize: pageSize);

        var result = await _searchManagement.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    [AllowAnonymous]
    [HttpPost("{id:int}/information")]
    public async Task<IActionResult> RequestInformation(
        [FromRoute] int id,
        [FromBody] CreateLeadRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateLeadCommand(
            id,
            null,
            request.ClientName,
            request.Email,
            request.Phone,
            request.Message
        );

        var result = await _createLead.HandleAsync(
            command,
            cancellationToken
        );

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        return Ok(new
        {
            message = result.Message
        });
    }
}