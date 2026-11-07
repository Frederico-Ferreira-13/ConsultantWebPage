namespace ConsultantWebPage.Application.UseCases.Comments.Commands.CreateComment;

public record CreateCommentCommand(
    int RealEstateId,
    string CommentText,
    int? ParentCommentId
);
