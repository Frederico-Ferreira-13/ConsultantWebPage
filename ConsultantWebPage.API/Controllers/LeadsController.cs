using ConsultantWebPage.API.Contracts.Requests.Leads;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Leads.Commands.AssignLead;
using ConsultantWebPage.Application.UseCases.Leads.Commands.CreateLead;
using ConsultantWebPage.Application.UseCases.Leads.Commands.UpdateLeadStatus;
using ConsultantWebPage.Application.UseCases.Leads.DTOs;
using ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadById;
using ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadsByConsultant;
using ConsultantWebPage.Application.UseCases.Leads.Queries.GetAllLeads;
using ConsultantWebPage.Application.UseCases.Leads.Queries.GetLeadAssignmentHistory;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os pedidos de contacto
/// enviados pelos visitantes aos consultores imobiliários.
///
/// Utilizo Commands para criar, atualizar e atribuir Leads
/// e Queries para consultar os pedidos existentes.
///
/// Delego as regras de negócio e as verificações
/// de acesso aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class LeadsController : ControllerBase
{
    private readonly ICommandHandler<
        CreateLeadCommand,
        Result> _createLead;

    private readonly ICommandHandler<
        UpdateLeadStatusCommand,
        Result> _updateStatus;

    private readonly ICommandHandler<
        AssignLeadCommand,
        Result> _assignLead;

    private readonly IQueryHandler<
        GetLeadByIdQuery,
        Result<LeadResponseDto>> _getById;

    private readonly IQueryHandler<
        GetLeadsByConsultantQuery,
        Result<IReadOnlyList<LeadResponseDto>>> _getByConsultant;

    private readonly IQueryHandler<
        GetAllLeadsQuery,
        Result<IReadOnlyList<LeadResponseDto>>> _getAllLeads;

    private readonly IQueryHandler<
        GetLeadAssignmentHistoryQuery,
        Result<IReadOnlyList<LeadAssignmentHistoryResponseDto>>>
            _getLeadAssignmentHistory;

    public LeadsController(
        ICommandHandler<CreateLeadCommand, Result> createLead,
        ICommandHandler<UpdateLeadStatusCommand, Result> updateStatus,
        ICommandHandler<AssignLeadCommand, Result> assignLead,
        IQueryHandler<GetLeadByIdQuery, Result<LeadResponseDto>> getById,
        IQueryHandler<GetLeadsByConsultantQuery,
            Result<IReadOnlyList<LeadResponseDto>>> getByConsultant,
        IQueryHandler<GetAllLeadsQuery,
            Result<IReadOnlyList<LeadResponseDto>>> getAllLeads,
        IQueryHandler<GetLeadAssignmentHistoryQuery,
            Result<IReadOnlyList<LeadAssignmentHistoryResponseDto>>> getLeadAssignmentHistory)
    {
        _createLead = createLead
            ?? throw new ArgumentNullException(nameof(createLead));

        _updateStatus = updateStatus
            ?? throw new ArgumentNullException(nameof(updateStatus));

        _assignLead = assignLead
            ?? throw new ArgumentNullException(nameof(assignLead));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByConsultant = getByConsultant
            ?? throw new ArgumentNullException(nameof(getByConsultant));

        _getAllLeads = getAllLeads
            ?? throw new ArgumentNullException(nameof(getAllLeads));

        _getLeadAssignmentHistory = getLeadAssignmentHistory
            ?? throw new ArgumentNullException(nameof(getLeadAssignmentHistory));
    }

    /// <summary>
    /// Consulta as Leads associadas a um consultor.
    /// O Handler verifica se o utilizador tem acesso.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet("consultant/{consultantId:int}")]
    public async Task<IActionResult> GetByConsultant(
        [FromRoute] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetLeadsByConsultantQuery(
            consultantId);

        var result = await _getByConsultant.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os detalhes de uma Lead pelo identificador.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetLeadByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Recebe um novo pedido de contacto de um visitante.
    /// Não exige autenticação.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateLeadRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateLeadCommand(
            request.RealEstateId,
            request.ConsultantId,
            request.ClientName,
            request.Email,
            request.Phone,
            request.Message);

        var result = await _createLead.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = result.Message
        });
    }

    /// <summary>
    /// Atualiza o estado de uma Lead.
    /// Permite acesso a administradores e consultores autorizados.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id,
        [FromBody] LeadUpdateStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateLeadStatusCommand(
            id,
            request.NewStatus);

        var result = await _updateStatus.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Atribui uma Lead a um consultor.
    /// Apenas administradores podem executar esta operação.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/assign")]
    public async Task<IActionResult> AssignConsultant(
        [FromRoute] int id,
        [FromBody] LeadAssignRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AssignLeadCommand(
            id,
            request.ConsultantId);

        var result = await _assignLead.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("all")]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllLeadsQuery();

        var result = await _getAllLeads.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        return Ok(result.Value);
    }

    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet("{id:int}/assignment-history")]
    public async Task<IActionResult> GetAssignmentHistory(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetLeadAssignmentHistoryQuery(id);

        var result =
            await _getLeadAssignmentHistory.HandleAsync(
                query,
                cancellationToken
            );

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        return Ok(result.Value);
    }
}
