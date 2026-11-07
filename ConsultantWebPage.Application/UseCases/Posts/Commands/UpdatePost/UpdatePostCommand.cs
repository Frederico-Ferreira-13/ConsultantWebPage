using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.UpdatePost;

public sealed record UpdatePostCommand(
    int PostId,
    string Title,
    string Slug,
    string Content,
    string Summary,
    string? ImageUrl,
    bool IsPublished
);
