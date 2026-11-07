namespace ConsultantWebPage.Application.UseCases.Comments.Commands.ApproveComment;

/// <summary>
/// Criei este comando para representar
/// o pedido de aprovação de um comentário.
///
/// Recebo apenas o identificador do comentário,
/// porque a identidade e as permissões
/// do administrador são verificadas
/// no respetivo handler.
/// </summary>
public record ApproveCommentCommand(int CommentId);
