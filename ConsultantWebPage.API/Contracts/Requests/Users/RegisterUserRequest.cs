using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record RegisterUserRequest(
    string FullName,
    string UserName,
    string Email,
    string PhoneNumber,
    string Password
);
