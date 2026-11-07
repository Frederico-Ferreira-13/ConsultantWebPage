import {getProperties, getPropertyMedia} from './realEstateService.js';

function toArray(data) {
    if (Array.isArray(data)) return data;
    if (Array.isArray(data?.value)) return data.value;
    return [];
}

function normalizeProporty(property, media) {
    const images = media.filter(
      (item) => item.mediaType?.toLowerCase() === 'image'
    );

    const videos = media.filter(
        (item) => item.mediaType?.toLowerCase() === 'video'
    );

    const mainImage = images.find((item) => item.isMain)
        ?? images[0];

        const presentationVideo = videos.find(
            (item) => item.mediaUrl?.trim()
        );

    return {
        ...property,
        media,
        thumbnailUrl:
            mainImage?.mediaUrl ??
            property.thumbnailUrl ??
            null,
        videoUrl:
            presentationVideo?.mediaUrl ??
            property.videoUrl ??
            null,
        hasVideo: Boolean(
            presentationVideo?.mediaUrl ?? property.videoUrl
        ),
    };
}

export async function getPropertiesWithPreview() {
    const response = await getProperties();
    const properties = toArray(response);

    const result = new Array(properties.length);

    let nextIndex = 0;

    async function processNext() {
        while (nextIndex < properties.length) {
            const index = nextIndex++;
            const property = properties[index];

            try {
                const mediaResponse = await getPropertyMedia(
                    property.realEstateId
                );

                result[index] = normalizeProporty(
                    property,
                    toArray(mediaResponse)
                );
            } catch (error) {
                console.warn(
                    `Não foi possível carregar os media do imóvel
                        ${property.realEstateId}.`, error
                    );

                result[index] = normalizeProporty(property, []);
            }
        }
    }

    const concurrency = matchMedia.min(4, properties.length);

    await Promise.all(
        Array.from({ length: concurrency }, () => processNext())
    );

    return result;
}
