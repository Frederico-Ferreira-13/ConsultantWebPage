import axios from "axios";
import api from "../../../lib/api/client";

// ==========================================
// TIPOS
// ==========================================

/**
 * Dados enviados para criar ou atualizar
 * a classificação de um imóvel.
 */
export interface RatingRequest {
  realEstateId: number;
  stars: number;
}

// ==========================================
// OBTER CLASSIFICAÇÃO MÉDIA
// ==========================================

/**
 * Obtém a classificação média
 * atribuída a um imóvel.
 *
 * @param realEstateId - Identificador do imóvel.
 * @returns Resposta da API.
 */
export const getAverageRating = async (
  realEstateId: number
): Promise<unknown> => {
  const response = await api.get<unknown>(
    `/Ratings/property/${realEstateId}/average`
  );

  return response.data;
};

// ==========================================
// OBTER AVALIAÇÃO DO UTILIZADOR
// ==========================================

/**
 * Obtém a avaliação de um utilizador
 * para um determinado imóvel.
 *
 * Se o Backend devolver 404, considera
 * que ainda não existe uma avaliação.
 *
 * Os restantes erros são propagados.
 */
export const getUserRating = async (
  realEstateId: number,
  userId: number
): Promise<unknown | null> => {
  try {
    const response = await api.get<unknown>(
      `/Ratings/property/${realEstateId}/user/${userId}`
    );

    return response.data;
  } catch (error: unknown) {
    if (
      axios.isAxiosError(error) &&
      error.response?.status === 404
    ) {
      return null;
    }

    throw error;
  }
};

// ==========================================
// ADICIONAR OU ATUALIZAR AVALIAÇÃO
// ==========================================

/**
 * Cria ou atualiza a avaliação
 * de um imóvel.
 *
 * A classificação deve estar
 * compreendida entre 1 e 5 estrelas.
 */
export const addOrUpdateRating = async (
  realEstateId: number,
  stars: number
): Promise<unknown> => {
  if (
    !Number.isInteger(stars) ||
    stars < 1 ||
    stars > 5
  ) {
    throw new Error(
      "A classificação deve ser entre 1 e 5 estrelas."
    );
  }

  const request: RatingRequest = {
    realEstateId,
    stars,
  };

  const response = await api.post<unknown>(
    "/Ratings",
    request
  );

  return response.data;
};
