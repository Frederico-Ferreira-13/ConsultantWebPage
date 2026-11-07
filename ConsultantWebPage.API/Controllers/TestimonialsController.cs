using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Testimonials.Commands.DeleteTestimonial;
using ConsultantWebPage.Application.UseCases.Testimonials.Commands.SubmitTestimonial;
using ConsultantWebPage.Application.UseCases.Testimonials.Commands.UpdateVisibility;
using ConsultantWebPage.Application.UseCases.Testimonials.DTOs;
using ConsultantWebPage.Application.UseCases.Testimonials.Queries.GetApprovedTestimonials;
using ConsultantWebPage.Application.UseCases.Testimonials.Queries.GetAllForModeration;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os testemunhos
/// submetidos pelos clientes dos consultores imobiliários.
///
/// Utilizo uma Query para consultar testemunhos aprovados
/// e Commands para submeter, alterar a visibilidade
/// e eliminar testemunhos.
///
/// Delego as regras de negócio e as verificações
/// de autorização aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class TestimonialsController : ControllerBase
{
    private readonly IQueryHandler<
        GetApprovedTestimonialsQuery,
        Result<IReadOnlyList<TestimonialResponseDto>>> _getApproved;

    private readonly ICommandHandler<
        SubmitTestimonialCommand,
        Result> _submit;

    private readonly ICommandHandler<
        UpdateVisibilityCommand,
        Result> _updateVisibility;

    private readonly ICommandHandler<
        DeleteTestimonialCommand,
        Result> _delete;

    private readonly IQueryHandler<
        GetAllForModerationQuery,
        Result<IReadOnlyList<TestimonialResponseDto>>> _getForModeration;

    /// <summary>
    /// Recebo os handlers através do sistema
    /// de injeção de dependências.
    /// </summary>
    public TestimonialsController(
        IQueryHandler<
            GetApprovedTestimonialsQuery,
            Result<IReadOnlyList<TestimonialResponseDto>>> getApproved,

        ICommandHandler<
            SubmitTestimonialCommand,
            Result> submit,

        ICommandHandler<
            UpdateVisibilityCommand,
            Result> updateVisibility,

        ICommandHandler<
            DeleteTestimonialCommand,
            Result> delete,

        IQueryHandler<
            GetAllForModerationQuery,
            Result<IReadOnlyList<TestimonialResponseDto>>> getForModeration)
    {
        _getApproved = getApproved
            ?? throw new ArgumentNullException(nameof(getApproved));

        _submit = submit
            ?? throw new ArgumentNullException(nameof(submit));

        _updateVisibility = updateVisibility
            ?? throw new ArgumentNullException(nameof(updateVisibility));

        _delete = delete
            ?? throw new ArgumentNullException(nameof(delete));

        _getForModeration = getForModeration
            ?? throw new ArgumentNullException(nameof(getForModeration));
    }

    /// <summary>
    /// Consulta os testemunhos aprovados
    /// associados a determinado consultor.
    ///
    /// Permito acesso público porque estes
    /// testemunhos são apresentados no website.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("consultant/{consultantId:int}")]
    public async Task<IActionResult> GetApproved(
        [FromRoute] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetApprovedTestimonialsQuery(
            consultantId);

        var result = await _getApproved.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Permite que um visitante submeta
    /// um testemunho sobre determinado consultor.
    ///
    /// O testemunho fica pendente de aprovação
    /// antes de ser apresentado publicamente.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Submit(
        [FromBody] SubmitTestimonialRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SubmitTestimonialCommand(
            request.ConsultantId,
            request.ClientName,
            request.TestimonialText,
            request.Rating);

        var result = await _submit.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Accepted(new
        {
            message = "Testemunho submetido. Aguarda aprovação."
        });
    }

    /// <summary>
    /// Altera a visibilidade de um testemunho.
    ///
    /// Administradores e consultores podem executar
    /// esta operação, desde que tenham permissão
    /// sobre o testemunho indicado.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPatch("{id:int}/visibility")]
    public async Task<IActionResult> UpdateVisibility(
        [FromRoute] int id,
        [FromBody] TestimonialVisibilityRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateVisibilityCommand(
            id,
            request.IsVisible);

        var result = await _updateVisibility.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Elimina um testemunho existente.
    ///
    /// O CommandHandler deve verificar
    /// se o utilizador tem permissão
    /// para eliminar o testemunho.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteTestimonialCommand(id);

        var result = await _delete.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet("consultant/{consultantId:int}/moderation")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetForModeration(
        [FromRoute] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllForModerationQuery(
            consultantId);

        var result = await _getForModeration.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }
}
