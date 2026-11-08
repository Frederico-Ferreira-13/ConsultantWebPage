
import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";

import { useAuth } from "../../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";
import { ROLES } from "../../../config/roles";

// ==========================================
// TIPOS
// ==========================================

type LeadStatus =
  | "Novo"
  | "Em contacto"
  | "Fechado";

type LeadFilter = "Todos" | LeadStatus;

interface LeadContact {
  email?: string | null;
  phoneNumber?: string | null;
}

interface Lead {
  inquiryId: number;
  clientName: string;
  status: string;
  consultantId?: number | null;
  contact?: LeadContact | null;
  message?: string | null;
  createdAt?: string | null;
}

interface StatusBadgeProps {
  status: string;
}

interface UpdateLeadStatusRequest {
  newStatus: LeadStatus;
}

interface AssignLeadRequest {
  consultantId: number;
}

// ==========================================
// CONSTANTES
// ==========================================

const STATUS_OPTIONS: LeadStatus[] = [
  "Novo",
  "Em contacto",
  "Fechado",
];

const FILTER_OPTIONS: LeadFilter[] = [
  "Todos",
  ...STATUS_OPTIONS,
];

const STATUS_STYLES: Record<LeadStatus, string> = {
  Novo: "bg-blue-500/10 text-blue-400 border-blue-500/20",
  "Em contacto":
    "bg-orange-500/10 text-orange-400 border-orange-500/20",
  Fechado:
    "bg-emerald-500/10 text-emerald-400 border-emerald-500/20",
};

const DEFAULT_STATUS_STYLE =
  "bg-white/5 text-slate-400 border-white/10";

// ==========================================
// VALIDAR ESTADO
// ==========================================

function isLeadStatus(
  value: string
): value is LeadStatus {
  return STATUS_OPTIONS.some(
    (status) => status === value
  );
}

// ==========================================
// VALIDAR LEAD
// ==========================================

/**
 * Confirma os campos essenciais de
 * um lead recebido da API.
 *
 * A estrutura definitiva deve ser
 * confirmada com o DTO do Backend.
 */
function isLead(value: unknown): value is Lead {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.inquiryId === "number" &&
    typeof item.clientName === "string" &&
    typeof item.status === "string"
  );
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
// COMPONENTE STATUS BADGE
// ==========================================

