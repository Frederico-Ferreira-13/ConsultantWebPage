using System;
using System.Collections.Generic;

namespace ConsultantWebPage.Infrastructure.Configuration;

public class AdminSettings
{
    public IReadOnlyList<string> AdminEmails { get; init; } = Array.Empty<string>();
}
