using System;

namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.DTOs;

/// <summary>
/// Criei este DTO para representar
/// um pedido de avaliação imobiliária.
///
/// Incluí os dados necessários
/// ao acompanhamento do pedido
/// pelo consultor responsável.
///
/// Não exponho as entidades de navegação
/// Consultant e Requester.
///
/// Este DTO contém dados pessoais,
/// pelo que apenas deve ser devolvido
/// depois da verificação de autorização.
/// </summary>
public sealed record PropertyEvaluationResponseDto(
    int EvaluationId,
    int ConsultantId,
    string ClientName,
    string ClientContact,
    string PropertyType,
    string Address,
    string Typology,
    decimal Area,
    string Condition,
    string? VisitPreference,
    string Status,
    DateTime CreatedAt
);
