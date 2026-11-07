using ConsultantWebPage.Application.UseCases.Users.DTOs;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Users.Mappings;

public static class UserMappings
{
    public static UserResponseDto ToResponseDto(
        this UserEntity user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return new UserResponseDto(
            user.UserId,
            user.UsersRoleId,
            user.FullName,
            user.UserName,
            user.Contact.Email,
            user.Contact.PhoneNumber,
            user.ProfilePicture,
            user.FacebookUrl,
            user.InstagramUrl,
            user.XUrl,
            user.IsActive,
            user.IsApproved,
            user.IsDeleted,
            user.CreatedAt);
    }

    public static IReadOnlyList<UserResponseDto> ToResponseDtos(
        this IEnumerable<UserEntity> users)
    {
        ArgumentNullException.ThrowIfNull(users);

        return users
            .Select(user => user.ToResponseDto())
            .ToList();
    }
}
