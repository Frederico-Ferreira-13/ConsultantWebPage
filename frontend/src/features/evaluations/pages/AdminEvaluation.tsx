import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";

import { useAuth } from "../../auth/hooks/useAuth";

import {
  getPropertyEvaluations,
  updatePropertyEvaluationStatus,
  deletePropertyEvaluation,
} from "../services/evaluationService";

import EvaluationCard from "../components/admin/EvaluationCard";
import EvaluationFilters from "../components/admin/EvaluationFilters";

import {
  isEvaluationStatus,
} from "../utils/evaluationGuards";

import type {
  EvaluationStatus,
  EvaluationFilter,
  PropertyEvaluation,
} from "../types/adminEvaluation";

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
    async (signal?: AbortSignal): Promise<void> => {
      if (!token) {
        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        const data = await getPropertyEvaluations(
          token,
          signal
        );

        if (signal?.aborted) {
          return;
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
    const controller = new AbortController();

    void fetchEvaluations(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchEvaluations]);

  // ========================================
  // ATUALIZAR ESTADO
  // ========================================

  /**
   * Atualiza o estado de uma avaliação
   * através do serviço HTTP.
   *
   * Depois do sucesso, atualiza os dados
   * locais sem novo pedido à API.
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
      await updatePropertyEvaluationStatus(
        token,
        evaluationId,
        newStatus
      );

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
   * Solicita confirmação antes de eliminar
   * permanentemente um pedido de avaliação.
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
      await deletePropertyEvaluation(
        token,
        evaluationId
      );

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

      <EvaluationFilters
        activeFilter={activeFilter}
        counts={counts}
        onFilterChange={setActiveFilter}
      />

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

          /* =================================
              CARTÕES DAS AVALIAÇÕES
             ================================= */

          <div className="divide-y divide-white/10">
            {filteredEvaluations.map((evaluation) => (
              <EvaluationCard
                key={evaluation.evaluationId}
                evaluation={evaluation}
                updatingId={updatingId}
                onStatusChange={handleStatusChange}
                onDelete={handleDelete}
              />
            ))}
          </div>
        )}
      </div>
    </div>
  );
}