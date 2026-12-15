using System;

namespace ConsultantWebPage.Application.UseCases.Leads.DTOs;

/// <summary>
/// Representa uma alteração de responsável
/// por uma Lead.
///
/// Apenas transporta dados de consulta.
/// Não permite alterar o histórico.
/// </summary>
public sealed record LeadAssignmentHistoryResponseDto(
    int LeadAssignmentHistoryId,
    int LeadId,
    int? PreviousConsultantId,
    int NewConsultantId,
    int AssignedByUserId,
    DateTime AssignedAtUtc
);