namespace ConsultantWebPage.API.Contracts.Requests.Leads;

/// <summary>
/// Representa os dados recebidos pela API
/// quando um visitante solicita informações
/// sobre um imóvel.
/// </summary>
public sealed record CreateLeadRequest(
    int? RealEstateId,
    int? ConsultantId,
    string ClientName,
    string Email,
    string Phone,
    string Message
);
