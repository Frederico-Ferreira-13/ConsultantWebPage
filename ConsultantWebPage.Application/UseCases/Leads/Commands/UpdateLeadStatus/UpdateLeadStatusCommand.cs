namespace ConsultantWebPage.Application.UseCases.Leads.Commands.UpdateLeadStatus;

public record UpdateLeadStatusCommand(int LeadId, string NewStatus);
