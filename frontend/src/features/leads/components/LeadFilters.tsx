import {
  FILTER_OPTIONS,
  SCOPE_OPTIONS,
  STATUS_LABELS,
} from "../constants/leadStatus";

import type {
  LeadFilter,
  LeadScope,
  LeadStatus,
} from "../types/lead";

interface LeadFiltersProps {
  isAdmin: boolean;

  activeFilter: LeadFilter;

  onFilterChange: (
    filter: LeadFilter
  ) => void;

  activeScope: LeadScope;

  onScopeChange: (
    scope: LeadScope
  ) => void;

  counts: Record<LeadStatus, number>;
}

export default function LeadFilters({
  isAdmin,
  activeFilter,
  onFilterChange,
  activeScope,
  onScopeChange,
  counts,
}: LeadFiltersProps) {

  const getButtonStyle = (
    active: boolean
  ): string =>
    `rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
      active
        ? "border-accent bg-accent text-white shadow-sm shadow-accent/15"
        : "border-white/15 bg-white/5 text-surface/75 hover:border-accent/50 hover:bg-accent/10 hover:text-white"
    }`;

  return (
    <div className="space-y-5">

      {/* FILTROS DE RESPONSABILIDADE */}
      {isAdmin && (
        <div className="space-y-3">
          <p className="text-xs font-semibold uppercase tracking-wide text-surface/50">
            Responsabilidade
          </p>

          <div
            className="flex flex-wrap items-center gap-2"
            role="group"
            aria-label="Filtrar leads por responsabilidade"
          >
            {SCOPE_OPTIONS.map((option) => (
              <button
                key={option.value}
                type="button"
                aria-pressed={
                  activeScope === option.value
                }
                onClick={() =>
                  onScopeChange(option.value)
                }
                className={getButtonStyle(
                  activeScope === option.value
                )}
              >
                {option.label}
              </button>
            ))}
          </div>
        </div>
      )}

      {/* FILTROS POR ESTADO */}
      <div className="space-y-3">
        <p className="text-xs font-semibold uppercase tracking-wide text-surface/50">
          Estado
        </p>

        <div
          className="flex flex-wrap items-center gap-2"
          role="group"
          aria-label="Filtrar leads por estado"
        >
          {FILTER_OPTIONS.map((status) => (
            <button
              key={status}
              type="button"
              aria-pressed={
                activeFilter === status
              }
              onClick={() =>
                onFilterChange(status)
              }
              className={getButtonStyle(
                activeFilter === status
              )}
            >
              {status === "Todos"
                ? "Todos"
                : STATUS_LABELS[status]}

              {status !== "Todos" && (
                <span className="ml-1.5 opacity-75">
                  ({counts[status]})
                </span>
              )}
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}