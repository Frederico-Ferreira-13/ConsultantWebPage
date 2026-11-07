namespace ConsultantWebPage.Application.UseCases.AboutMe.DTOs;

public sealed record AboutMeResponseDto(
    int Id,
    int UserId,
    string Bio,
    string ProfileImageUrl,
    int YearsOfExperience,
    string? LinkedInUrl,
    string? InstagramUrl,
    string? XUrl,
    string? FacebookUrl
);
