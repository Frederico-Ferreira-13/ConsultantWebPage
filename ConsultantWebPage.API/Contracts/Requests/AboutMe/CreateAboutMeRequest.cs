using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public sealed record CreateAboutMeRequest(
    int UserId,
    string? Bio,
    string? ProfileImageUrl,
    int YearsOfExperience,
    string? LinkedIn,
    string? Instagram,
    string? X,
    string? Facebook
);
