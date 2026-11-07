using ConsultantWebPage.API.Contracts.Requests.Favorite;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Favorites.Commands.AddFavorite;
using ConsultantWebPage.Application.UseCases.Favorites.Commands.RemoveFavorite;
using ConsultantWebPage.Application.UseCases.Favorites.Commands.ToggleFavorite;
using ConsultantWebPage.Application.UseCases.Favorites.Queries.GetUserFavorites;
using ConsultantWebPage.Application.UseCases.Favorites.Mappings;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using FavoriteEntity = ConsultantWebPage.Domain.Entities.Favorite;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os imóveis
/// guardados nos favoritos dos utilizadores.
///
/// Utilizo Queries para consultar os favoritos
/// e Commands para adicionar, remover ou
/// alternar o estado de um favorito.
///
/// Exijo autenticação em todos os endpoints
/// e delego as regras de negócio à Application.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class FavoritesController : ControllerBase
{
    private readonly IQueryHandler<
        GetUserFavoritesQuery,
        Result<IEnumerable<FavoriteEntity>>> _getUserFavorites;

    private readonly ICommandHandler<
        AddFavoriteCommand,
        Result> _addFavorite;

    private readonly ICommandHandler<
        RemoveFavoriteCommand,
        Result> _removeFavorite;

    private readonly ICommandHandler<
        ToggleFavoriteCommand,
        Result<bool>> _toggleFavorite;

    private readonly ICurrentUserService _currentUserService;

    public FavoritesController(
        IQueryHandler<
            GetUserFavoritesQuery,
            Result<IEnumerable<FavoriteEntity>>> getUserFavorites,

        ICommandHandler<
            AddFavoriteCommand,
            Result> addFavorite,

        ICommandHandler<
            RemoveFavoriteCommand,
            Result> removeFavorite,

        ICommandHandler<
            ToggleFavoriteCommand,
            Result<bool>> toggleFavorite,

        ICurrentUserService currentUserService)
    {
        _getUserFavorites = getUserFavorites
            ?? throw new ArgumentNullException(nameof(getUserFavorites));

        _addFavorite = addFavorite
            ?? throw new ArgumentNullException(nameof(addFavorite));

        _removeFavorite = removeFavorite
            ?? throw new ArgumentNullException(nameof(removeFavorite));

        _toggleFavorite = toggleFavorite
            ?? throw new ArgumentNullException(nameof(toggleFavorite));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    /// <summary>
    /// Consulta os favoritos de um utilizador.
    /// A Query verifica se o utilizador autenticado
    /// tem permissão para consultar os dados.
    /// </summary>
    [HttpGet("{userId:int}")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetUserFavorites(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserFavoritesQuery(userId);

        var result = await _getUserFavorites.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDtos());
    }

    /// <summary>
    /// Consulta os favoritos do utilizador autenticado,
    /// sem receber o UserId através da rota.
    /// </summary>
    [HttpGet("me")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetMyFavorites(
        CancellationToken cancellationToken)
    {
        var identityResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful)
            return this.ToHttpError(identityResult);

        var query = new GetUserFavoritesQuery(
            identityResult.Value);

        var result = await _getUserFavorites.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDtos());
    }

    /// <summary>
    /// Adiciona um imóvel aos favoritos.
    /// O UserId é identificado pelo CommandHandler.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddFavorite(
        [FromBody] AddFavoriteRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddFavoriteCommand(
            request.RealEstateId);

        var result = await _addFavorite.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        // O Command é idempotente.
        // Como não devolve um FavoriteId, utilizo 200 OK.
        return Ok(new
        {
            message = result.Message
        });
    }

    /// <summary>
    /// Remove um favorito através do FavoriteId.
    /// Consulta primeiro o imóvel associado,
    /// porque o Command recebe RealEstateId.
    /// </summary>
    [HttpDelete("{favoriteId:int}")]
    public async Task<IActionResult> RemoveFavorite(
        [FromRoute] int favoriteId,
        CancellationToken cancellationToken)
    {
        if (favoriteId <= 0)
        {
            return BadRequest(new
            {
                message = "O identificador do favorito é inválido."
            });
        }

        // Identifica o utilizador autenticado.
        var identityResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful)
            return this.ToHttpError(identityResult);

        // Obtém apenas os favoritos do utilizador.
        var query = new GetUserFavoritesQuery(
            identityResult.Value);

        var favoritesResult =
            await _getUserFavorites.HandleAsync(
                query,
                cancellationToken);

        if (!favoritesResult.IsSuccessful)
            return this.ToHttpError(favoritesResult);

        // Localiza a associação pelo FavoriteId.
        var favorite = favoritesResult.Value!
            .FirstOrDefault(item =>
                item.FavoriteId == favoriteId);

        if (favorite is null)
        {
            return NotFound(new
            {
                message = "Favorito não encontrado."
            });
        }

        // O Command utiliza RealEstateId.
        var command = new RemoveFavoriteCommand(
            favorite.RealEstateId);

        var result = await _removeFavorite.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Remove diretamente um imóvel dos favoritos
    /// através do respetivo RealEstateId.
    /// </summary>
    [HttpDelete("realestate/{realEstateId:int}")]
    public async Task<IActionResult> RemoveByRealEstate(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveFavoriteCommand(
            realEstateId);

        var result = await _removeFavorite.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Alterna o estado de favorito de um imóvel.
    /// Devolve true quando fica guardado
    /// e false quando é removido.
    /// </summary>
    [HttpPost("toggle/{realEstateId:int}")]
    public async Task<IActionResult> ToggleFavorite(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var command = new ToggleFavoriteCommand(
            realEstateId);

        var result = await _toggleFavorite.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            isFavorite = result.Value
        });
    }
}
