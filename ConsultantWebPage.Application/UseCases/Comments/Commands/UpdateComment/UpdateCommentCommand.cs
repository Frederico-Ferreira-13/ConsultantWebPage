namespace ConsultantWebPage.Application.UseCases.Comments.Commands.UpdateComment;

public record UpdateCommentCommand(int CommentId, string NewCommentText);
