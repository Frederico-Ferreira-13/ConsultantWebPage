using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;
using PropertyEvaluationEntity =
    ConsultantWebPage.Domain.Entities.PropertyEvaluations;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Mappings;

/// <summary>
/// Criei esta classe para converter
/// entidades PropertyEvaluations
/// em DTOs da Application.
///
/// Utilizo métodos de extensão
/// para centralizar o mapeamento
/// e evitar duplicação de código.
///
/// Não incluo as propriedades de navegação
/// para impedir a exposição de objetos
/// relacionados desnecessários.
/// </summary>
public static class PropertyEvaluationMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma avaliação num DTO de resposta.
///
/// Utilizo StatusValue porque representa
/// o estado já validado e persistido
/// na entidade.
/// </summary>
    public static PropertyEvaluationResponseDto ToResponseDto(
        this PropertyEvaluationEntity evaluation)
    {
        ArgumentNullException.ThrowIfNull(evaluation);

        return new PropertyEvaluationResponseDto(
            EvaluationId: evaluation.EvaluationId,
            ConsultantId: evaluation.ConsultantId,
            ClientName: evaluation.ClientName,
            ClientContact: evaluation.ClientContact,
            PropertyType: evaluation.PropertyType,
            Address: evaluation.Address,
            Typology: evaluation.Typology,
            Area: evaluation.Area,
            Condition: evaluation.Condition,
            VisitPreference: evaluation.VisitPreference,
            Status: evaluation.StatusValue,
            CreatedAt: evaluation.CreatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de avaliações
    /// numa coleção de DTOs.
///
/// Reutilizo o mapeamento individual
/// para manter as respostas consistentes.
/// </summary>
    public static IReadOnlyList<PropertyEvaluationResponseDto>
        ToResponseDtos(
            this IEnumerable<PropertyEvaluationEntity> evaluations)
    {
        ArgumentNullException.ThrowIfNull(evaluations);

        return evaluations
            .Select(evaluation => evaluation.ToResponseDto())
            .ToList();
    }
}
