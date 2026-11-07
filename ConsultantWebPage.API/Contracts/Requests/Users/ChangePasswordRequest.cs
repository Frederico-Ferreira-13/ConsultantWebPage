using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests;

public record ChangePasswordRequest(
    string OldPassword,
    string NewPassword
);
