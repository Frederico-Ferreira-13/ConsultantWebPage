using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{
    Task<Result<IEnumerable<Post>>> GetLatestPublishedPostsAsync(
        int authorId,
        int count);

    Task<Result<IEnumerable<Post>>> GetPublishedByCategoryIdAsync(
        int authorId,
        int categoryId);

    Task<Result<IEnumerable<Post>>> GetPostsByAuthorIdAsync(
        int authorId);

    Task<Result<IEnumerable<Post>>> GetPostsByAuthorIdAndStatusAsync(
        int authorId,
        string status);

    Task<Result<Post>> GetPublishedBySlugAsync(
        int authorId,
        string slug);

    Task<Result<IEnumerable<Post>>> SearchPublishedPostsAsync(
        int authorId,
        string searchTerm);

    Task<Result> IncrementViewCountAsync(
        int postId);
}
