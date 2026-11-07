using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record CreatePostRequest(
int CategoryId,
string Title,
string Slug,
string Content,
string Summary,
string? ImageUrl,
string? Status
);
