using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.UseCases.Auth.Commands.Logout;

public class LogoutCommandHandler : ICommandHandler<LogoutCommand, Result>
{
    private readonly ITokenService _tokenService;

    public LogoutCommandHandler(ITokenService tokenService)
    {
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
    }

    public async Task<Result> HandleAsync(LogoutCommand command, CancellationToken ct = default)
    {
        await _tokenService.InvalidateTokenAsync();
        return Result.Success();
    }
}
