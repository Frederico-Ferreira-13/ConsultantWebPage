import { API_BASE_URL } from "../../../config/api";

import type {
  PropertyEvaluationRequest,
} from "../types/evaluation";

import type {
  EvaluationStatus,
  PropertyEvaluation,
  UpdateEvaluationStatusRequest,
} from "../types/adminEvaluation";

import {
  isPropertyEvaluation,
} from "../utils/evaluationGuards";

// ==========================================
// SUBMETER AVALIAÇÃO - WEBSITE PÚBLICO
// ==========================================

/**
 * Envia um pedido de avaliação imobiliária
 * submetido pelo cliente.
 *
 * Não requer autenticação JWT.
 */
export async function requestPropertyEvaluation(
  request: PropertyEvaluationRequest
): Promise<void> {
  const response = await fetch(
    `${API_BASE_URL}/PropertyEvaluation`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(request),
    }
  );

  if (!response.ok) {
    const errorText = await response.text();

    throw new Error(
      errorText ||
        "Não foi possível enviar o pedido. Tente novamente."
    );
  }
}

// ==========================================
// CONSULTAR AVALIAÇÕES - ADMIN
// ==========================================

/**
 * Obtém os pedidos de avaliação
 * disponíveis para o utilizador autenticado.
 *
 * Aceita um AbortSignal para cancelar pedidos
 * quando o componente é desmontado.
 *
 * Valida a estrutura mínima de cada item
 * antes de devolver os resultados.
 */
export async function getPropertyEvaluations(
  token: string,
  signal?: AbortSignal
): Promise<PropertyEvaluation[]> {
  const response = await fetch(
    `${API_BASE_URL}/PropertyEvaluation`,
    {
      headers: {
        Authorization: `Bearer ${token}`,
      },
      signal,
    }
  );

  if (!response.ok) {
    throw new Error(
      "Não foi possível carregar as avaliações."
    );
  }

  const data: unknown = await response.json();

  if (!Array.isArray(data)) {
    throw new Error(
      "A API devolveu uma lista de avaliações inválida."
    );
  }

  if (!data.every(isPropertyEvaluation)) {
    throw new Error(
      "A API devolveu avaliações com dados inválidos."
    );
  }

  return data;
}

// ==========================================
// ATUALIZAR ESTADO - ADMIN
// ==========================================

/**
 * Atualiza o estado de uma avaliação.
 *
 * O Backend continua a ser responsável
 * por validar a alteração e as permissões.
 */
export async function updatePropertyEvaluationStatus(
  token: string,
  evaluationId: number,
  newStatus: EvaluationStatus
): Promise<void> {
  const request: UpdateEvaluationStatusRequest = {
    newStatus,
  };

  const response = await fetch(
    `${API_BASE_URL}/PropertyEvaluation/${evaluationId}/status`,
    {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(request),
    }
  );

  if (!response.ok) {
    throw new Error(
      "Não foi possível atualizar o estado desta avaliação."
    );
  }
}

// ==========================================
// ELIMINAR AVALIAÇÃO - ADMIN
// ==========================================

/**
 * Elimina um pedido de avaliação.
 *
 * A confirmação do utilizador é feita
 * pela página React, antes de chamar
 * este serviço.
 */
export async function deletePropertyEvaluation(
  token: string,
  evaluationId: number
): Promise<void> {
  const response = await fetch(
    `${API_BASE_URL}/PropertyEvaluation/${evaluationId}`,
    {
      method: "DELETE",
      headers: {
        Authorization: `Bearer ${token}`,
      },
    }
  );

  if (!response.ok) {
    throw new Error(
      "Não foi possível eliminar esta avaliação."
    );
  }
}