function StatusBadge({
  status,
}: StatusBadgeProps) {
  const style = isLeadStatus(status)
    ? STATUS_STYLES[status]
    : DEFAULT_STATUS_STYLE;

  return (
    <span
      className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${style}`}
    >
      {status}
    </span>
  );
}

// ==========================================
// GESTÃO DE LEADS
// ==========================================

export default function Leads() {
  const { user, token } = useAuth();

  /**
   * Verifica se o utilizador autenticado
   * possui o papel de administrador.
   */
  const isAdmin = user?.role === ROLES.ADMIN;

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

  const [updatingId, setUpdatingId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR LEADS
  // ========================================

  const fetchLeads = useCallback(
    async (signal?: AbortSignal): Promise<void> => {
      if (!token) {
        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        const response = await fetch(
          `${API_BASE}/leads`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os leads."
          );
        }

        const data: unknown =
          await response.json();

        if (signal?.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API devolveu uma lista de leads inválida."
          );
        }

        const validLeads: Lead[] =
          data.filter(isLead);

        setLeads(validLeads);
      } catch (error: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar leads:",
          error
        );

        setError(
          error instanceof Error
            ? error.message
            : "Não foi possível carregar os leads."
        );

        setLeads([]);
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

    void fetchLeads(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchLeads]);

  // ========================================
  // ALTERAR ESTADO
  // ========================================

  /**
   * Atualiza o estado de um lead
   * e sincroniza a lista local.
   */
  const handleStatusChange = async (
    leadId: number,
    newStatus: LeadStatus
  ): Promise<void> => {
    if (!token || updatingId !== null) {
      return;
    }

    setUpdatingId(leadId);
    setError("");

    try {
      const request: UpdateLeadStatusRequest = {
        newStatus,
      };

      const response = await fetch(
        `${API_BASE}/leads/${leadId}/status`,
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
          "Não foi possível atualizar o estado deste lead."
        );
      }

      setLeads((current) =>
        current.map((lead) =>
          lead.inquiryId === leadId
            ? {
                ...lead,
                status: newStatus,
              }
            : lead
        )
      );
    } catch (error: unknown) {
      console.error(
        "Erro ao atualizar estado:",
        error
      );

      setError(
        "Não foi possível atualizar o estado deste lead."
      );
    } finally {
      setUpdatingId(null);
    }
  };

  // ========================================
  // ATRIBUIR LEAD AO CONSULTOR
  // ========================================

  /**
   * Permite ao administrador atribuir
   * um lead à sua própria conta.
   */
  const handleAssignToMe = async (
    leadId: number
  ): Promise<void> => {
    if (
      !isAdmin ||
      !token ||
      user?.userId == null ||
      updatingId !== null
    ) {
      return;
    }

    setUpdatingId(leadId);
    setError("");

    try {
      const request: AssignLeadRequest = {
        consultantId: user.userId,
      };

      const response = await fetch(
        `${API_BASE}/leads/${leadId}/assign`,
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
          "Não foi possível atribuir este lead."
        );
      }

      setLeads((current) =>
        current.map((lead) =>
          lead.inquiryId === leadId
            ? {
                ...lead,
                consultantId: user.userId,
              }
            : lead
        )
      );
    } catch (error: unknown) {
      console.error(
        "Erro ao atribuir lead:",
        error
      );

      setError(
        "Não foi possível atribuir este lead."
      );
    } finally {
      setUpdatingId(null);
    }
  };

  // ========================================
  // FILTRAR LEADS
  // ========================================

  const filteredLeads = useMemo<Lead[]>(() => {
    if (activeFilter === "Todos") {
      return leads;
    }

    return leads.filter(
      (lead) => lead.status === activeFilter
    );
  }, [leads, activeFilter]);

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
      Novo: 0,
      "Em contacto": 0,
      Fechado: 0,
    };

    return leads.reduce(
      (accumulator, lead) => {
        if (isLeadStatus(lead.status)) {
          accumulator[lead.status] += 1;
        }

        return accumulator;
      },
      initialCounts
    );
  }, [leads]);

  // ========================================
  // SESSÃO INDISPONÍVEL
  // ========================================

  if (!token) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-white/10 bg-slate-900 p-6 text-sm text-slate-300"
      >
        É necessário iniciar sessão para
        gerir os leads.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-6">

      {/* CABEÇALHO */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">
            Leads
          </h1>

          <p className="mt-1 text-sm text-slate-500">
            {leads.length}{" "}
            {leads.length === 1
              ? "lead"
              : "leads"}{" "}
            no total
          </p>
        </div>
      </div>

      {/* =====================================
          FILTROS POR ESTADO
         ===================================== */}

      <div
        className="flex flex-wrap items-center gap-2"
        aria-label="Filtrar leads por estado"
      >
        {FILTER_OPTIONS.map((status) => (
          <button
            key={status}
            type="button"
            onClick={() =>
              setActiveFilter(status)
            }
            aria-pressed={
              activeFilter === status
            }
            className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all ${
              activeFilter === status
                ? "border-orange-500 bg-orange-500 text-white"
                : "border-white/10 bg-white/5 text-slate-400 hover:border-white/30"
            }`}
          >
            {status}

            {status !== "Todos" && (
              <span className="ml-1.5 opacity-70">
                ({counts[status]})
              </span>
            )}
          </button>
        ))}
      </div>

      {/* =====================================
          ERROS
         ===================================== */}

      {error && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-400"
        >
          {error}
        </div>
      )}

      {/* =====================================
          LISTAGEM DE LEADS
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-slate-900">

        {loading ? (
          <div
            role="status"
            aria-label="A carregar leads"
            className="space-y-2 p-6"
          >
            {[1, 2, 3, 4].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredLeads.length === 0 ? (
          <p className="p-6 text-sm text-slate-500">
            Nenhum lead encontrado para este filtro.
          </p>
        ) : (
          <div className="divide-y divide-white/5">

            {filteredLeads.map((lead) => (
              <article
                key={lead.inquiryId}
                className="flex flex-col gap-3 px-6 py-4 md:flex-row md:items-center md:gap-6"
              >
                {/* INFORMAÇÃO PRINCIPAL */}
                <div className="min-w-0 flex-1">

                  {/* NOME E ESTADO */}
                  <div className="mb-1 flex flex-wrap items-center gap-2">
                    <p className="truncate text-sm font-medium text-white">
                      {lead.clientName}
                    </p>

                    <StatusBadge
                      status={lead.status}
                    />

                    {lead.consultantId == null && (
                      <span className="rounded-full border border-white/10 bg-white/5 px-2 py-0.5 text-[10px] font-semibold text-slate-500">
                        Sem consultor
                      </span>
                    )}
                  </div>

                  {/* CONTACTOS */}
                  <p className="truncate text-xs text-slate-500">
                    {lead.contact?.email ?? "—"}

                    {lead.contact?.phoneNumber
                      ? ` · ${lead.contact.phoneNumber}`
                      : ""}
                  </p>

                  {/* MENSAGEM */}
                  {lead.message && (
                    <p className="mt-1 line-clamp-2 text-xs text-slate-500">
                      {lead.message}
                    </p>
                  )}

                  {/* DATA */}
                  {lead.createdAt && (
                    <p className="mt-1 text-[11px] text-slate-500">
                      {formatDate(
                        lead.createdAt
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
                    value={lead.status}
                    onChange={(event) => {
                      const newStatus =
                        event.target.value;

                      if (isLeadStatus(newStatus)) {
                        void handleStatusChange(
                          lead.inquiryId,
                          newStatus
                        );
                      }
                    }}
                    disabled={updatingId !== null}
                    aria-label={`Alterar estado de ${lead.clientName}`}
                    className="rounded-lg border border-white/10 bg-slate-950 px-3 py-1.5 text-xs text-white focus:border-orange-500 focus:outline-none disabled:opacity-50"
                  >
                    {!isLeadStatus(lead.status) && (
                      <option value={lead.status}>
                        {lead.status}
                      </option>
                    )}

                    {STATUS_OPTIONS.map((status) => (
                      <option
                        key={status}
                        value={status}
                      >
                        {status}
                      </option>
                    ))}
                  </select>

                  {/* ATRIBUIR AO ADMINISTRADOR */}
                  {isAdmin &&
                    lead.consultantId == null && (
                      <button
                        type="button"
                        onClick={() =>
                          void handleAssignToMe(
                            lead.inquiryId
                          )
                        }
                        disabled={updatingId !== null}
                        className="whitespace-nowrap rounded-lg border border-white/10 bg-white/5 px-3 py-1.5 text-xs text-slate-300 transition-all hover:bg-white/10 disabled:opacity-50"
                      >
                        {updatingId === lead.inquiryId
                          ? "A atribuir..."
                          : "Atribuir a mim"}
                      </button>
                    )}
                </div>
              </article>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}