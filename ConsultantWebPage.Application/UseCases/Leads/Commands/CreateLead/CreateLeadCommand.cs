namespace ConsultantWebPage.Application.UseCases.Leads.Commands.CreateLead;

public record CreateLeadCommand(
    int? RealEstateId,
    int? ConsultantId,
    string ClientName,
    string Email,
    string Phone,
    string Message
);
