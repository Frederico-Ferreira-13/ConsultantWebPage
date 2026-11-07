using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMedia;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.AddMultipleMedia;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.DeleteMedia;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Commands.SetMainImage;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Queries.GetMainImage;
using ConsultantWebPage.Application.UseCases.RealEstateMedia.Queries.GetMediaByProperty;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os ficheiros
/// multimédia associados aos imóveis.
///
/// Utilizo Queries para consultar os ficheiros
/// e identificar a imagem principal.
///
/// Utilizo Commands para adicionar ficheiros,
/// definir a imagem principal e eliminar media.
///
/// Delego as regras de negócio à Application
/// e utilizo ResultExtensions para tratar erros.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class RealEstateMediaController : ControllerBase
{
    private readonly IQueryHandler<
        GetMediaByPropertyQuery,
        Result<IReadOnlyList<RealEstateMediaResponseDto>>> _getByProperty;

    private readonly IQueryHandler<
        GetMainImageQuery,
        Result<RealEstateMediaResponseDto>> _getMainImage;

    private readonly ICommandHandler<
        AddMediaCommand,
        Result<RealEstateMediaResponseDto>> _addMedia;

    private readonly ICommandHandler<
        AddMultipleMediaCommand,
        Result<IReadOnlyList<RealEstateMediaResponseDto>>> _addMultipleMedia;

    private readonly ICommandHandler<
        SetMainImageCommand,
        Result> _setMainImage;

    private readonly ICommandHandler<
        DeleteMediaCommand,
        Result> _deleteMedia;

    /// <summary>
    /// Recebo os handlers através
    /// de injeção de dependências.
    /// </summary>
    public RealEstateMediaController(
        IQueryHandler<
            GetMediaByPropertyQuery,
            Result<IReadOnlyList<RealEstateMediaResponseDto>>> getByProperty,

        IQueryHandler<
            GetMainImageQuery,
            Result<RealEstateMediaResponseDto>> getMainImage,

        ICommandHandler<
            AddMediaCommand,
            Result<RealEstateMediaResponseDto>> addMedia,

        ICommandHandler<
            AddMultipleMediaCommand,
            Result<IReadOnlyList<RealEstateMediaResponseDto>>> addMultipleMedia,

        ICommandHandler<
            SetMainImageCommand,
            Result> setMainImage,

        ICommandHandler<
            DeleteMediaCommand,
            Result> deleteMedia)
    {
        _getByProperty = getByProperty
            ?? throw new ArgumentNullException(nameof(getByProperty));

        _getMainImage = getMainImage
            ?? throw new ArgumentNullException(nameof(getMainImage));

        _addMedia = addMedia
            ?? throw new ArgumentNullException(nameof(addMedia));

        _addMultipleMedia = addMultipleMedia
            ?? throw new ArgumentNullException(nameof(addMultipleMedia));

        _setMainImage = setMainImage
            ?? throw new ArgumentNullException(nameof(setMainImage));

        _deleteMedia = deleteMedia
            ?? throw new ArgumentNullException(nameof(deleteMedia));
    }

    /// <summary>
    /// Consulta os ficheiros multimédia
    /// associados a determinado imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}")]
    public async Task<IActionResult> GetByProperty(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetMediaByPropertyQuery(realEstateId);

        var result = await _getByProperty.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta a imagem principal de determinado imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("property/{realEstateId:int}/main")]
    public async Task<IActionResult> GetMainImage(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetMainImageQuery(realEstateId);

        var result = await _getMainImage.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Adiciona um ficheiro multimédia a um imóvel.
    ///
    /// O CommandHandler deve verificar se
    /// o utilizador pode modificar esse imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost]
    public async Task<IActionResult> AddMedia(
        [FromBody] AddMediaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddMediaCommand(
            request.RealEstateId,
            request.MediaUrl,
            request.MediaType,
            request.IsMain);

        var result = await _addMedia.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Adiciona vários ficheiros multimédia
    /// associados ao mesmo imóvel.
    ///
    /// Valido que a lista não está vazia
    /// e que todos os ficheiros pertencem
    /// ao mesmo imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("batch")]
    public async Task<IActionResult> AddMultipleMedia(
        [FromBody] AddMultipleMediaRequest request,
        CancellationToken cancellationToken)
    {
        if (request.MediaList is null || request.MediaList.Count == 0)
        {
            return BadRequest(new
            {
                message = "A lista de media não pode estar vazia."
            });
        }

        var realEstateId = request.MediaList[0].RealEstateId;

        if (request.MediaList.Any(media =>
            media.RealEstateId != realEstateId))
        {
            return BadRequest(new
            {
                message = "Todos os ficheiros devem pertencer ao mesmo imóvel."
            });
        }

        var items = request.MediaList
            .Select(media => new RealEstateMediaInput(
                media.MediaUrl,
                media.MediaType,
                media.IsMain))
            .ToList();

        var command = new AddMultipleMediaCommand(
            realEstateId,
            items);

        var result = await _addMultipleMedia.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Define um ficheiro como imagem principal
    /// de determinado imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{mediaId:int}/main")]
    public async Task<IActionResult> SetMainImage(
        [FromRoute] int mediaId,
        [FromBody] SetMainImageRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SetMainImageCommand(
            request.RealEstateId,
            mediaId);

        var result = await _setMainImage.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Elimina um ficheiro multimédia
    /// associado a um imóvel.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{mediaId:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int mediaId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteMediaCommand(mediaId);

        var result = await _deleteMedia.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}
