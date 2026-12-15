using ConsultantWebPage.API.Contracts.Requests;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Commands.ActivateUser;
using ConsultantWebPage.Application.UseCases.Users.Commands.ApproveUser;
using ConsultantWebPage.Application.UseCases.Users.Commands.ChangeUserPassword;
using ConsultantWebPage.Application.UseCases.Users.Commands.DeactivateUser;
using ConsultantWebPage.Application.UseCases.Users.Commands.RegisterUser;
using ConsultantWebPage.Application.UseCases.Users.Commands.UpdateUserProfile;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Queries.GetAllUsers;
using ConsultantWebPage.Application.UseCases.Users.Queries.GetCurrentUser;
using ConsultantWebPage.Application.UseCases.Users.Queries.GetPendingUsers;
using ConsultantWebPage.Application.UseCases.Users.Queries.GetUserById;
using ConsultantWebPage.Application.UseCases.Users.Queries.GetAssignableConsultants;
using ConsultantWebPage.Application.UseCases.Users.Commands.AcceptConsultantInvitation;
using ConsultantWebPage.Application.UseCases.Users.Commands.InviteConsultant;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os utilizadores
/// registados na plataforma imobiliária.
///
/// Utilizo Queries para consultar utilizadores
/// e Commands para registar, atualizar, aprovar,
/// ativar e desativar contas.
///
/// Delego as regras de negócio, a identificação
/// do utilizador e as verificações de autorização
/// aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllUsersQuery,
        Result<IReadOnlyList<UserResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetUserByIdQuery,
        Result<UserResponseDto>> _getById;

    private readonly IQueryHandler<
        GetCurrentUserQuery,
        Result<UserResponseDto>> _getCurrentUser;

    private readonly IQueryHandler<
        GetPendingUsersQuery,
        Result<IReadOnlyList<UserResponseDto>>> _getPending;

    private readonly ICommandHandler<
        RegisterUserCommand,
        Result<UserResponseDto>> _register;

    private readonly ICommandHandler<
        UpdateUserProfileCommand,
        Result> _updateProfile;

    private readonly ICommandHandler<
        ChangeUserPasswordCommand,
        Result> _changePassword;

    private readonly ICommandHandler<
        ApproveUserCommand,
        Result<bool>> _approve;

    private readonly ICommandHandler<
        ActivateUserCommand,
        Result> _activate;

    private readonly ICommandHandler<
        DeactivateUserCommand,
        Result> _deactivate;

    private readonly IQueryHandler<
        GetAssignableConsultantsQuery,
        Result<IReadOnlyList<AssignableConsultantDto>>>
            _getAssignableConsultants;

    private readonly ICommandHandler<
        AcceptConsultantInvitationCommand,
        Result> _acceptConsultantInvitation;

    private readonly ICommandHandler<
        InviteConsultantCommand,
        Result> _inviteConsultant;

    /// <summary>
    /// Recebo os handlers através
    /// do sistema de injeção de dependências.
    /// </summary>
    public UsersController(
        IQueryHandler<
            GetAllUsersQuery,
            Result<IReadOnlyList<UserResponseDto>>> getAll,

        IQueryHandler<
            GetUserByIdQuery,
            Result<UserResponseDto>> getById,

        IQueryHandler<
            GetCurrentUserQuery,
            Result<UserResponseDto>> getCurrentUser,

        IQueryHandler<
            GetPendingUsersQuery,
            Result<IReadOnlyList<UserResponseDto>>> getPending,

        ICommandHandler<
            RegisterUserCommand,
            Result<UserResponseDto>> register,

        ICommandHandler<
            UpdateUserProfileCommand,
            Result> updateProfile,

        ICommandHandler<
            ChangeUserPasswordCommand,
            Result> changePassword,

        ICommandHandler<
            ApproveUserCommand,
            Result<bool>> approve,

        ICommandHandler<
            ActivateUserCommand,
            Result> activate,

        ICommandHandler<
            DeactivateUserCommand,
            Result> deactivate,

        ICommandHandler<
            AcceptConsultantInvitationCommand,
            Result> acceptConsultantInvitation,
        
        ICommandHandler<
            InviteConsultantCommand,
            Result> inviteConsultant,
        
        IQueryHandler<
            GetAssignableConsultantsQuery,
            Result<IReadOnlyList<AssignableConsultantDto>>>
            getAssignableConsultants)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getCurrentUser = getCurrentUser
            ?? throw new ArgumentNullException(nameof(getCurrentUser));

        _getPending = getPending
            ?? throw new ArgumentNullException(nameof(getPending));

        _register = register
            ?? throw new ArgumentNullException(nameof(register));

        _updateProfile = updateProfile
            ?? throw new ArgumentNullException(nameof(updateProfile));

        _changePassword = changePassword
            ?? throw new ArgumentNullException(nameof(changePassword));

        _approve = approve
            ?? throw new ArgumentNullException(nameof(approve));

        _activate = activate
            ?? throw new ArgumentNullException(nameof(activate));

        _deactivate = deactivate
            ?? throw new ArgumentNullException(nameof(deactivate));

        _getAssignableConsultants = getAssignableConsultants
            ?? throw new ArgumentNullException(
                nameof(getAssignableConsultants));

        _acceptConsultantInvitation =
            acceptConsultantInvitation
            ?? throw new ArgumentNullException(
                nameof(acceptConsultantInvitation));

        _inviteConsultant = inviteConsultant
            ?? throw new ArgumentNullException(
                nameof(inviteConsultant));
    }

    /// <summary>
    /// Consulta todos os utilizadores registados.
    ///
    /// O handler deve aplicar as regras
    /// de visibilidade dos dados pessoais.
    /// </summary>
    [Authorize(Roles = AppRoles.AdminOrConsultant)]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllUsersQuery();

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta um utilizador através
    /// do respetivo identificador.
    /// </summary>
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta o perfil do utilizador autenticado.
    ///
    /// A identidade é obtida pela Application,
    /// não através de um identificador enviado
    /// pelo frontend.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var query = new GetCurrentUserQuery();

        var result = await _getCurrentUser.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta os utilizadores pendentes de aprovação.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(
        CancellationToken cancellationToken)
    {
        var query = new GetPendingUsersQuery();

        var result = await _getPending.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Regista um novo utilizador na plataforma.
    ///
    /// Não exige autenticação porque o utilizador
    /// ainda não possui uma conta.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(
            request.UserName,
            request.FullName,
            request.Email,
            request.PhoneNumber,
            request.Password);

        var result = await _register.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return StatusCode(
            StatusCodes.Status201Created,
            result.Value);
    }

    /// <summary>
    /// Atualiza o perfil do utilizador autenticado.
    ///
    /// O CommandHandler identifica o utilizador
    /// através da sessão autenticada.
    /// </summary>
    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserProfileCommand(
            request.FullName,
            request.UserName,
            request.Email,
            request.PhoneNumber,
            request.ProfilePicture,
            request.FacebookUrl,
            request.InstagramUrl,
            request.XUrl);

        var result = await _updateProfile.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Altera a palavra-passe do utilizador autenticado.
    ///
    /// O CommandHandler deve verificar a palavra-passe
    /// atual antes de guardar a nova.
    /// </summary>
    [Authorize]
    [HttpPatch("me/password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ChangeUserPasswordCommand(
            request.OldPassword,
            request.NewPassword);

        var result = await _changePassword.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Aprova o registo de um utilizador.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/approve")]
    public async Task<IActionResult> Approve(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new ApproveUserCommand(id);

        var result = await _approve.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Desativa uma conta de utilizador.
    ///
    /// O CommandHandler deve verificar se
    /// o utilizador autenticado tem permissão
    /// para desativar a conta indicada.
    /// </summary>
    [Authorize]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateUserCommand(id);

        var result = await _deactivate.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Ativa uma conta de utilizador.
    /// Acesso reservado aos administradores.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new ActivateUserCommand(id);

        var result = await _activate.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }


    /// <summary>
    /// Devolve os consultores disponíveis
    /// para receber leads.
    ///
    /// A autorização do proprietário principal
    /// é confirmada no QueryHandler.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("assignable-consultants")]
    public async Task<IActionResult> GetAssignableConsultants(
        CancellationToken cancellationToken)
    {
        var query = new GetAssignableConsultantsQuery();

        var result =
            await _getAssignableConsultants.HandleAsync(
                query,
                cancellationToken
            );

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        return Ok(result.Value);
    }

    [AllowAnonymous]
    [HttpPost("consultants/accept-invitation")]
    public async Task<IActionResult> AcceptConsultantInvitation(
        [FromBody] AcceptConsultantInvitationRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(
                "Os dados de aceitação são obrigatórios.");
        }

        var command = new AcceptConsultantInvitationCommand(
            request.Token,
            request.UserName,
            request.Password
        );

        var result = await _acceptConsultantInvitation.HandleAsync(
            command,
            cancellationToken
        );

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        return Ok(new
        {
            message = "Conta de consultor criada com sucesso."
        });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost("consultants/invite")]
    public async Task<IActionResult> InviteConsultant(
        [FromBody] InviteConsultantRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(
                "Os dados do convite são obrigatórios.");
        }

        var command = new InviteConsultantCommand(
            request.FullName,
            request.Email,
            request.PhoneNumber
        );

        var result = await _inviteConsultant.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
        {
            return this.ToHttpError(result);
        }

        // Não devolver o token do convite.
        // O envio será processado pela Outbox.
        return Accepted(new
        {
            message = "Convite registado para envio."
        });
    }
}
