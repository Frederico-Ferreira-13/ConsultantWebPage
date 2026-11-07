namespace ConsultantWebPage.Application.UseCases.PropertyEvaluations.Queries.GetPendingEvaluations;

/// <summary>
/// Criei esta Query para consultar
/// os pedidos de avaliação pendentes
/// de um consultor imobiliário.
///
/// A autorização será verificada
/// pelo handler antes da consulta.
/// </summary>
public sealed record GetPendingEvaluationsQuery(
    int ConsultantId
);
