namespace ConsultantWebPage.Application.UseCases.Posts.Queries.SearchPosts;

public record SearchPostsQuery(
    int AuthorId,
    string SearchTerm
);
