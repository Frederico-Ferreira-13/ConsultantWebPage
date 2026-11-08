
/**
 * Representa o preço de um imóvel.
 */
export interface PropertyPrice {
    amount: number;
    currency: string;
}

/**
 * Representa a localização de um imóvel.
 */
export interface PropertyAddress {
  street?: string | null;
  city?: string | null;
}

export interface PropertyTypeInfo {
  typeName?: string | null;
}

/**
 * Representa uma fotografia ou vídeo
 * associado a um imóvel.
 *
 * Estes dados são fornecidos pelo Backend.
 */
export interface PropertyMedia {
  mediaId: number;
  realEstateId: number;
  mediaUrl: string;
  mediaType: string;
  isMain: boolean;
}

/**
 * Representa os dados de um imóvel
 * utilizados pelos componentes do Frontend.
 */
export interface Property {
  realEstateId: number;
  title: string;

  // Informação geral.
  description?: string | null;
  status?: string | null;
  isFeatured?: boolean;

  // Imagens e vídeos.
  thumbnailUrl?: string | null;
  videoUrl?: string | null;
  hasVideo?: boolean;

  // Link para o anúncio externo.
  externalSourceUrl?: string | null;

  // Preço e localização.
  price?: PropertyPrice | null;
  address?: PropertyAddress | null;

  // Tipo de imóvel.
  realEstateType?: PropertyTypeInfo | null;

  // Fotografias e vídeos associados.
  media?: PropertyMedia[] | null;
}

/**
 * Props do PropertyCard.tsx.
 */
export interface PropertyCardProps {
  property: Property;
  featured?: boolean;
}

/**
 * Props do PropertyVideoModal.tsx.
 */
export interface PropertyVideoModalProps {
  property: Property;
  onClose: () => void;
}

/**
 * Props do PropertyGallery.tsx.
 */
export interface PropertyGalleryProps {
  property: Property;
}
