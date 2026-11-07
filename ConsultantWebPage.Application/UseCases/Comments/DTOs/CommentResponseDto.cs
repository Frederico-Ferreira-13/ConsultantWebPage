using System;

namespace ConsultantWebPage.Application.UseCases.Comments.DTOs;

/// <summary>
/// Criei este DTO para representar
/// os comentários públicos dos imóveis.
///
/// Utilizo este objeto para devolver
/// apenas os dados necessários à apresentação
/// de um comentário no frontend.
///
/// Não incluo o texto original do comentário,
/// os dados internos de moderação
/// nem as propriedades de navegação
/// para outras entidades.
/// </summary>
public sealed record CommentResponseDto(
    int CommentId,
    int RealEstateId,
    int UserId,
    int? ParentCommentId,
    string CommentText,
    DateTime CreatedAt,
    DateTime LastUpdatedAt,
    bool IsEdited
);
