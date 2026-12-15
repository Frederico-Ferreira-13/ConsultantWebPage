namespace ConsultantWebPage.Application.UseCases.Users.DTOs;

public sealed record UserResponseDto(
    int UserId,
    int UsersRoleId,
    string FullName,
    string UserName,
    string Email,
    string? PhoneNumber,
    string? ProfilePicture,
    string? FacebookUrl,
    string? InstagramUrl,
    string? XUrl,
    bool IsActive,
    bool IsApproved,
    bool IsDeleted,
    DateTime CreatedAt
);
