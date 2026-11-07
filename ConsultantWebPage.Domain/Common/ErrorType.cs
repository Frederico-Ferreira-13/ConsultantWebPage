using System;

namespace ConsultantWebPage.Domain.Common;

public enum ErrorType
{
    None = 0,

    Validation = 1,
    Unauthorized = 2,
    Forbidden = 3,
    NotFound = 4,
    Conflict = 5,
    BusinessRuleViolation = 6,

    InternalServer = 7
}
