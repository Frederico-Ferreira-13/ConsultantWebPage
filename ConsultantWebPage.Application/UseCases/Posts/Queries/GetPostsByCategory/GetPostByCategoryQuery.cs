using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.UseCases.Posts.Queries.GetPostsByCategory;

public record GetPostsByCategoryQuery(
    int AuthorId,
    int CategoryId
);
