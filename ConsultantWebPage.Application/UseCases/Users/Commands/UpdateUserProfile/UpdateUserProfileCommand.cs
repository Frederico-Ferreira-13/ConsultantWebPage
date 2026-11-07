namespace ConsultantWebPage.Application.UseCases.Users.Commands.UpdateUserProfile;

public sealed record UpdateUserProfileCommand(
    string FullName,
    string UserName,
    string Email,
    string PhoneNumber,
    string? ProfilePicture,
    string? FacebookUrl,
    string? InstagramUrl,
    string? XUrl
);
