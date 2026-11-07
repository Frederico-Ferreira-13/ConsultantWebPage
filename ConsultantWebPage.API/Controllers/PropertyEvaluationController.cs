
using ConsultantWebPage.API.Contracts.Requests.PropertyEvaluations;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.DeleteEvaluation;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.RequestEvaluation;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Commands.UpdateEvaluationStatus;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetAllEvaluations;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetEvaluationDetails;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetPendingEvaluations;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os pedidos
/// de avaliação de imóveis da plataforma.
///
/// Utilizo Queries para consultar avaliações
/// e Commands para criar pedidos, atualizar
/// estados e eliminar avaliações.
///
/// Delego as regras de negócio à Application
/// e utilizo ResultExtensions para converter
/// os erros em respostas HTTP.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class PropertyEvaluationController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllEvaluationsQuery,
        Result<IReadOnlyList<PropertyEvaluationResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetEvaluationDetailsQuery,
        Result<PropertyEvaluationResponseDto>> _getById;

    private readonly IQueryHandler<
        GetPendingEvaluationsQuery,
        Result<IReadOnlyList<PropertyEvaluationResponseDto>>> _getPending;

    private readonly ICommandHandler<
        RequestEvaluationCommand,
        Result> _create;

    private readonly ICommandHandler<
        UpdateEvaluationStatusCommand,
        Result> _updateStatus;

    private readonly ICommandHandler<
        DeleteEvaluationCommand,
        Result> _delete;

    /// <summary>
    /// Recebo os handlers através de injeção
    /// de dependências.
    /// </summary>
    public PropertyEvaluationController(
        IQueryHandler<
            GetAllEvaluationsQuery,
            Result<IReadOnlyList<PropertyEvaluationResponseDto>>> getAll,

        IQueryHandler<
            GetEvaluationDetailsQuery,
            Result<PropertyEvaluationResponseDto>> getById,

        IQueryHandler<
            GetPendingEvaluationsQuery,
            Result<IReadOnlyList<PropertyEvaluationResponseDto>>> getPending,

        ICommandHandler<
            RequestEvaluationCommand,
            Result> create,

        ICommandHandler<
            UpdateEvaluationStatusCommand,
            Result> updateStatus,

        ICommandHandler<
            DeleteEvaluationCommand,
            Result> delete)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getPending = getPending
            ?? throw new ArgumentNullException(nameof(getPending));

        _create = create
            ?? throw new ArgumentNullException(nameof(create));

        _updateStatus = updateStatus
            ?? throw new ArgumentNullException(nameof(updateStatus));

        _delete = delete
            ?? throw new ArgumentNullException(nameof(delete));
    }

    /// <summary>
    /// Consulta todos os pedidos de avaliação.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllEvaluationsQuery();

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os detalhes de um pedido
    /// de avaliação pelo identificador.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetEvaluationDetailsQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os pedidos de avaliação pendentes
    /// associados a determinado consultor.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("consultant/{consultantId:int}/pending")]
    public async Task<IActionResult> GetPending(
        [FromRoute] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetPendingEvaluationsQuery(
            consultantId);

        var result = await _getPending.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Permite que um visitante solicite
    /// uma avaliação de um imóvel.
    ///
    /// O CommandHandler valida os dados
    /// e processa o pedido.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> RequestEvaluation(
        [FromBody] RequestEvaluationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RequestEvaluationCommand(
            request.ConsultantId,
            request.ClientName,
            request.ClientContact,
            request.PropertyType,
            request.Address,
            request.Typology,
            request.Area,
            request.Condition,
            request.VisitPreference);

        var result = await _create.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                message = "Pedido de avaliação enviado com sucesso."
            });
    }

    /// <summary>
    /// Atualiza o estado de um pedido de avaliação.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id,
        [FromBody] PropertyEvaluationUpdateStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateEvaluationStatusCommand(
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
    /// Elimina um pedido de avaliação existente.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteEvaluationCommand(id);

        var result = await _delete.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
