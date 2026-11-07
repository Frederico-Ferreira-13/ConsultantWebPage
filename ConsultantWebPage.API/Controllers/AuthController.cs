using ConsultantWebPage.API.Contracts.Requests.Auth;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Auth.Commands.Login;
using ConsultantWebPage.Application.UseCases.Auth.Commands.Logout;
using ConsultantWebPage.Application.UseCases.Auth.DTOs;
using ConsultantWebPage.Application.UseCases.Auth.Queries.GetPersistedUser;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para disponibilizar
/// as operações de autenticação da plataforma.
///
/// Utilizo Commands para Login e Logout
/// e uma Query para consultar o utilizador autenticado.
///
/// Delego a lógica de negócio aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly ICommandHandler<
        LoginCommand,
        Result<LoginResultDto>> _login;

    private readonly ICommandHandler<
        LogoutCommand,
        Result> _logout;

    private readonly IQueryHandler<
        GetPersistedUserQuery,
        Result<CurrentUserDto>> _getPersistedUser;

    public AuthController(
        ICommandHandler<LoginCommand, Result<LoginResultDto>> login,
        ICommandHandler<LogoutCommand, Result> logout,
        IQueryHandler<GetPersistedUserQuery,
            Result<CurrentUserDto>> getPersistedUser)
    {
        _login = login
            ?? throw new ArgumentNullException(nameof(login));

        _logout = logout
            ?? throw new ArgumentNullException(nameof(logout));

        _getPersistedUser = getPersistedUser
            ?? throw new ArgumentNullException(nameof(getPersistedUser));
    }

    /// <summary>
    /// Autentica um utilizador e devolve os dados da sessão.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Identifier,
            request.Password);

        var result = await _login.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var login = result.Value!;

        // Preservo o contrato esperado pelo AuthContext.jsx.
        return Ok(new
        {
            token = login.Token,
            expiration = login.Expiration,
            user = new
            {
                userId = login.UserId,
                name = login.FullName,
                userName = login.UserName,
                email = login.Email,
                usersRoleId = login.UsersRoleId
            }
        });
    }

    /// <summary>
    /// Termina a sessão do utilizador autenticado.
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();

        var result = await _logout.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Consulta os dados atuais do utilizador autenticado.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var query = new GetPersistedUserQuery();

        var result = await _getPersistedUser.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }
}
