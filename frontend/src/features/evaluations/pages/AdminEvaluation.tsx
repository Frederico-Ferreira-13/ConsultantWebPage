import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";

import { useAuth } from "../../auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

/**
 * Estados disponíveis para os pedidos
 * de avaliação imobiliária.
 */
type EvaluationStatus =
  | "Pending"
  | "Completed"
  | "Cancelled";

type EvaluationFilter =
  | "Todos"
  | EvaluationStatus;

/**
 * Estrutura dos pedidos de avaliação
 * recebidos através da API.
 *
 * Confirmar posteriormente com o DTO
 * do Backend.
 */
interface PropertyEvaluation {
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

interface StatusBadgeProps {
  status: string;
}

interface UpdateEvaluationStatusRequest {
  newStatus: EvaluationStatus;
}

// ==========================================
// CONSTANTES
// ==========================================

const STATUS_OPTIONS: EvaluationStatus[] = [
  "Pending",
  "Completed",
  "Cancelled",
];

const FILTER_OPTIONS: EvaluationFilter[] = [
  "Todos",
  ...STATUS_OPTIONS,
];

const STATUS_LABELS: Record<
  EvaluationStatus,
  string
> = {
  Pending: "Pendente",
  Completed: "Concluída",
  Cancelled: "Cancelada",
};

/**
 * Mantemos verde para avaliações concluídas
 * e um tom neutro para as canceladas.
 *
 * As avaliações pendentes utilizam
 * o cobre oficial da marca.
 */
const STATUS_STYLES: Record<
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

const DEFAULT_STATUS_STYLE =
  "border-white/15 bg-white/5 text-surface/60";

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

function isEvaluationStatus(
  value: string
): value is EvaluationStatus {
  return STATUS_OPTIONS.some(
    (status) => status === value
  );
}

/**
 * Verifica os campos essenciais
 * de uma avaliação recebida da API.
 */
function isPropertyEvaluation(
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

/**
 * Apresenta uma data no formato português.
 */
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
// COMPONENTE STATUS BADGE
// ==========================================

/**
 * Apresenta o estado da avaliação
 * através de uma etiqueta visual.
 */
function StatusBadge({
  status,
}: StatusBadgeProps) {
  const style = isEvaluationStatus(status)
    ? STATUS_STYLES[status]
    : DEFAULT_STATUS_STYLE;

  const label = isEvaluationStatus(status)
    ? STATUS_LABELS[status]
    : status;

  return (
    <span
      className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${style}`}
    >
      {label}
    </span>
  );
}

// ==========================================
// ADMIN EVALUATIONS
// ==========================================

export default function AdminEvaluations() {
  const { token } = useAuth();

  // ========================================
  // ESTADOS
  // ========================================

  const [evaluations, setEvaluations] =
    useState<PropertyEvaluation[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [activeFilter, setActiveFilter] =
    useState<EvaluationFilter>("Todos");

  const [updatingId, setUpdatingId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR AVALIAÇÕES
  // ========================================

  const fetchEvaluations = useCallback(
    async (
      signal?: AbortSignal
    ): Promise<void> => {
      if (!token) {
        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        const response = await fetch(
          `${API_BASE}/PropertyEvaluation`,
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

        const data: unknown =
          await response.json();

        if (signal?.aborted) {
          return;
        }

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

        setEvaluations(data);
      } catch (err: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar avaliações:",
          err
        );

        setError(
          err instanceof Error
            ? err.message
            : "Não foi possível carregar as avaliações."
        );

        setEvaluations([]);
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [token]
  );

  // ========================================
  // CARREGAMENTO INICIAL
  // ========================================

  useEffect(() => {
    const controller =
      new AbortController();

    void fetchEvaluations(
      controller.signal
    );

    return () => {
      controller.abort();
    };
  }, [fetchEvaluations]);

  // ========================================
  // ATUALIZAR ESTADO
  // ========================================

  /**
   * Atualiza o estado de um pedido
   * de avaliação no Backend.
   *
   * Após o sucesso, atualiza a lista
   * local sem novo pedido HTTP.
   */
  const handleStatusChange = async (
    evaluationId: number,
    newStatus: EvaluationStatus
  ): Promise<void> => {
    if (!token || updatingId !== null) {
      return;
    }

    setUpdatingId(evaluationId);
    setError("");

    try {
      const request: UpdateEvaluationStatusRequest = {
        newStatus,
      };

      const response = await fetch(
        `${API_BASE}/PropertyEvaluation/${evaluationId}/status`,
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

      setEvaluations((current) =>
        current.map((evaluation) =>
          evaluation.evaluationId === evaluationId
            ? {
                ...evaluation,
                status: newStatus,
              }
            : evaluation
        )
      );
    } catch (err: unknown) {
      console.error(
        "Erro ao atualizar avaliação:",
        err
      );

      setError(
        "Não foi possível atualizar o estado desta avaliação."
      );
    } finally {
      setUpdatingId(null);
    }
  };

  // ========================================
  // ELIMINAR AVALIAÇÃO
  // ========================================

  /**
   * Elimina permanentemente um pedido
   * de avaliação após confirmação.
   */
  const handleDelete = async (
    evaluationId: number
  ): Promise<void> => {
    if (!token || updatingId !== null) {
      return;
    }

    const confirmed = window.confirm(
      "Eliminar este pedido de avaliação permanentemente?"
    );

    if (!confirmed) {
      return;
    }

    setUpdatingId(evaluationId);
    setError("");

    try {
      const response = await fetch(
        `${API_BASE}/PropertyEvaluation/${evaluationId}`,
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

      setEvaluations((current) =>
        current.filter(
          (evaluation) =>
            evaluation.evaluationId !== evaluationId
        )
      );
    } catch (err: unknown) {
      console.error(
        "Erro ao eliminar avaliação:",
        err
      );

      setError(
        "Não foi possível eliminar esta avaliação."
      );
    } finally {
      setUpdatingId(null);
    }
  };

  // ========================================
  // FILTRAR AVALIAÇÕES
  // ========================================

  const filteredEvaluations = useMemo<
    PropertyEvaluation[]
  >(() => {
    if (activeFilter === "Todos") {
      return evaluations;
    }

    return evaluations.filter(
      (evaluation) =>
        evaluation.status === activeFilter
    );
  }, [evaluations, activeFilter]);

  // ========================================
  // CONTAGEM POR ESTADO
  // ========================================

  const counts = useMemo<
    Record<EvaluationStatus, number>
  >(() => {
    const initialCounts: Record<
      EvaluationStatus,
      number
    > = {
      Pending: 0,
      Completed: 0,
      Cancelled: 0,
    };

    return evaluations.reduce(
      (accumulator, evaluation) => {
        if (
          isEvaluationStatus(
            evaluation.status
          )
        ) {
          accumulator[evaluation.status] += 1;
        }

        return accumulator;
      },
      initialCounts
    );
  }, [evaluations]);

  // ========================================
  // SESSÃO INDISPONÍVEL
  // ========================================

  if (!token) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-white/10 bg-primary p-6 text-sm text-surface/80"
      >
        É necessário iniciar sessão para
        consultar os pedidos de avaliação.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-6">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div>
        <h1 className="text-2xl font-bold text-white">
          Avaliações de Imóvel
        </h1>

        <p className="mt-1 text-sm text-surface/65">
          {evaluations.length}{" "}
          {evaluations.length === 1
            ? "pedido de avaliação"
            : "pedidos de avaliação"}{" "}
          no total
        </p>
      </div>

      {/* =====================================
          FILTROS POR ESTADO
         ===================================== */}

      <div
        className="flex flex-wrap items-center gap-2"
        aria-label="Filtrar avaliações por estado"
      >
        {FILTER_OPTIONS.map((status) => {
          const label =
            status === "Todos"
              ? "Todos"
              : STATUS_LABELS[status];

          return (
            <button
              key={status}
              type="button"
              onClick={() =>
                setActiveFilter(status)
              }
              aria-pressed={
                activeFilter === status
              }
              className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
                activeFilter === status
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

      {/* =====================================
          ERROS
         ===================================== */}

      {error && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300"
        >
          {error}
        </div>
      )}

      {/* =====================================
          LISTA DE AVALIAÇÕES
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">

        {/* CARREGAMENTO */}
        {loading ? (
          <div
            role="status"
            aria-label="A carregar avaliações"
            className="space-y-3 p-6"
          >
            {[1, 2, 3, 4].map((item) => (
              <div
                key={item}
                className="h-20 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredEvaluations.length === 0 ? (

          /* =================================
              SEM AVALIAÇÕES
             ================================= */

          <div className="flex flex-col items-center justify-center px-6 py-12 text-center">

            <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/30 bg-accent/10 text-2xl text-accent">
              ⌂
            </div>

            <p className="text-sm font-semibold text-white">
              Nenhuma avaliação encontrada
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Ainda não existem pedidos de avaliação
              associados ao filtro selecionado.
            </p>
          </div>
        ) : (
          <div className="divide-y divide-white/10">

            {filteredEvaluations.map((evaluation) => (
              <article
                key={evaluation.evaluationId}
                className="flex flex-col gap-3 px-6 py-5 transition-colors duration-300 hover:bg-white/5 md:flex-row md:items-start md:gap-6"
              >
                {/* =================================
                    INFORMAÇÃO DA AVALIAÇÃO
                   ================================= */}

                <div className="min-w-0 flex-1">

                  {/* NOME E ESTADO */}
                  <div className="mb-2 flex flex-wrap items-center gap-2">

                    <p className="truncate text-sm font-semibold text-white">
                      {evaluation.clientName}
                    </p>

                    <StatusBadge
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
                      {formatDate(
                        evaluation.createdAt
                      )}
                    </p>
                  )}
                </div>

                {/* =================================
                    AÇÕES
                   ================================= */}

                <div className="flex shrink-0 items-center gap-2">

                  {/* ALTERAR ESTADO */}
                  <select
                    value={evaluation.status}
                    onChange={(event) => {
                      const newStatus =
                        event.target.value;

                      if (
                        isEvaluationStatus(newStatus)
                      ) {
                        void handleStatusChange(
                          evaluation.evaluationId,
                          newStatus
                        );
                      }
                    }}
                    disabled={updatingId !== null}
                    aria-label={`Alterar estado da avaliação de ${evaluation.clientName}`}
                    className="rounded-lg border border-white/15 bg-primary px-3 py-2 text-xs text-white transition-colors duration-300 focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20 disabled:cursor-not-allowed disabled:opacity-50"
                  >
                    {!isEvaluationStatus(
                      evaluation.status
                    ) && (
                      <option
                        value={evaluation.status}
                      >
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
                      void handleDelete(
                        evaluation.evaluationId
                      )
                    }
                    disabled={updatingId !== null}
                    className="rounded-lg border border-red-500/25 bg-red-500/10 px-3 py-2 text-xs font-medium text-red-400 transition-all duration-300 hover:bg-red-500/20 disabled:cursor-not-allowed disabled:opacity-50"
                  >
                    {updatingId ===
                    evaluation.evaluationId
                      ? "A processar..."
                      : "Eliminar"}
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}