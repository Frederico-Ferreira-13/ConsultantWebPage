namespace ConsultantWebPage.Application.UseCases.Auth.DTOs;

/// <summary>
/// Criei este DTO para representar
/// os dados do utilizador autenticado.
///
/// Utilizo este objeto nas respostas
/// relacionadas com a sessão atual,
/// sem devolver diretamente a entidade Users.
///
/// Incluo apenas os dados necessários
/// à identificação e apresentação
/// do utilizador na aplicação.
/// </summary>
public sealed record CurrentUserDto(
    int UserId,
    string FullName,
    string UserName,
    string Email,
    int UsersRoleId,
    bool IsApproved,
    string? ProfilePicture
);
