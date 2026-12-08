import {
  PROPERTY_TYPES,
  TYPOLOGIES,
  CONDITIONS,
  TIME_SLOTS,
} from "../constants/marketStudyConstants";

// ==========================================
// TIPOS DERIVADOS DAS CONSTANTES
// ==========================================

export type PropertyType =
  (typeof PROPERTY_TYPES)[number];

export type Typology =
  (typeof TYPOLOGIES)[number];

export type PropertyCondition =
  (typeof CONDITIONS)[number];

export type TimeSlot =
  (typeof TIME_SLOTS)[number];

// ==========================================
// TIPOS DE CONTROLO
// ==========================================

/**
 * Identifica a etapa atual
 * do formulário de avaliação.
 */
export type StudyStep = 1 | 2;

/**
 * Representa o intervalo
 * de valores da simulação.
 */
export type PriceRange =
  readonly [number, number];

// ==========================================
// FORMULÁRIO DE AVALIAÇÃO
// ==========================================

/**
 * Representa os dados mantidos
 * no estado do formulário React.
 */
export interface MarketStudyForm {
  type: PropertyType | "";
  typology: Typology | "";
  area: string;
  condition: PropertyCondition | "";
  zone: string;
  notes: string;
  name: string;
  email: string;
  phone: string;
  selectedDay: Date | null;
  selectedTime: TimeSlot | null;
}

// ==========================================
// RESULTADO DA ESTIMATIVA
// ==========================================

/**
 * Representa os valores calculados
 * na simulação demonstrativa.
 */
export interface MarketEstimate {
  low: number;
  mid: number;
  high: number;
}

// ==========================================
// CONTRATO DO PEDIDO À API
// ==========================================

/**
 * Define os dados enviados
 * ao Backend quando o cliente
 * solicita uma avaliação imobiliária.
 */
export interface PropertyEvaluationRequest {
  consultantId: number;
  clientName: string;
  clientContact: string;
  propertyType: string;
  address: string;
  typology: string;
  area: number;
  condition: string;
  visitPreference: string;
}