
/**
 * Estados possíveis de um pedido
 * de avaliação imobiliária.
 */
export type EvaluationStatus =
  | "Pending"
  | "Completed"
  | "Cancelled";

/**
 * Estados disponíveis para filtragem.
 * Inclui a opção para apresentar todos.
 */
export type EvaluationFilter =
  | "Todos"
  | EvaluationStatus;

/**
 * Representa uma avaliação recebida
 * do Backend.
 */
export interface PropertyEvaluation {
  evaluationId: number;
  clientName: string;
  clientContact?: string | null;
  propertyType?: string | null;
  typology?: string | null;
  area?: number | null;
  condition?: string | null;
  address?: string | null;
  visitPreference?: string | null;
  createdAt?: string | null;
  status: string;
}

/**
 * DTO utilizado para atualizar
 * o estado de uma avaliação.
 */
export interface UpdateEvaluationStatusRequest {
  newStatus: EvaluationStatus;
}
