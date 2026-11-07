using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Comments.DTOs;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão dos comentários
/// para os DTOs da Application.
///
/// Utilizo métodos de extensão
/// para manter os mapeamentos
/// simples e explícitos.
///
/// Evito expor propriedades internas
/// da entidade Comment nas respostas públicas.
/// </summary>
public static class CommentMappings
{
    /// <summary>
    /// Defini este método para converter
    /// um comentário num DTO público.
///
/// Seleciono apenas os dados necessários
/// à apresentação do comentário
/// na página do imóvel.
/// </summary>
    public static CommentResponseDto ToResponseDto(
        this CommentEntity comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        return new CommentResponseDto(
            CommentId: comment.CommentId,
            RealEstateId: comment.RealEstateId,
            UserId: comment.UserId,
            ParentCommentId: comment.ParentCommentId,
            CommentText: comment.CommentText,
            CreatedAt: comment.CreatedAt,
            LastUpdatedAt: comment.LastUpdatedAt,
            IsEdited: comment.IsEdited
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de comentários
    /// numa coleção de DTOs públicos.
///
/// Reutilizo ToResponseDto para evitar
/// duplicação da lógica de mapeamento.
/// </summary>
    public static IReadOnlyList<CommentResponseDto> ToResponseDtos(
        this IEnumerable<CommentEntity> comments)
    {
        ArgumentNullException.ThrowIfNull(comments);

        return comments
            .Select(comment => comment.ToResponseDto())
            .ToList();
    }
}
