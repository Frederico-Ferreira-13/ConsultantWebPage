using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record UpdatePostRequest(
string Title,
string Slug,
string Content,
string Summary,
string? ImageUrl,
bool IsPublished
);
