import EvaluationStatusBadge from "./EvaluationStatusBadge";

import {
  STATUS_OPTIONS,
  STATUS_LABELS,
} from "../../constants/evaluationStatus";

import type {
  EvaluationStatus,
  PropertyEvaluation,
} from "../../types/adminEvaluation";

import {
  isEvaluationStatus,
} from "../../utils/evaluationGuards";

// ==========================================
// PROPS
// ==========================================

interface EvaluationCardProps {
  evaluation: PropertyEvaluation;
  updatingId: number | null;

  onStatusChange: (
    evaluationId: number,
    newStatus: EvaluationStatus
  ) => Promise<void>;

  onDelete: (
    evaluationId: number
  ) => Promise<void>;
}

// ==========================================
// FORMATAR DATA
// ==========================================

function formatDate(
  value?: string | null
): string {
  if (!value) {
    return "";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleDateString("pt-PT", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

// ==========================================
// COMPONENTE
// ==========================================

export default function EvaluationCard({
  evaluation,
  updatingId,
  onStatusChange,
  onDelete,
}: EvaluationCardProps) {
  const isProcessing =
    updatingId === evaluation.evaluationId;

  const actionsDisabled =
    updatingId !== null;

  return (
    <article className="flex flex-col gap-3 px-6 py-5 transition-colors duration-300 hover:bg-white/5 md:flex-row md:items-start md:gap-6">

      {/* =====================================
          INFORMAÇÃO DA AVALIAÇÃO
         ===================================== */}

      <div className="min-w-0 flex-1">

        {/* NOME E ESTADO */}

        <div className="mb-2 flex flex-wrap items-center gap-2">
          <p className="truncate text-sm font-semibold text-white">
            {evaluation.clientName}
          </p>

          <EvaluationStatusBadge
            status={evaluation.status}
          />
        </div>

        {/* CONTACTO */}

        <p className="truncate text-xs text-surface/60">
          {evaluation.clientContact ?? "—"}
        </p>

        {/* DADOS DO IMÓVEL */}

        <p className="mt-2 text-xs text-surface/75">
          {[
            evaluation.propertyType,
            evaluation.typology,
            evaluation.area != null
              ? `${evaluation.area} m²`
              : null,
            evaluation.condition,
          ]
            .filter(Boolean)
            .join(" · ")}
        </p>

        {/* MORADA */}

        {evaluation.address && (
          <p className="mt-1 text-xs text-surface/60">
            📍 {evaluation.address}
          </p>
        )}

        {/* PREFERÊNCIA DE VISITA */}

        {evaluation.visitPreference && (
          <p className="mt-2 text-xs text-accent">
            🗓 Visita preferida:{" "}
            {evaluation.visitPreference}
          </p>
        )}

        {/* DATA DE CRIAÇÃO */}

        {evaluation.createdAt && (
          <p className="mt-2 text-[11px] text-surface/50">
            {formatDate(evaluation.createdAt)}
          </p>
        )}
      </div>

      {/* =====================================
          AÇÕES ADMINISTRATIVAS
         ===================================== */}

      <div className="flex shrink-0 items-center gap-2">

        {/* ALTERAR ESTADO */}

        <select
          value={evaluation.status}
          onChange={(event) => {
            const newStatus =
              event.target.value;

            if (isEvaluationStatus(newStatus)) {
              void onStatusChange(
                evaluation.evaluationId,
                newStatus
              );
            }
          }}
          disabled={actionsDisabled}
          aria-label={`Alterar estado da avaliação de ${evaluation.clientName}`}
          className="rounded-lg border border-white/15 bg-primary px-3 py-2 text-xs text-white transition-colors duration-300 focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20 disabled:cursor-not-allowed disabled:opacity-50"
        >
          {!isEvaluationStatus(
            evaluation.status
          ) && (
            <option value={evaluation.status}>
              {evaluation.status}
            </option>
          )}

          {STATUS_OPTIONS.map((status) => (
            <option
              key={status}
              value={status}
            >
              {STATUS_LABELS[status]}
            </option>
          ))}
        </select>

        {/* ELIMINAR */}

        <button
          type="button"
          onClick={() =>
            void onDelete(evaluation.evaluationId)
          }
          disabled={actionsDisabled}
          className="rounded-lg border border-red-500/25 bg-red-500/10 px-3 py-2 text-xs font-medium text-red-400 transition-all duration-300 hover:bg-red-500/20 disabled:cursor-not-allowed disabled:opacity-50"
        >
          {isProcessing
            ? "A processar..."
            : "Eliminar"}
        </button>
      </div>
    </article>
  );
}