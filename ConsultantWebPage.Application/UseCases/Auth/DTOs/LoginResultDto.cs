namespace ConsultantWebPage.Application.UseCases.Auth.DTOs;

public record LoginResultDto(
    string Token,
    DateTimeOffset Expiration,
    int UserId,
    string FullName,
    string UserName,
    string Email,
    int UsersRoleId
);
