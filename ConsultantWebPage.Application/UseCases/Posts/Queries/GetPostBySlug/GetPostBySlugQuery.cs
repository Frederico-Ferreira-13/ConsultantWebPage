namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostBySlug;

public record GetPostBySlugQuery(
    int AuthorId,
    string Slug
);
