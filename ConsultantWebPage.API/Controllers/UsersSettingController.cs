using ConsultantWebPage.API.Contracts.Requests.UserSettings;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserSettings.Commands.CreateDefaultSettings;
using ConsultantWebPage.Application.UseCases.UserSettings.Commands.UpdateUserSettings;
using ConsultantWebPage.Application.UseCases.UserSettings.DTOs;
using ConsultantWebPage.Application.UseCases.UserSettings.Queries.GetSettingsByUserId;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir
/// as preferências dos utilizadores.
///
/// Utilizo uma Query para consultar as configurações
/// e Commands para criar as configurações iniciais
/// e atualizar as preferências existentes.
///
/// Delego as regras de negócio e as verificações
/// de autorização aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UserSettingsController : ControllerBase
{
    private readonly IQueryHandler<
        GetSettingsByUserIdQuery,
        Result<UserSettingsResponseDto>> _getByUser;

    private readonly ICommandHandler<
        CreateDefaultSettingsCommand,
        Result<UserSettingsResponseDto>> _createDefault;

    private readonly ICommandHandler<
        UpdateUserSettingsCommand,
        Result> _updateSettings;

    /// <summary>
    /// Recebo os handlers através
    /// do sistema de injeção de dependências.
    /// </summary>
    public UserSettingsController(
        IQueryHandler<
            GetSettingsByUserIdQuery,
            Result<UserSettingsResponseDto>> getByUser,

        ICommandHandler<
            CreateDefaultSettingsCommand,
            Result<UserSettingsResponseDto>> createDefault,

        ICommandHandler<
            UpdateUserSettingsCommand,
            Result> updateSettings)
    {
        _getByUser = getByUser
            ?? throw new ArgumentNullException(nameof(getByUser));

        _createDefault = createDefault
            ?? throw new ArgumentNullException(nameof(createDefault));

        _updateSettings = updateSettings
            ?? throw new ArgumentNullException(nameof(updateSettings));
    }

    /// <summary>
    /// Consulta as configurações de um utilizador.
    ///
    /// O QueryHandler deve verificar se
    /// o utilizador autenticado tem permissão
    /// para consultar estas configurações.
    /// </summary>
    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetByUser(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var query = new GetSettingsByUserIdQuery(
            userId);

        var result = await _getByUser.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria as configurações predefinidas
    /// para determinado utilizador.
    ///
    /// O CommandHandler deve impedir
    /// a criação de configurações duplicadas.
    /// </summary>
    [HttpPost("user/{userId:int}/default")]
    public async Task<IActionResult> CreateDefault(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var command = new CreateDefaultSettingsCommand(
            userId);

        var result = await _createDefault.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Atualiza as preferências de um utilizador.
    ///
    /// Após a atualização, consulto novamente
    /// as configurações para devolver ao frontend
    /// os valores efetivamente guardados.
    /// </summary>
    [HttpPut("user/{userId:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int userId,
        [FromBody] UpdateSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserSettingsCommand(
            userId,
            request.Theme,
            request.Language,
            request.ReceiveNotifications);

        var result = await _updateSettings.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        // Consulto as configurações após a atualização.
        var query = new GetSettingsByUserIdQuery(
            userId);

        var updatedResult = await _getByUser.HandleAsync(
            query,
            cancellationToken);

        if (!updatedResult.IsSuccessful)
            return this.ToHttpError(updatedResult);

        return Ok(updatedResult.Value);
    }
}
