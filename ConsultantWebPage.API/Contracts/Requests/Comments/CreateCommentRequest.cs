using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.Comments;

public sealed record CreateCommentRequest(
    int RealEstateId,
    string CommentText,
    int? ParentCommentId = null
);
