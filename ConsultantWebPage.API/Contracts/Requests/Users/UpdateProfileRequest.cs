using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record UpdateProfileRequest(
    string FullName,
    string UserName,
    string Email,
    string PhoneNumber,
    string? ProfilePicture,
    string? FacebookUrl,
    string? InstagramUrl,
    string? XUrl
);
