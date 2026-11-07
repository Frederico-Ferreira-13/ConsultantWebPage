using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Leads.DTOs;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Leads.Mappings;

/// <summary>
/// Criei esta classe para converter
/// entidades Lead em DTOs da Application.
///
/// Utilizo métodos de extensão
/// para centralizar o mapeamento
/// e evitar duplicação de código.
///
/// Apenas utilizo estes DTOs depois
/// de verificar as permissões de acesso.
/// </summary>
public static class LeadMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma lead num DTO de resposta.
    ///
    /// Seleciono os dados necessários
    /// ao acompanhamento comercial,
    /// sem incluir entidades relacionadas.
    /// </summary>
    public static LeadResponseDto ToResponseDto(
        this Lead lead)
    {
        ArgumentNullException.ThrowIfNull(lead);

        return new LeadResponseDto(
            LeadId: lead.LeadId,
            RealEstateId: lead.RealEstateId,
            ConsultantId: lead.ConsultantId,
            ClientName: lead.ClientName,
            Email: lead.Contact.Email,
            Phone: lead.Contact.PhoneNumber,
            Message: lead.Message,
            Status: lead.StatusValue,
            CreatedAt: lead.CreatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de leads em DTOs.
    ///
    /// Reutilizo o mapeamento individual
    /// para manter os resultados consistentes.
    /// </summary>
    public static IReadOnlyList<LeadResponseDto> ToResponseDtos(
        this IEnumerable<Lead> leads)
    {
        ArgumentNullException.ThrowIfNull(leads);

        return leads
            .Select(lead => lead.ToResponseDto())
            .ToList();
    }
}
