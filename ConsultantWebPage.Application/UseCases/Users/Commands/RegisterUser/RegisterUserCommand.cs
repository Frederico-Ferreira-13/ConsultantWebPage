namespace ConsultantWebPage.Application.UseCases.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string UserName,
    string FullName,
    string Email,
    string PhoneNumber,
    string Password
);
