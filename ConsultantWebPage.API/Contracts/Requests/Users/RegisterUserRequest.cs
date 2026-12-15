namespace ConsultantWebPage.API.Contracts.Requests;

public sealed record RegisterUserRequest(
    string FullName,
    string UserName,
    string Email,
    string? PhoneNumber,
    string Password
);