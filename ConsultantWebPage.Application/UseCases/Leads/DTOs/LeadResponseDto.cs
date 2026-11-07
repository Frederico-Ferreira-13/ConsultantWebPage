using System;

namespace ConsultantWebPage.Application.UseCases.Leads.DTOs;

/// <summary>
/// Criei este DTO para representar
/// os dados de uma lead nas operações
/// de acompanhamento comercial.
///
/// Incluí as informações necessárias
/// ao consultor responsável e ao administrador,
/// evitando devolver diretamente
/// a entidade do Domain.
///
/// Este DTO contém dados pessoais
/// e só deve ser disponibilizado
/// através de operações autorizadas.
/// </summary>
public sealed record LeadResponseDto(
    int LeadId,
    int? RealEstateId,
    int? ConsultantId,
    string ClientName,
    string Email,
    string Phone,
    string Message,
    string Status,
    DateTime CreatedAt
);
