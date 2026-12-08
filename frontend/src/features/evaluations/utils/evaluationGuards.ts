
import { STATUS_OPTIONS } from "../constants/evaluationStatus";

import type {
  EvaluationStatus,
  PropertyEvaluation,
} from "../types/adminEvaluation";

// ==========================================
// VALIDAR ESTADO DA AVALIAÇÃO
// ==========================================

/**
 * Verifica se o valor recebido corresponde
 * a um dos estados conhecidos da aplicação.
 *
 * O retorno "value is EvaluationStatus"
 * permite ao TypeScript reconhecer o tipo
 * depois da validação.
 */
export function isEvaluationStatus(
  value: string
): value is EvaluationStatus {
  return STATUS_OPTIONS.some(
    (status) => status === value
  );
}

// ==========================================
// VALIDAR AVALIAÇÃO RECEBIDA DA API
// ==========================================

/**
 * Verifica os campos essenciais
 * de uma avaliação recebida do Backend.
 *
 * Esta é uma validação estrutural mínima:
 * os campos opcionais não são verificados.
 */
export function isPropertyEvaluation(
  value: unknown
): value is PropertyEvaluation {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.evaluationId === "number" &&
    typeof item.clientName === "string" &&
    typeof item.status === "string"
  );
}
