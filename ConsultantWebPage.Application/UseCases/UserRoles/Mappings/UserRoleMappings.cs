using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using RoleEntity = ConsultantWebPage.Domain.Entities.UsersRole;

namespace ConsultantWebPage.Application.UseCases.UserRoles.Mappings;

public static class UserRoleMappings
{
    public static UserRoleResponseDto ToResponseDto(
        this RoleEntity role)
    {
        ArgumentNullException.ThrowIfNull(role);

        return new UserRoleResponseDto(
            role.UsersRoleId,
            role.RoleName);
    }

    public static IReadOnlyList<UserRoleResponseDto> ToResponseDtos(
        this IEnumerable<RoleEntity> roles)
    {
        ArgumentNullException.ThrowIfNull(roles);

        return roles.Select(r => r.ToResponseDto()).ToList();
    }
}
