
using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Ratings.Commands.AddOrUpdateRating;
using ConsultantWebPage.Application.UseCases.Ratings.Commands.DeleteRating;
using ConsultantWebPage.Application.UseCases.Ratings.DTOs;
using ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageForProperty;
using ConsultantWebPage.Application.UseCases.Ratings.Queries.GetAverageRatingForConsultant;
using ConsultantWebPage.Application.UseCases.Ratings.Queries.GetRatingById;
using ConsultantWebPage.Application.UseCases.Ratings.Queries.GetRatingsByProperty;
using ConsultantWebPage.Application.UseCases.Ratings.Queries.GetUserRatingForProperty;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir as avaliações
/// atribuídas pelos utilizadores aos imóveis.
///
/// Utilizo Queries para consultar avaliações
/// individuais e calcular médias de classificação.
///
/// Utilizo Commands para registar, atualizar
/// ou eliminar avaliações.
///
/// Delego as regras de negócio e a identificação
/// do utilizador aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RatingsController : ControllerBase
{
    private readonly IQueryHandler<
        GetRatingByIdQuery,
        Result<RatingResponseDto>> _getById;

    private readonly IQueryHandler<
        GetRatingsByPropertyQuery,
        Result<IReadOnlyList<RatingResponseDto>>> _getByProperty;

    private readonly IQueryHandler<
        GetAverageForPropertyQuery,
        Result<double>> _getPropertyAverage;

    private readonly IQueryHandler<
        GetUserRatingForPropertyQuery,
        Result<RatingResponseDto>> _getMyRating;

    private readonly IQueryHandler<
        GetAverageRatingForConsultantQuery,
        Result<double>> _getConsultantAverage;

    private readonly ICommandHandler<
        AddOrUpdateRatingCommand,
        Result> _saveRating;

    private readonly ICommandHandler<
        DeleteRatingCommand,
        Result> _deleteRating;

    /// <summary>
    /// Recebo os handlers através de injeção
    /// de dependências.
    /// </summary>
    public RatingsController(
        IQueryHandler<
            GetRatingByIdQuery,
            Result<RatingResponseDto>> getById,

        IQueryHandler<
            GetRatingsByPropertyQuery,
            Result<IReadOnlyList<RatingResponseDto>>> getByProperty,

        IQueryHandler<
            GetAverageForPropertyQuery,
            Result<double>> getPropertyAverage,

        IQueryHandler<
            GetUserRatingForPropertyQuery,
            Result<RatingResponseDto>> getMyRating,

        IQueryHandler<
            GetAverageRatingForConsultantQuery,
            Result<double>> getConsultantAverage,

        ICommandHandler<
            AddOrUpdateRatingCommand,
            Result> saveRating,

        ICommandHandler<
            DeleteRatingCommand,
            Result> deleteRating)
    {
        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByProperty = getByProperty
            ?? throw new ArgumentNullException(nameof(getByProperty));

        _getPropertyAverage = getPropertyAverage
            ?? throw new ArgumentNullException(nameof(getPropertyAverage));

        _getMyRating = getMyRating
            ?? throw new ArgumentNullException(nameof(getMyRating));

        _getConsultantAverage = getConsultantAverage
            ?? throw new ArgumentNullException(nameof(getConsultantAverage));

        _saveRating = saveRating
            ?? throw new ArgumentNullException(nameof(saveRating));

        _deleteRating = deleteRating
            ?? throw new ArgumentNullException(nameof(deleteRating));
    }

    /// <summary>
    /// Consulta uma avaliação através do identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetRatingByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta as avaliações associadas a um imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}")]
    public async Task<IActionResult> GetByProperty(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetRatingsByPropertyQuery(
            realEstateId);

        var result = await _getByProperty.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta a classificação média de um imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}/average")]
    public async Task<IActionResult> GetPropertyAverage(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetAverageForPropertyQuery(
            realEstateId);

        var result = await _getPropertyAverage.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            average = result.Value
        });
    }

    /// <summary>
    /// Consulta a avaliação atribuída pelo utilizador
    /// autenticado a determinado imóvel.
    ///
    /// O UserId é identificado na Application.
    /// </summary>
    [Authorize]
    [HttpGet("property/{realEstateId:int}/me")]
    public async Task<IActionResult> GetMyRatingForProperty(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserRatingForPropertyQuery(
            realEstateId);

        var result = await _getMyRating.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta a classificação média dos imóveis
    /// associados a determinado consultor.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("consultant/{consultantId:int}/average")]
    public async Task<IActionResult> GetConsultantAverage(
        [FromRoute] int consultantId,
        CancellationToken cancellationToken)
    {
        var query = new GetAverageRatingForConsultantQuery(
            consultantId);

        var result = await _getConsultantAverage.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            average = result.Value
        });
    }

    /// <summary>
    /// Regista ou atualiza a avaliação de um imóvel.
    ///
    /// O CommandHandler identifica o utilizador
    /// autenticado e aplica as regras de classificação.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddOrUpdate(
        [FromBody] AddRatingRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddOrUpdateRatingCommand(
            request.RealEstateId,
            request.Stars);

        var result = await _saveRating.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = "Avaliação registada com sucesso."
        });
    }

    /// <summary>
    /// Elimina uma avaliação existente.
    ///
    /// O CommandHandler deve confirmar que
    /// o utilizador tem permissão para eliminar
    /// a avaliação indicada.
    /// </summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRatingCommand(id);

        var result = await _deleteRating.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
