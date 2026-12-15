using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyVisits.DTOs;
using ConsultantWebPage.Application.UseCases.PropertyVisits.Queries.GetPropertyVisits;
using ConsultantWebPage.Application.UseCases.PropertyVisits.Commands.ConfirmPropertyVisit;
using ConsultantWebPage.Application.UseCases.PropertyVisits.Commands.RejectPropertyVisit;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConsultantWebPage.API.Extensions;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Permite ao administrador gerir
/// as solicitações de visitas aos imóveis.
///
/// Responsabilidades:
/// - Consultar as solicitações recebidas.
/// - Confirmar visitas pendentes.
/// - Rejeitar visitas pendentes.
///
/// As regras de negócio permanecem
/// na Application e no Domain.
/// </summary>
 
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public class PropertyVisitsController : ControllerBase
{
    private readonly IQueryHandler<
        GetPropertyVisitsQuery,
        Result<PropertyVisitListResponseDto>> _getVisits;

    private readonly ICommandHandler<
        ConfirmPropertyVisitCommand,
        Result> _confirmVisit;

    private readonly ICommandHandler<
        RejectPropertyVisitCommand,
        Result> _rejectVisit;
    
    public PropertyVisitsController(
        IQueryHandler<
            GetPropertyVisitsQuery,
            Result<PropertyVisitListResponseDto>> getVisits,
        ICommandHandler<
            ConfirmPropertyVisitCommand,
            Result> confirmVisit,
        ICommandHandler<
            RejectPropertyVisitCommand,
            Result> rejectVisit)
    {
        _getVisits = getVisits
            ?? throw new ArgumentNullException(nameof(getVisits));

        _confirmVisit = confirmVisit
            ?? throw new ArgumentNullException(nameof(confirmVisit));

        _rejectVisit = rejectVisit
            ?? throw new ArgumentNullException(nameof(rejectVisit));
    }

    [HttpGet]
    public async Task<IActionResult> GetVisits(
        [FromQuery] string status = "Pending",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPropertyVisitsQuery(
            status,
            page,
            pageSize);

        var result = await _getVisits.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    [HttpPatch("{id:int}/confirm")]
    public async Task<IActionResult> ConfirmVisit(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmPropertyVisitCommand(id);

        var result = await _confirmVisit.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = "Visita confirmada com sucesso."
        });
    }

    [HttpPatch("{id:int}/reject")]
    public async Task<IActionResult> RejectVisit(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new RejectPropertyVisitCommand(id);

        var result = await _rejectVisit.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = "Solicitação de visita rejeitada."
        });
    }
}