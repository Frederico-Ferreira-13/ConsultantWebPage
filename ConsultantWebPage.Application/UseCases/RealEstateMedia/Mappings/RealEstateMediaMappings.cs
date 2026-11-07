using ConsultantWebPage.Application.UseCases.RealEstateMedia.DTOs;
using ConsultantWebPage.Domain.Entities;
using RealEstatMediaEntity = ConsultantWebPage.Domain.Entities.RealEstateMedia;

namespace ConsultantWebPage.Application.UseCases.RealEstateMedia.Mappings;
public static class RealEstateMediaMappings
{
    public static RealEstateMediaResponseDto ToResponseDto(
        this RealEstatMediaEntity media)
    {
        ArgumentNullException.ThrowIfNull(media);

        return new RealEstateMediaResponseDto(
            MediaId: media.MediaId,
            RealEstateId: media.RealEstateId,
            MediaUrl: media.MediaUrl,
            MediaType: media.MediaType,
            IsMain: media.IsMain);
    }

    public static IReadOnlyList<RealEstateMediaResponseDto>
        ToResponseDtos(
            this IEnumerable<RealEstatMediaEntity> media)
    {
        ArgumentNullException.ThrowIfNull(media);

        return media
            .Select(item => item.ToResponseDto())
            .ToList();
    }
}
