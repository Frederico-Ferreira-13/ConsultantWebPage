import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";

import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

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
  leadId: number;
  realEstateId: number | null;
  consultantId: number | null;
  clientName: string;
  email: string;
  phone: string;
  message: string;
  status: string;
  createdAt: string;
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

/**
 * Cores dos estados.
 *
 * Novo: azul, para identificar contactos novos.
 * Em contacto: cobre oficial da marca.
 * Fechado: verde, indicando conclusão.
 */
const STATUS_STYLES: Record<LeadStatus, string> = {
  Novo:
    "border-blue-500/25 bg-blue-500/10 text-blue-400",

  "Em contacto":
    "border-accent/30 bg-accent/10 text-accent",

  Fechado:
    "border-emerald-500/25 bg-emerald-500/10 text-emerald-400",
};

const DEFAULT_STATUS_STYLE =
  "border-white/15 bg-white/5 text-surface/60";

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
    typeof item.leadId === "number" &&
    typeof item.clientName === "string" &&
    typeof item.status === "string" &&
    typeof item.email === "string" &&
    typeof item.phone === "string"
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
  const isAdmin = user?.usersRoleId === 1;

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
      if (!token || user?.userId == null) {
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
        const response = await fetch(
          `${API_BASE}/leads/consultant/${user.userId}`,
          {
            method: "GET",
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            `Não foi possível carregar os leads. HTTP ${response.status}`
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
    [token, user?.userId]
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
          lead.leadId === leadId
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
          lead.leadId === leadId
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
        className="rounded-xl border border-white/10 bg-primary p-6 text-sm text-surface/80"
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

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div className="flex items-center justify-between">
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
            className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
              activeFilter === status
                ? "border-accent bg-accent text-white shadow-sm shadow-accent/15"
                : "border-white/15 bg-white/5 text-surface/75 hover:border-accent/50 hover:bg-accent/10 hover:text-white"
            }`}
          >
            {status}

            {status !== "Todos" && (
              <span className="ml-1.5 opacity-75">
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
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300"
        >
          {error}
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
              Nenhum lead encontrado
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Ainda não existem leads
              associados ao filtro selecionado.
            </p>
          </div>
        ) : (
          <div className="divide-y divide-white/10">

            {filteredLeads.map((lead) => (
              <article
                key={lead.leadId}
                className="flex flex-col gap-3 px-6 py-5 transition-colors duration-300 hover:bg-white/5 md:flex-row md:items-center md:gap-6"
              >
                {/* =================================
                    INFORMAÇÃO PRINCIPAL
                   ================================= */}

                <div className="min-w-0 flex-1">

                  {/* NOME E ESTADO */}
                  <div className="mb-2 flex flex-wrap items-center gap-2">

                    <p className="truncate text-sm font-semibold text-white">
                      {lead.clientName}
                    </p>

                    <StatusBadge
                      status={lead.status}
                    />

                    {/* LEAD SEM CONSULTOR */}
                    {lead.consultantId == null && (
                      <span className="rounded-full border border-white/15 bg-white/5 px-2.5 py-1 text-[10px] font-semibold text-surface/60">
                        Sem consultor
                      </span>
                    )}
                  </div>

                  {/* CONTACTOS */}
                  <p className="truncate text-xs text-surface/70">
                    {lead.email || "—"}

                    {lead.phone
                      ? ` · ${lead.phone}`
                      : ""}
                  </p>

                  {/* MENSAGEM */}
                  {lead.message && (
                    <p className="mt-2 line-clamp-2 text-xs leading-relaxed text-surface/65">
                      {lead.message}
                    </p>
                  )}

                  {/* DATA */}
                  {lead.createdAt && (
                    <p className="mt-2 text-[11px] text-surface/50">
                      {formatDate(
                        lead.createdAt
                      )}
                    </p>
                  )}
                </div>

                {/* =================================
                    AÇÕES
                   ================================= */}

                <div className="flex shrink-0 flex-wrap items-center gap-2">

                  {/* ALTERAR ESTADO */}
                  <select
                    value={lead.status}
                    onChange={(event) => {
                      const newStatus =
                        event.target.value;

                      if (isLeadStatus(newStatus)) {
                        void handleStatusChange(
                          lead.leadId,
                          newStatus
                        );
                      }
                    }}
                    disabled={updatingId !== null}
                    aria-label={`Alterar estado de ${lead.clientName}`}
                    className="rounded-lg border border-white/15 bg-primary px-3 py-2 text-xs text-white transition-colors duration-300 focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20 disabled:cursor-not-allowed disabled:opacity-50"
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

                  {/* =================================
                      ATRIBUIR AO ADMINISTRADOR
                     ================================= */}

                  {isAdmin &&
                    lead.consultantId == null && (
                      <button
                        type="button"
                        onClick={() =>
                          void handleAssignToMe(
                            lead.leadId
                          )
                        }
                        disabled={updatingId !== null}
                        className="whitespace-nowrap rounded-lg border border-accent/30 bg-accent/10 px-3 py-2 text-xs font-medium text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
                      >
                        {updatingId === lead.leadId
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