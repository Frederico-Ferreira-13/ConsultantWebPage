import {
  FILTER_OPTIONS,
  STATUS_LABELS,
} from "../../constants/evaluationStatus";

import type {
  EvaluationFilter,
  EvaluationStatus,
} from "../../types/adminEvaluation";

// ==========================================
// PROPS
// ==========================================

interface EvaluationFiltersProps {
  activeFilter: EvaluationFilter;

  counts: Record<EvaluationStatus, number>;

  onFilterChange: (
    filter: EvaluationFilter
  ) => void;
}

// ==========================================
// COMPONENTE
// ==========================================

/**
 * Apresenta os filtros administrativos
 * dos pedidos de avaliação imobiliária.
 *
 * Responsabilidades:
 * - Mostrar os estados disponíveis.
 * - Apresentar os contadores.
 * - Identificar o filtro selecionado.
 * - Comunicar alterações à página.
 *
 * Não carrega avaliações da API
 * nem mantém o estado dos filtros.
 */
export default function EvaluationFilters({
  activeFilter,
  counts,
  onFilterChange,
}: EvaluationFiltersProps) {
  return (
    <div
      className="flex flex-wrap items-center gap-2"
      aria-label="Filtrar avaliações por estado"
    >
      {FILTER_OPTIONS.map((status) => {
        const label =
          status === "Todos"
            ? "Todos"
            : STATUS_LABELS[status];

        const selected =
          activeFilter === status;

        return (
          <button
            key={status}
            type="button"
            onClick={() =>
              onFilterChange(status)
            }
            aria-pressed={selected}
            className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
              selected
                ? "border-accent bg-accent text-white shadow-sm shadow-accent/15"
                : "border-white/15 bg-white/5 text-surface/75 hover:border-accent/50 hover:bg-accent/10 hover:text-white"
            }`}
          >
            {label}

            {status !== "Todos" && (
              <span className="ml-1.5 opacity-75">
                ({counts[status]})
              </span>
            )}
          </button>
        );
      })}
    </div>
  );
}