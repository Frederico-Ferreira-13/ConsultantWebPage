namespace ConsultantWebPage.Application.UseCases.AboutMe.Commands.UpdateAboutMe;

public record UpdateAboutMeCommand(
    int UserId,
    string? Bio,
    string? ProfileImageUrl,
    int YearsOfExperience,
    string? LinkedIn,
    string? Instagram,
    string? X,
    string? Facebook
);
