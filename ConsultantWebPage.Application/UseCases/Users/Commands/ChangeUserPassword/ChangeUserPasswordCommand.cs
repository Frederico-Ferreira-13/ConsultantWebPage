namespace ConsultantWebPage.Application.UseCases.Users.Commands.ChangeUserPassword;

public sealed record ChangeUserPasswordCommand(
    string OldPassword,
    string NewPassword
);
