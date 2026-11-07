
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.AboutMe.Commands.CreateAboutMe;
using ConsultantWebPage.Application.UseCases.AboutMe.Commands.UpdateAboutMe;
using ConsultantWebPage.Application.UseCases.AboutMe.Mappings;
using ConsultantWebPage.Application.UseCases.AboutMe.Queries.GetAboutMeByUserId;
using ConsultantWebPage.Application.UseCases.AboutMe.Queries.HasAboutMeProfile;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AboutMeEntity = ConsultantWebPage.Domain.Entities.AboutMe;

namespace ConsultantWebPage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AboutMeController : ControllerBase
{
    private readonly ICommandHandler<
        CreateAboutMeCommand,
        Result<AboutMeEntity>> _createAboutMe;

    private readonly ICommandHandler<
        UpdateAboutMeCommand,
        Result<AboutMeEntity>> _updateAboutMe;

    private readonly IQueryHandler<
        GetAboutMeByUserIdQuery,
        Result<AboutMeEntity>> _getByUserId;

    private readonly IQueryHandler<
        HasAboutMeProfileQuery,
        Result<bool>> _hasProfile;

    private readonly ICurrentUserService _currentUserService;

    public AboutMeController(
        ICommandHandler<
            CreateAboutMeCommand,
            Result<AboutMeEntity>> createAboutMe,

        ICommandHandler<
            UpdateAboutMeCommand,
            Result<AboutMeEntity>> updateAboutMe,

        IQueryHandler<
            GetAboutMeByUserIdQuery,
            Result<AboutMeEntity>> getByUserId,

        IQueryHandler<
            HasAboutMeProfileQuery,
            Result<bool>> hasProfile,

        ICurrentUserService currentUserService)
    {
        _createAboutMe = createAboutMe;
        _updateAboutMe = updateAboutMe;
        _getByUserId = getByUserId;
        _hasProfile = hasProfile;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Consulta o perfil profissional de um utilizador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetByUserId(
        [FromQuery] int userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAboutMeByUserIdQuery(userId);

        var result = await _getByUserId.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Verifica se o utilizador possui um perfil profissional.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("user/{userId:int}/has-profile")]
    public async Task<IActionResult> HasProfile(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var query = new HasAboutMeProfileQuery(userId);

        var result = await _hasProfile.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            hasProfile = result.Value
        });
    }

    /// <summary>
    /// Cria o perfil profissional de um utilizador.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAboutMeRequest request,
        CancellationToken cancellationToken)
    {
        var accessResult = await CheckCanManageAsync(
            request.UserId);

        if (!accessResult.IsSuccessful)
            return this.ToHttpError(accessResult);

        var command = new CreateAboutMeCommand(
            request.UserId,
            request.Bio,
            request.ProfileImageUrl,
            request.YearsOfExperience,
            request.LinkedIn,
            request.Instagram,
            request.X,
            request.Facebook);

        var result = await _createAboutMe.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!.ToResponseDto();

        return CreatedAtAction(
            nameof(GetByUserId),
            new { userId = response.UserId },
            response);
    }

    /// <summary>
    /// Atualiza o perfil profissional de um utilizador.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateAboutMeRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.UserId)
        {
            return BadRequest(
                "O identificador da rota não corresponde " +
                "ao utilizador indicado no pedido.");
        }

        var accessResult = await CheckCanManageAsync(id);

        if (!accessResult.IsSuccessful)
            return this.ToHttpError(accessResult);

        var command = new UpdateAboutMeCommand(
            id,
            request.Bio,
            request.ProfileImageUrl,
            request.YearsOfExperience,
            request.LinkedIn,
            request.Instagram,
            request.X,
            request.Facebook);

        var result = await _updateAboutMe.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Verifica se o utilizador autenticado
    /// pode criar ou atualizar o perfil indicado.
    /// </summary>
    private async Task<Result> CheckCanManageAsync(
        int targetUserId)
    {
        if (targetUserId <= 0)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."));
        }

        var identityResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!identityResult.IsSuccessful)
            return Result.Failure(identityResult.Error);

        bool isAdministrator = User.IsInRole(AppRoles.Admin);

        bool isOwner =
            identityResult.Value == targetUserId;

        if (!isAdministrator && !isOwner)
        {
            return Result.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para modificar " +
                    "o perfil profissional deste utilizador."));
        }

        return Result.Success();
    }
}
