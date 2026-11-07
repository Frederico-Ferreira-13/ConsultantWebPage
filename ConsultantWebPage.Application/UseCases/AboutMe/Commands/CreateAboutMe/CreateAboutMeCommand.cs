namespace ConsultantWebPage.Application.UseCases.AboutMe.Commands.CreateAboutMe;

public record CreateAboutMeCommand(
    int UserId,
    string? Bio,
    string? ProfileImageUrl,
    int YearsOfExperience,
    string? LinkedIn,
    string? Instagram,
    string? X,
    string? Facebook
);
