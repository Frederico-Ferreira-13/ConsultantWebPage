namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetLatestPosts;

public record GetLatestPostsQuery(
    int AuthorId,
    int Count
);
