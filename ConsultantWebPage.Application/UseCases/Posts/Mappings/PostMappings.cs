using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.UseCases.Posts.Mappings;

/// <summary>
/// Criei esta classe para converter
/// entidades Post em DTOs de resposta.
///
/// Utilizo métodos de extensão para centralizar
/// o mapeamento e evitar duplicação de código.
///
/// Não incluo a propriedade Author,
/// que representa uma entidade Users.
/// </summary>
public static class PostMappings
{
    /// <summary>
    /// Defini este método para converter
    /// um artigo num DTO da Application.
    /// </summary>
    public static PostResponseDto ToResponseDto(this Post post)
    {
        ArgumentNullException.ThrowIfNull(post);

        return new PostResponseDto(
            PostId: post.PostId,
            AuthorId: post.AuthorId,
            CategoryId: post.CategoryId,
            Title: post.Title,
            Slug: post.Slug,
            Content: post.Content,
            Summary: post.Summary,
            ImageUrl: post.ImageUrl,
            Status: post.Status,
            IsPublished: post.IsPublished,
            ViewCount: post.ViewCount,
            CreatedAt: post.CreatedAt,
            LastUpdatedAt: post.LastUpdatedAt
        );
    }

    /// <summary>
    /// Defini este método para converter
    /// uma coleção de artigos em DTOs,
    /// reutilizando o mapeamento individual.
    /// </summary>
    public static IReadOnlyList<PostResponseDto> ToResponseDtos(
        this IEnumerable<Post> posts)
    {
        ArgumentNullException.ThrowIfNull(posts);

        return posts
            .Select(post => post.ToResponseDto())
            .ToList();
    }
}
