
namespace ConsultantWebPage.Application.Common.Website;

/// <summary>
/// Configuração que identifica o proprietário
/// principal desta instalação do website.
///
/// Existe apenas um proprietário por instalação.
/// </summary>
public sealed class WebsiteOwnerSettings
{
    public int OwnerUserId { get; set; }
}
