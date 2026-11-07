using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;

namespace ConsultantWebPage.Infrastructure.Auth;

public class TokenService : ITokenService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JwtSettings _jwtSettings;

    public TokenService(IHttpContextAccessor httpContextAcessor, JwtSettings jwtSettings)
    {
        _httpContextAccessor = httpContextAcessor ?? throw new ArgumentNullException(nameof(httpContextAcessor));
        _jwtSettings = jwtSettings ?? throw new ArgumentNullException(nameof(jwtSettings));

        _jwtSettings.Validate();
    }

    public TokenResponse GenerateToken(Users user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (user.Id <= 0 || !user.IsActive || !user.IsApproved)
        {
            throw new InvalidOperationException(
                "Não é possível gerar um token " +
                "para uma conta inválida ou não autorizada.");

        }

        string? roleName = user.Role?.RoleName;

        if (string.IsNullOrWhiteSpace(roleName) ||
            !AppRoles.IsValid(roleName))
        {
            throw new InvalidOperationException(
                "O perfil do utilizador não está disponível " +
                "ou não é reconhecido pela aplicação.");
        }

        string normalizedRole =
            roleName.Trim().ToUpperInvariant();



        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(
                ClaimTypes.Email,
                user.Contact.Email),

            new(
                ClaimTypes.Name,
                user.UserName),

            new(
                ClaimTypes.Role,
                normalizedRole)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _jwtSettings.SecurityKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha512Signature);

        DateTimeOffset expiresAt =
            DateTimeOffset.UtcNow.AddMinutes(
                _jwtSettings.ExpirationMinutes);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = credentials,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        SecurityToken token =
            tokenHandler.CreateToken(tokenDescriptor);

        return new TokenResponse
        {
            Token = tokenHandler.WriteToken(token),
            Expiration = expiresAt,
            Email = user.Contact.Email,
            UserId = user.Id,
            Role = normalizedRole
        };
    }

    public Task<Result<int>> GetUserIdFromContextAsync()
    {
        HttpContext? context =
            _httpContextAccessor.HttpContext;

        if (context is null)
        {
            return Task.FromResult(
                Result<int>.Failure(
                    Error.InternalServerError(
                        ErrorCodes.Server.Error,
                        "O contexto HTTP não está disponível.")));
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Task.FromResult(
                Result<int>.Failure(
                    Error.Unauthorized(
                        ErrorCodes.Auth.Unauthorized,
                        "O utilizador não está autenticado.")));
        }

        string? userIdClaim = context.User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId) ||
            userId <= 0)
        {
            return Task.FromResult(
                Result<int>.Failure(
                    Error.Unauthorized(
                        ErrorCodes.Auth.InvalidToken,
                        "O token não contém um identificador " +
                        "de utilizador válido.")));
        }

        return Task.FromResult(
            Result<int>.Success(userId));
    }

    public Task InvalidateTokenAsync()
    {
            return Task.CompletedTask;
    }

}
