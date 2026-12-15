
import {
  useCallback,
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";

import { useAuth } from "../../auth/hooks/useAuth";

import {
  getAllLeads,
  getConsultantLeads,
  updateLeadStatus,
  assignLead,
} from "../services/leadService";

import LeadCard from "../components/LeadCard";
import LeadFilters from "../components/LeadFilters";

import { isLeadStatus } from "../utils/leadGuard";

import {
  getAssignableConsultants,
} from "../services/consultantService";

import type {
  LeadAssignmentConsultant,
} from "../components/LeadAssignment";

import type {
  Lead,
  LeadFilter,
  LeadScope,
  LeadStatus,
} from "../types/lead";

// ==========================================
// GESTÃO DE LEADS
// ==========================================

export default function Leads() {
  const { user, token } = useAuth();

  // ========================================
  // IDENTIFICAÇÃO DO UTILIZADOR
  // ========================================

  // Mantemos a convenção existente no projeto:
  // usersRoleId === 1 representa ADMIN.
  //
  // O Backend continua responsável por
  // confirmar se é o proprietário do website.

  const isAdmin = user?.usersRoleId === 8;

  const currentUserId = user?.userId ?? null;

  // ========================================
  // ESTADOS
  // ========================================

  const [leads, setLeads] =
    useState<Lead[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [activeFilter, setActiveFilter] =
    useState<LeadFilter>("Todos");

  const [activeScope, setActiveScope] =
    useState<LeadScope>("all");

  const [updatingId, setUpdatingId] =
    useState<number | null>(null);

  const [consultants, setConsultants] =
    useState<LeadAssignmentConsultant[]>([]);

  const [consultantsLoading, setConsultantsLoading] =
    useState<boolean>(false);

  const [consultantsError, setConsultantsError] =
    useState<string>("");

  // Impede duas operações simultâneas,
  // mesmo antes de o React atualizar
  // o estado updatingId.

  const updatingRef = useRef<boolean>(false);

  // ========================================
  // CARREGAR LEADS
  // ========================================

  const fetchLeads = useCallback(
    async (
      signal?: AbortSignal
    ): Promise<void> => {
      if (!token || currentUserId === null) {
        setLeads([]);
        setError(
          "Não foi possível identificar o utilizador autenticado."
        );
        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        // O proprietário consulta todas
        // as leads através do endpoint global.
        //
        // Os restantes consultores consultam
        // apenas as leads às quais têm acesso.

        const data = isAdmin
          ? await getAllLeads(token, signal)
          : await getConsultantLeads(
              currentUserId,
              token,
              signal
            );

        if (signal?.aborted) {
          return;
        }

        setLeads(data);
      } catch (caughtError: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar leads:",
          caughtError
        );

        setError(
          caughtError instanceof Error
            ? caughtError.message
            : "Não foi possível carregar as leads."
        );

        setLeads([]);
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [token, currentUserId, isAdmin]
  );

  // ========================================
  // CARREGAMENTO INICIAL
  // ========================================

  useEffect(() => {
    const controller = new AbortController();

    void fetchLeads(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchLeads]);


  // ==========================================
  // CARREGAR CONSULTORES ELEGÍVEIS
  // ==========================================

  useEffect(() => {
    const controller = new AbortController();

    if (!token || !isAdmin) {
      setConsultants([]);
      setConsultantsLoading(false);
      setConsultantsError("");
      return;
    }

    const loadConsultants = async (): Promise<void> => {
      setConsultantsLoading(true);
      setConsultantsError("");

      try {
        const data = await getAssignableConsultants(
          token,
          controller.signal
        );

        if (!controller.signal.aborted) {
          setConsultants(data);
        }
      } catch (caughtError: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar consultores:",
          caughtError
        );

        setConsultants([]);

        setConsultantsError(
          caughtError instanceof Error
            ? caughtError.message
            : "Não foi possível carregar os consultores."
        );
      } finally {
        if (!controller.signal.aborted) {
          setConsultantsLoading(false);
        }
      }
    };

    void loadConsultants();

    return () => {
      controller.abort();
    };
  }, [token, isAdmin]);

  // ========================================
  // ATUALIZAR ESTADO DE UMA LEAD
  // ========================================

  const handleStatusChange = async (
    leadId: number,
    newStatus: LeadStatus
  ): Promise<void> => {
    if (
      !token ||
      updatingRef.current
    ) {
      return;
    }

    const currentLead = leads.find(
      (lead) => lead.leadId === leadId
    );

    // Evita pedidos desnecessários quando
    // o estado já tem o valor escolhido.

    if (
      !currentLead ||
      currentLead.status === newStatus
    ) {
      return;
    }

    updatingRef.current = true;
    setUpdatingId(leadId);
    setError("");

    try {
      await updateLeadStatus(
        leadId,
        newStatus,
        token
      );

      // Atualiza a lista apenas depois
      // de o Backend confirmar a operação.

      setLeads((current) =>
        current.map((lead) =>
          lead.leadId === leadId
            ? {
                ...lead,
                status: newStatus,
              }
            : lead
        )
      );
    } catch (caughtError: unknown) {
      console.error(
        "Erro ao atualizar estado:",
        caughtError
      );

      setError(
        caughtError instanceof Error
          ? caughtError.message
          : "Não foi possível atualizar o estado da lead."
      );
    } finally {
      updatingRef.current = false;
      setUpdatingId(null);
    }
  };

  // ========================================
  // ATRIBUIR LEAD A UM CONSULTOR
  // ========================================

  const handleAssignLead = async (
    leadId: number,
    consultantId: number
  ): Promise<void> => {
    if (
      !isAdmin ||
      !token ||
      updatingRef.current
    ) {
      return;
    }

    const currentLead = leads.find(
      (lead) => lead.leadId === leadId
    );

    if (
      !currentLead ||
      consultantId <= 0 ||
      currentLead.consultantId === consultantId
    ) {
      return;
    }

    updatingRef.current = true;
    setUpdatingId(leadId);
    setError("");

    try {
      // A autorização da atribuição
      // é sempre validada pelo Backend.

      await assignLead(
        leadId,
        consultantId,
        token
      );

      // Sincroniza o responsável na interface
      // depois da confirmação da API.

      setLeads((current) =>
        current.map((lead) =>
          lead.leadId === leadId
            ? {
                ...lead,
                consultantId,
              }
            : lead
        )
      );
    } catch (caughtError: unknown) {
      console.error(
        "Erro ao atribuir lead:",
        caughtError
      );

      setError(
        caughtError instanceof Error
          ? caughtError.message
          : "Não foi possível atribuir a lead."
      );

      // LeadAssignment captura este erro
      // para não limpar a seleção quando
      // a atribuição falhar.

      throw caughtError;
    } finally {
      updatingRef.current = false;
      setUpdatingId(null);
    }
  };

  // ========================================
  // FILTRAR POR RESPONSABILIDADE
  // ========================================

  const scopedLeads = useMemo<Lead[]>(() => {
    if (
      !isAdmin ||
      currentUserId === null
    ) {
      return leads;
    }

    switch (activeScope) {
      // Leads atribuídas ao proprietário.

      case "mine":
        return leads.filter(
          (lead) =>
            lead.consultantId === currentUserId
        );

      // Leads atribuídas a outros consultores.

      case "team":
        return leads.filter(
          (lead) =>
            lead.consultantId !== null &&
            lead.consultantId !== currentUserId
        );

      // Todas as leads do website.

      case "all":
      default:
        return leads;
    }
  }, [
    leads,
    isAdmin,
    activeScope,
    currentUserId,
  ]);

  // ========================================
  // FILTRAR POR ESTADO
  // ========================================

  const filteredLeads = useMemo<Lead[]>(() => {
    if (activeFilter === "Todos") {
      return scopedLeads;
    }

    return scopedLeads.filter(
      (lead) =>
        lead.status === activeFilter
    );
  }, [
    scopedLeads,
    activeFilter,
  ]);

  // ========================================
  // CONTABILIZAR ESTADOS
  // ========================================

  const counts = useMemo<
    Record<LeadStatus, number>
  >(() => {
    const initialCounts: Record<
      LeadStatus,
      number
    > = {
      New: 0,
      InContact: 0,
      Closed: 0,
    };

    return scopedLeads.reduce(
      (accumulator, lead) => {
        if (isLeadStatus(lead.status)) {
          accumulator[lead.status] += 1;
        }

        return accumulator;
      },
      initialCounts
    );
  }, [scopedLeads]);

  // ========================================
  // CONTADORES DO DASHBOARD
  // ========================================

  const summary = useMemo(() => {
    const mine = leads.filter(
      (lead) =>
        lead.consultantId === currentUserId
    ).length;

    const team = leads.filter(
      (lead) =>
        lead.consultantId !== null &&
        lead.consultantId !== currentUserId
    ).length;

    const unassigned = leads.filter(
      (lead) =>
        lead.consultantId === null
    ).length;

    return {
      total: leads.length,
      mine,
      team,
      unassigned,
    };
  }, [
    leads,
    currentUserId,
  ]);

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
        gerir as leads.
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

      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-white">
            Leads
          </h1>

          <p className="mt-1 text-sm text-surface/65">
            {leads.length}{" "}
            {leads.length === 1
              ? "lead"
              : "leads"}{" "}
            no total
          </p>
        </div>

        <button
          type="button"
          onClick={() =>
            void fetchLeads()
          }
          disabled={
            loading ||
            updatingId !== null
          }
          className="rounded-lg border border-white/15 bg-white/5 px-4 py-2 text-xs font-medium text-surface/80 transition-colors hover:border-accent/40 hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
        >
          {loading
            ? "A atualizar..."
            : "Atualizar"}
        </button>
      </div>

      {/* =====================================
          RESUMO DO PROPRIETÁRIO
         ===================================== */}

      {isAdmin && (
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
          {[
            {
              label: "Total de leads",
              value: summary.total,
            },
            {
              label: "As minhas leads",
              value: summary.mine,
            },
            {
              label: "Leads da equipa",
              value: summary.team,
            },
            {
              label: "Sem consultor",
              value: summary.unassigned,
            },
          ].map((item) => (
            <div
              key={item.label}
              className="rounded-2xl border border-white/10 bg-primary p-5"
            >
              <p className="text-xs text-surface/60">
                {item.label}
              </p>

              <p className="mt-2 text-2xl font-bold text-white">
                {item.value}
              </p>
            </div>
          ))}
        </div>
      )}

      {/* =====================================
          FILTROS
         ===================================== */}

      <LeadFilters
        isAdmin={isAdmin}
        activeFilter={activeFilter}
        onFilterChange={setActiveFilter}
        activeScope={activeScope}
        onScopeChange={setActiveScope}
        counts={counts}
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

      {consultantsError && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300"
        >
          {consultantsError}
        </div>
      )}

      {/* =====================================
          LISTAGEM DE LEADS
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">

        {/* CARREGAMENTO */}

        {loading ? (
          <div
            role="status"
            aria-label="A carregar leads"
            className="space-y-3 p-6"
          >
            {[1, 2, 3, 4].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredLeads.length === 0 ? (

          /* =================================
              SEM LEADS
             ================================= */

          <div className="flex flex-col items-center justify-center px-6 py-12 text-center">
            <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/30 bg-accent/10 text-2xl text-accent">
              ✉
            </div>

            <p className="text-sm font-semibold text-white">
              Nenhuma lead encontrada
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Não existem leads associadas
              aos filtros selecionados.
            </p>
          </div>
        ) : (

          /* =================================
              CARTÕES DAS LEADS
             ================================= */

          <div className="divide-y divide-white/10">
            {filteredLeads.map((lead) => (
              <LeadCard
                key={lead.leadId}
                lead={lead}
                isAdmin={isAdmin}
                currentUserId={currentUserId}
                updating={updatingId === lead.leadId}
                disabled={
                  updatingId !== null ||
                  loading ||
                  consultantsLoading ||
                  (isAdmin && consultantsError !== "")
                }
                consultants={consultants}
                onStatusChange={handleStatusChange}
                onAssign={handleAssignLead}
              />
            ))}
          </div>
        )}
      </div>
    </div>
  );
}