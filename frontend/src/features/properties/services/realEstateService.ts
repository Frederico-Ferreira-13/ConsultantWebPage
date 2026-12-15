import api from "../../../lib/api/client";

import type {
  PropertyInformationRequest,
  PropertyInformationResponse,
} from "../types/propertyInformation";

// ==========================================
// TIPOS
// ==========================================

/**
 * Filtros disponíveis na pesquisa de imóveis.
 *
 * Todas as propriedades são opcionais
 * porque o utilizador pode pesquisar
 * sem preencher todos os filtros.
 */
export interface SearchPropertiesParams {
  city?: string;
  maxPrice?: number;
  rooms?: number;
}

/**
 * Dados necessários para adicionar
 * um comentário a um imóvel.
 */
export interface PropertyCommentRequest {
  commentText: string;
}


/**
 * Dados enviados para solicitar
 * uma visita a um imóvel.
 *
 * A data deve ser fornecida no
 * formato ISO 8601.
 */
export interface PropertyVisitRequest {
  preferredDate: string;
}

// ==========================================
// LISTAR IMÓVEIS
// ==========================================

/**
 * Obtém todos os imóveis disponibilizados
 * pelo Backend.
 */
export const getProperties = async ():
  Promise<unknown> => {

  const response = await api.get<unknown>(
    "/RealEstate", {
      params: {
        consultantId: 1, 
        page: 1,
        pageSize: 20,
      },
    }
  );

  return response.data;
};

// ==========================================
// OBTER IMÓVEL POR ID
// ==========================================

/**
 * Obtém os detalhes de um imóvel
 * através do seu identificador.
 */
export const getPropertyById = async (
  id: number
): Promise<unknown> => {

  const response = await api.get<unknown>(
    `/RealEstate/${id}`
  );

  return response.data;
};

// ==========================================
// PESQUISAR IMÓVEIS
// ==========================================

/**
 * Pesquisa imóveis através dos filtros:
 *
 * - Cidade.
 * - Preço máximo.
 * - Número de quartos.
 *
 * Apenas envia os parâmetros definidos.
 */
export const searchProperties = async ({
  city,
  maxPrice,
  rooms,
}: SearchPropertiesParams = {}):
  Promise<unknown> => {

  const params: SearchPropertiesParams = {};

  if (city?.trim()) {
    params.city = city.trim();
  }

  if (maxPrice !== undefined && maxPrice !== null) {
    params.maxPrice = maxPrice;
  }

  if (rooms !== undefined && rooms !== null) {
    params.rooms = rooms;
  }

  const response = await api.get<unknown>(
    "/RealEstate/search",
    {
      params,
    }
  );

  return response.data;
};

// ==========================================
// IMÓVEIS POR CATEGORIA
// ==========================================

/**
 * Obtém os imóveis associados
 * a uma determinada categoria.
 */
export const getPropertiesByCategory = async (
  categoryId: number
): Promise<unknown> => {

  const response = await api.get<unknown>(
    `/RealEstate/category/${categoryId}`
  );

  return response.data;
};

// ==========================================
// FOTOGRAFIAS E VÍDEOS
// ==========================================

/**
 * Obtém os ficheiros multimédia
 * associados a um imóvel.
 *
 * Utilizado pelo PropertyPreviewService,
 * PropertyCard e PropertyGallery.
 */
export const getPropertyMedia = async (
  id: number
): Promise<unknown> => {

  const response = await api.get<unknown>(
    `/RealEstateMedia/property/${id}`
  );

  return response.data;
};

// ==========================================
// CATEGORIAS DO IMÓVEL
// ==========================================

/**
 * Obtém as categorias associadas
 * a um imóvel específico.
 */
export const getPropertyCategories = async (
  id: number
): Promise<unknown> => {

  const response = await api.get<unknown>(
    `/RealEstate/${id}/categories`
  );

  return response.data;
};

// ==========================================
// COMENTÁRIOS
// ==========================================

/**
 * Obtém os comentários associados
 * a um determinado imóvel.
 */
export const getPropertyComments = async (
  id: number
): Promise<unknown> => {

  const response = await api.get<unknown>(
    `/RealEstate/${id}/comments`
  );

  return response.data;
};

/**
 * Adiciona um comentário a um imóvel.
 */
export const addPropertyComment = async (
  id: number,
  commentText: string
): Promise<unknown> => {

  if (!commentText.trim()) {
    throw new Error(
      "O comentário não pode estar vazio."
    );
  }

  const request: PropertyCommentRequest = {
    commentText: commentText.trim(),
  };

  const response = await api.post<unknown>(
    `/RealEstate/${id}/comments`,
    request
  );

  return response.data;
};

// ==========================================
// PEDIDO DE INFORMAÇÕES
// ==========================================

/**
 * Envia um pedido de informações
 * sobre um determinado imóvel.
 *
 * Os dados são encaminhados para
 * o Backend através da API.
 */
export const requestPropertyInformation = async (
  id: number,
  data: PropertyInformationRequest
): Promise<PropertyInformationResponse> => {

  if (!Number.isSafeInteger(id) || id <= 0) {
    throw new Error(
      "O identificador do imóvel é inválido."
    );
  }

  const request: PropertyInformationRequest = {
    clientName: data.clientName.trim(),
    email: data.email.trim(),
    phone: data.phone.trim(),
    message: data.message.trim(),
  };

  if (
    !request.clientName ||
    !request.email ||
    !request.phone ||
    !request.message
  ) {
    throw new Error(
      "Preencha todos os campos obrigatórios."
    );
  }

  const response =
    await api.post<PropertyInformationResponse>(
      `/RealEstate/${id}/information`,
      request
    );

  return response.data;
};

// ==========================================
// MARCAÇÃO DE VISITAS
// ==========================================

/**
 * Solicita uma visita a um imóvel.
 *
 * A data é recebida no formato ISO 8601
 * e enviada para o Backend.
 */
export const scheduleVisit = async (
  id: number,
  preferredDateIso: string
): Promise<unknown> => {

  if (!preferredDateIso.trim()) {
    throw new Error(
      "É necessário indicar uma data para a visita."
    );
  }

  const request: PropertyVisitRequest = {
    preferredDate: preferredDateIso,
  };

  const response = await api.post<unknown>(
    `/RealEstate/${id}/visit`,
    request
  );

  return response.data;
};
