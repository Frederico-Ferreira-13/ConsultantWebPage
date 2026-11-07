using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.CreatePost;

public sealed record CreatePostCommand(
    int CategoryId,
    string Title,
    string Slug,
    string Content,
    string Summary,
    string? ImageUrl,
    string Status = "Draft"
);
