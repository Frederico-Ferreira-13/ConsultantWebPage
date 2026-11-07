using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Application.UseCases.Auth.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Auth.Commands.Login;

/// <summary>
/// Criei este handler para autenticar
/// os utilizadores da plataforma.
///
/// Permito a autenticação através
/// do email ou do nome de utilizador.
///
/// Verifico as credenciais através
/// de IUserPasswordVerifier.
///
/// Confirmo que a conta está ativa
/// e aprovada antes de solicitar
/// a geração de um token JWT.
///
/// Devolvo os dados necessários
/// à sessão através de LoginResultDto.
/// </summary>
public sealed class LoginCommandHandler
    : ICommandHandler<LoginCommand, Result<LoginResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserPasswordVerifier _passwordVerifier;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IUserPasswordVerifier passwordVerifier,
        ITokenService tokenService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(nameof(unitOfWork));

        _passwordVerifier = passwordVerifier
            ?? throw new ArgumentNullException(nameof(passwordVerifier));

        _tokenService = tokenService
            ?? throw new ArgumentNullException(nameof(tokenService));
    }

    /// <summary>
    /// Defini este método para validar
    /// o pedido de autenticação.
///
/// Primeiro procuro o utilizador,
/// depois verifico a password e
/// o estado da conta.
///
/// Quando todas as validações são cumpridas,
/// gero o token e devolvo o LoginResultDto.
/// </summary>
    public async Task<Result<LoginResultDto>> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Identifier) ||
            string.IsNullOrWhiteSpace(command.Password))
        {
            return Result<LoginResultDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O identificador e a password são obrigatórios."));
        }

        string identifier = command.Identifier.Trim();

        if (identifier.Length > 255)
        {
            return Result<LoginResultDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador é inválido."));
        }

        // Procuro primeiro pelo endereço de email.
        Result<UserEntity> userResult =
            await _unitOfWork.Users.GetByEmailAsync(identifier);

        // Se não existir uma correspondência,
        // tento procurar pelo nome de utilizador.
        if (!userResult.IsSuccessful &&
            userResult.Error.Type == ErrorType.NotFound)
        {
            userResult = await _unitOfWork.Users
                .GetByUserNameAsync(identifier);
        }

        if (!userResult.IsSuccessful)
        {
            return Result<LoginResultDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Failed,
                    "Credenciais inválidas."));
        }

        UserEntity user = userResult.Value!;

        if (!user.IsActive || user.IsDeleted)
        {
            return Result<LoginResultDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Failed,
                    "Credenciais inválidas."));
        }

        bool validPassword =
            await _passwordVerifier.VerifyAsync(
                user.UserId,
                command.Password,
                cancellationToken);

        if (!validPassword)
        {
            return Result<LoginResultDto>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Failed,
                    "Credenciais inválidas."));
        }

        if (!user.IsApproved)
        {
            return Result<LoginResultDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A sua conta ainda está pendente de aprovação."));
        }

        // O TokenService precisa do perfil
        // de acesso carregado para gerar o JWT.
        if (user.Role is null ||
            !AppRoles.IsValid(user.Role.RoleName))
        {
            return Result<LoginResultDto>.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    "Não foi possível determinar o perfil de acesso."));
        }

        var token = _tokenService.GenerateToken(user);

        var loginResult = new LoginResultDto(
            token.Token,
            token.Expiration,
            user.UserId,
            user.FullName,
            user.UserName,
            user.Contact.Email,
            user.UsersRoleId);

        return Result<LoginResultDto>.Success(loginResult);
    }
}
