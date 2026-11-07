using System;
using ConsultantWebPage.Application.UseCases.AboutMe.DTOs;
using AboutMeEntity = ConsultantWebPage.Domain.Entities.AboutMe;

namespace ConsultantWebPage.Application.UseCases.AboutMe.Mappings;

/// <summary>
/// Criei esta classe para centralizar
/// a conversão da entidade AboutMe
/// para os DTOs utilizados pela Application.
///
/// Utilizo métodos de extensão para manter
/// o mapeamento simples, explícito
/// e sem dependências de bibliotecas externas.
/// </summary>
public static class AboutMeMappings
{
    /// <summary>
    /// Defini este método para converter
    /// uma entidade AboutMe num DTO de resposta.
///
/// Seleciono apenas as propriedades
/// que pretendo disponibilizar à API.
///
/// Não incluo a propriedade de navegação User,
/// evitando expor informações adicionais
/// sobre o utilizador associado.
/// </summary>
    public static AboutMeResponseDto ToResponseDto(
        this AboutMeEntity profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        return new AboutMeResponseDto(
            Id: profile.Id,
            UserId: profile.UserId,
            Bio: profile.Bio,
            ProfileImageUrl: profile.ProfileImageUrl,
            YearsOfExperience: profile.YearsOfExperience,
            LinkedInUrl: profile.LinkedInUrl,
            InstagramUrl: profile.InstagramUrl,
            XUrl: profile.XUrl,
            FacebookUrl: profile.FacebookUrl
        );
    }
}
