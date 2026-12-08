
import {
  getProperties,
  getPropertyMedia,
} from "./realEstateService";

import type {
  Property,
  PropertyMedia,
} from "../types/property";

// ==========================================
// TIPOS
// ==========================================

/**
 * Representa um imóvel preparado
 * para apresentação no catálogo.
 */
export interface PropertyWithPreview extends Property {
  hasVideo: boolean;
}

/**
 * Representa uma resposta que pode conter
 * diretamente uma lista ou uma propriedade value.
 */
interface CollectionResponse<T> {
  value?: T[];
  items?: T[];
}

function toArray<T>(data: unknown): T[] {
  if (Array.isArray(data)) {
    return data as T[];
  }

  if (
    typeof data !== "object" ||
    data === null   
  ) {
    return [];
  }

  const response = data as CollectionResponse<T>;

  if (Array.isArray(response.items)) {
    return response.items;
  }

  if (Array.isArray(response.value)) {
    return response.value;
  }

  return [];
}

// ==========================================
// NORMALIZAR DADOS DO IMÓVEL
// ==========================================

/**
 * Combina os dados do imóvel com
 * as fotografias e vídeos associados.
 *
 * Determina:
 * - Fotografia principal.
 * - Vídeo de apresentação.
 * - Existência de vídeo.
 */
function normalizeProperty(
  property: Property,
  media: PropertyMedia[]
): PropertyWithPreview {
  // Fotografias associadas ao imóvel.
  const images = media.filter(
    (item) =>
      item.mediaType?.toLowerCase() === "image"
  );

  // Vídeos associados ao imóvel.
  const videos = media.filter(
    (item) =>
      item.mediaType?.toLowerCase() === "video"
  );

  // Dá prioridade à imagem principal.
  // Se não existir, utiliza a primeira.
  const mainImage =
    images.find((item) => item.isMain) ??
    images[0];

  // Seleciona o primeiro vídeo
  // que tenha um endereço válido.
  const presentationVideo = videos.find(
    (item) => Boolean(item.mediaUrl?.trim())
  );

  // Imagem de capa.
  const thumbnailUrl =
    mainImage?.mediaUrl ??
    property.thumbnailUrl ??
    null;

  // Vídeo de apresentação.
  const videoUrl =
    presentationVideo?.mediaUrl ??
    property.videoUrl ??
    null;

  // Devolve o imóvel com os media
  // e os dados necessários para o preview.
  return {
    ...property,
    media,
    thumbnailUrl,
    videoUrl,
    hasVideo: Boolean(videoUrl?.trim()),
  };
}

// ==========================================
// CARREGAR IMÓVEIS COM PREVIEW
// ==========================================

/**
 * Obtém os imóveis e os respetivos media.
 *
 * Limita a quatro o número de pedidos
 * de media executados em simultâneo.
 *
 * Preserva a ordem original dos imóveis.
 *
 * Se falhar o carregamento dos media de
 * um imóvel, os restantes continuam.
 */
export async function getPropertiesWithPreview():
  Promise<PropertyWithPreview[]> {

  // ========================================
  // 1. OBTER IMÓVEIS DA API
  // ========================================

  // Obtém os imóveis através da API.
  const response: unknown = await getProperties();

  console.log(
    "[DEBUG PREVIEW] Resposta original:",
    response
  );

  // ========================================
  // 2. EXTRAIR E NORMALIZAR IMÓVEIS
  // ========================================

  /**
   * O Backend devolve:
   *
   * price: 200000
   * currency: "EUR"
   *
   * O Frontend espera:
   *
   * price: {
   *   amount: 200000,
   *   currency: "EUR"
   * }
   */ 

  const properties = toArray<Property>(response).map(
  (property) => {
    const rawProperty = property as unknown as {
      price: unknown;
      currency?: string;
    };

    if (typeof rawProperty.price === "number") {
      return {
        ...property,
        price: {
          amount: rawProperty.price,
          currency: rawProperty.currency ?? "EUR",
        },
      };
    }

    return property;
  });
    console.log(
      "[DEBUG PREVIEW] Imóveis normalizados:",
      properties
  );

  // ========================================
  // 3. PREPARAR RESULTADOS
  // ========================================

  // Prepara a lista de resultados.
  const result: PropertyWithPreview[] =
    new Array<PropertyWithPreview>(properties.length);

  // Índice do próximo imóvel a processar.
  let nextIndex = 0;

  // ========================================
  // PROCESSAMENTO DOS MEDIA
  // ========================================

  async function processNext(): Promise<void> {
    while (nextIndex < properties.length) {
      const index = nextIndex++;

      const property = properties[index];

      try {
        // Obtém os media do imóvel.
        const mediaResponse: unknown =
          await getPropertyMedia(
            property.realEstateId
          );

        const media =
          toArray<PropertyMedia>(mediaResponse);

        // Normaliza os dados recebidos.
        result[index] = normalizeProperty(
          property,
          media
        );
      } catch (error: unknown) {
        console.warn(
          `Não foi possível carregar os media do imóvel ${property.realEstateId}.`,
          error
        );

        // Mantém o imóvel na lista,
        // mesmo que falhem os seus media.
        result[index] = normalizeProperty(
          property,
          []
        );
      }
    }
  }

  // ========================================
  // CONTROLAR PEDIDOS SIMULTÂNEOS
  // ========================================

  /**
   * Define o número máximo de processos
   * em simultâneo.
   *
   * Exemplo:
   * 10 imóveis -> 4 processos.
   * 2 imóveis  -> 2 processos.
   * 0 imóveis  -> 0 processos.
   */
  const concurrency = Math.min(
    4,
    properties.length
  );

  // Executa os processos em paralelo.
  await Promise.all(
    Array.from(
      { length: concurrency },
      () => processNext()
    )
  );

  // Devolve os imóveis preparados
  // para apresentação no catálogo.
  return result;
}
