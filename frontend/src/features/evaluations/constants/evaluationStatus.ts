import type {
  EvaluationStatus,
  EvaluationFilter,
} from "../types/adminEvaluation";

// ==========================================
// ESTADOS POSSÍVEIS
// ==========================================

export const STATUS_OPTIONS: EvaluationStatus[] = [
  "Pending",
  "Completed",
  "Cancelled",
];

// ==========================================
// FILTROS
// ==========================================

export const FILTER_OPTIONS: EvaluationFilter[] = [
  "Todos",
  ...STATUS_OPTIONS,
];

// ==========================================
// NOMES EM PORTUGUÊS
// ==========================================

export const STATUS_LABELS: Record<
  EvaluationStatus,
  string
> = {
  Pending: "Pendente",
  Completed: "Concluída",
  Cancelled: "Cancelada",
};

// ==========================================
// ESTILOS VISUAIS
// ==========================================

export const STATUS_STYLES: Record<
  EvaluationStatus,
  string
> = {
  Pending:
    "border-accent/30 bg-accent/10 text-accent",

  Completed:
    "border-emerald-500/25 bg-emerald-500/10 text-emerald-400",

  Cancelled:
    "border-white/15 bg-white/5 text-surface/60",
};

// ==========================================
// ESTILO PADRÃO
// ==========================================

export const DEFAULT_STATUS_STYLE =
  "border-white/15 bg-white/5 text-surface/60";