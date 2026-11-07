using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.API.Contracts.Requests.UserSettings;

public record UpdateSettingsRequest(string Theme, string Language, bool ReceiveNotifications);
