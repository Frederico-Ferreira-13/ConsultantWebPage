using System;

namespace ConsultantWebPage.Application.UseCases.Posts.DTOs;

public sealed record PostResponseDto(
    int PostId,
    int AuthorId,
    int CategoryId,
    string Title,
    string Slug,
    string Content,
    string Summary,
    string ImageUrl,
    string Status,
    bool IsPublished,
    int ViewCount,
    DateTime CreatedAt,
    DateTime LastUpdatedAt
);
