
import { useEffect, useMemo, useState } from "react";

import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

/**
 * Os quatro perfis DISC.
 */
type DiscProfile = "D" | "I" | "S" | "C";

/**
 * Filtros disponíveis no painel.
 */
type DiscFilter = "Todos" | DiscProfile;

/**
 * Estrutura dos leads devolvidos pela API.
 */
interface Lead {
  leadId: number;
  realEstateId: number | null;
  consultantId: number | null;
  clientName: string;
  email: string;
  phone: string;
  message: string;
  createdAt: string;
  status: string;
}

/**
 * Lead associado a um perfil DISC.
 */
interface DiscLead extends Lead {
  discProfile: DiscProfile;
}

/**
 * Apresentação visual de cada perfil.
 */
interface ProfileMeta {
  label: string;
  emoji: string;
  bg: string;
  border: string;
  text: string;
}

// ==========================================
// CONFIGURAÇÃO DOS PERFIS
// ==========================================

/**
 * As cores dos perfis DISC são mantidas
 * para facilitar a identificação visual.
 *
 * A identidade da marca é utilizada
 * nos elementos estruturais e interativos.
 */
const PROFILE_META: Record<DiscProfile, ProfileMeta> = {
  D: {
    label: "Dominante",
    emoji: "🦁",
    bg: "bg-red-500/10",
    border: "border-red-500/25",
    text: "text-red-400",
  },

  I: {
    label: "Influente",
    emoji: "🌟",
    bg: "bg-amber-500/10",
    border: "border-amber-500/25",
    text: "text-amber-400",
  },

  S: {
    label: "Estável",
    emoji: "🏡",
    bg: "bg-emerald-500/10",
    border: "border-emerald-500/25",
    text: "text-emerald-400",
  },

  C: {
    label: "Consciencioso",
    emoji: "🔬",
    bg: "bg-indigo-500/10",
    border: "border-indigo-500/25",
    text: "text-indigo-400",
  },
};

const DISC_PROFILES: DiscProfile[] = [
  "D",
  "I",
  "S",
  "C",
];

const FILTERS: DiscFilter[] = [
  "Todos",
  ...DISC_PROFILES,
];

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Verifica se a string corresponde
 * a um dos quatro perfis DISC.
 */
function isDiscProfile(
  value: string
): value is DiscProfile {
  return DISC_PROFILES.some(
    (profile) => profile === value
  );
}

/**
 * Extrai o perfil DISC da mensagem.
 *
 * Exemplo:
 * "Perfil Dominante (D)"
 *
 * Resultado:
 * "D"
 */
function extractProfile(
  message?: string | null
): DiscProfile | null {
  if (!message) {
    return null;
  }

  const match = message.match(
    /Perfil\s+\w+\s+\(([DISC])\)/i
  );

  const profile = match?.[1]?.toUpperCase();

  if (!profile || !isDiscProfile(profile)) {
    return null;
  }

  return profile;
}

/**
 * Verifica os campos essenciais
 * de um lead recebido da API.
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
    typeof item.email === "string" &&
    typeof item.phone === "string" &&
    typeof item.message === "string" &&
    typeof item.status === "string" &&
    typeof item.createdAt === "string"
  );
}

/**
 * Formata a data para português de Portugal.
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
// ADMIN DISC
// ==========================================

export default function AdminDisc() {
  const { user, token } = useAuth();

  // Leads recebidas da API.
  const [leads, setLeads] =
    useState<Lead[]>([]);

  // Estado de carregamento.
  const [loading, setLoading] =
    useState<boolean>(true);

  // Mensagem de erro.
  const [error, setError] =
    useState<string>("");

  // Filtro selecionado.
  const [activeFilter, setActiveFilter] =
    useState<DiscFilter>("Todos");

  // ========================================
  // CARREGAR LEADS
  // ========================================

  /**
   * Consulta as Leads associadas
   * ao utilizador autenticado.
   *
   * Mantém a integração existente
   * com o LeadsController.
   */
  useEffect(() => {
    if (!token || user?.userId == null) {
      setLeads([]);
      setLoading(false);
      return;
    }

    const controller = new AbortController();

    const fetchLeads = async (): Promise<void> => {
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
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            `Não foi possível carregar os resultados DISC. HTTP ${response.status}`
          );
        }

        const data: unknown =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API não devolveu uma lista válida de Leads."
          );
        }

        const validLeads: Lead[] =
          data.filter(isLead);

        setLeads(validLeads);
      } catch (error: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar resultados DISC:",
          error
        );

        setError(
          error instanceof Error
            ? error.message
            : "Não foi possível carregar os resultados DISC."
        );

        setLeads([]);
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchLeads();

    return () => {
      controller.abort();
    };
  }, [token, user?.userId]);

  // ========================================
  // PROCESSAR RESULTADOS DISC
  // ========================================

  /**
   * Mantém apenas os leads
   * que contêm um perfil DISC.
   */
  const discLeads = useMemo<DiscLead[]>(() => {
    return leads.flatMap((lead) => {
      const discProfile = extractProfile(
        lead.message
      );

      if (!discProfile) {
        return [];
      }

      return [
        {
          ...lead,
          discProfile,
        },
      ];
    });
  }, [leads]);

  // ========================================
  // CONTAGEM POR PERFIL
  // ========================================

  /**
   * Calcula o número de pessoas
   * associado a cada perfil DISC.
   */
  const counts = useMemo<
    Record<DiscProfile, number>
  >(() => {
    const initialCounts: Record<
      DiscProfile,
      number
    > = {
      D: 0,
      I: 0,
      S: 0,
      C: 0,
    };

    return discLeads.reduce(
      (accumulator, lead) => {
        accumulator[lead.discProfile] += 1;

        return accumulator;
      },
      initialCounts
    );
  }, [discLeads]);

  // ========================================
  // FILTRAR RESULTADOS
  // ========================================

  /**
   * Apresenta todos os perfis
   * ou apenas o perfil selecionado.
   */
  const filteredLeads = useMemo<
    DiscLead[]
  >(() => {
    if (activeFilter === "Todos") {
      return discLeads;
    }

    return discLeads.filter(
      (lead) =>
        lead.discProfile === activeFilter
    );
  }, [discLeads, activeFilter]);

  // ========================================
  // SESSÃO NÃO DISPONÍVEL
  // ========================================

  if (!token) {
    return (
      <div
        role="alert"
        className="rounded-2xl border border-white/10 bg-primary p-6 text-sm text-surface/80"
      >
        É necessário iniciar sessão para consultar
        os resultados DISC.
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
          Perfis DISC
        </h1>

        <p className="mt-1 text-sm text-surface/65">
          {discLeads.length}{" "}
          {discLeads.length === 1
            ? "pessoa fez"
            : "pessoas fizeram"}{" "}
          o teste DISC
        </p>
      </div>

      {/* =====================================
          DISTRIBUIÇÃO POR PERFIL
         ===================================== */}

      <div className="grid grid-cols-2 gap-4 md:grid-cols-4">

        {DISC_PROFILES.map((profile) => {
          const meta = PROFILE_META[profile];

          return (
            <div
              key={profile}
              className={`rounded-2xl border bg-primary p-5 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:shadow-lg hover:shadow-black/20 ${meta.border}`}
            >
              {/* ÍCONE */}
              <div className="mb-3 text-2xl">
                {meta.emoji}
              </div>

              {/* CONTAGEM */}
              <p
                className={`text-3xl font-black ${meta.text}`}
              >
                {counts[profile]}
              </p>

              {/* NOME DO PERFIL */}
              <p className="mt-2 text-xs text-surface/70">
                {meta.label}
              </p>
            </div>
          );
        })}
      </div>

      {/* =====================================
          FILTROS
         ===================================== */}

      <div
        className="flex flex-wrap items-center gap-2"
        aria-label="Filtrar resultados DISC"
      >
        {FILTERS.map((filter) => {
          const label =
            filter === "Todos"
              ? "Todos"
              : `${PROFILE_META[filter].emoji} ${
                  PROFILE_META[filter].label
                }`;

          return (
            <button
              key={filter}
              type="button"
              onClick={() =>
                setActiveFilter(filter)
              }
              aria-pressed={
                activeFilter === filter
              }
              className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
                activeFilter === filter
                  ? "border-accent bg-accent text-white shadow-sm shadow-accent/15"
                  : "border-white/15 bg-white/5 text-surface/75 hover:border-accent/50 hover:bg-accent/10 hover:text-white"
              }`}
            >
              {label}
            </button>
          );
        })}
      </div>

      {/* =====================================
          MENSAGEM DE ERRO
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
          LISTA DE RESULTADOS
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">

        {loading ? (
          // ===================================
          // CARREGAMENTO
          // ===================================

          <div
            className="space-y-3 p-6"
            role="status"
            aria-label="A carregar resultados DISC"
          >
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredLeads.length === 0 ? (
          // ===================================
          // SEM RESULTADOS
          // ===================================

          <div className="flex flex-col items-center justify-center px-6 py-12 text-center">

            <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/30 bg-accent/10 text-2xl">
              📊
            </div>

            <p className="text-sm font-semibold text-white">
              Nenhum resultado encontrado
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Ainda não existem resultados DISC
              associados ao filtro selecionado.
            </p>
          </div>
        ) : (
          // ===================================
          // RESULTADOS
          // ===================================

          <div className="divide-y divide-white/10">

            {filteredLeads.map((lead) => {
              const meta =
                PROFILE_META[lead.discProfile];

              return (
                <article
                  key={lead.leadId}
                  className="flex items-center justify-between gap-4 px-6 py-5 transition-colors duration-300 hover:bg-white/5"
                >
                  <div className="min-w-0 flex-1">

                    {/* NOME E PERFIL */}
                    <div className="mb-2 flex flex-wrap items-center gap-2">

                      <p className="truncate text-sm font-semibold text-white">
                        {lead.clientName}
                      </p>

                      <span
                        className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${meta.bg} ${meta.border} ${meta.text}`}
                      >
                        {meta.emoji}{" "}
                        {meta.label}
                      </span>
                    </div>

                    {/* CONTACTOS */}
                    <p className="truncate text-xs text-surface/70">
                      {lead.email || "—"}

                      {lead.phone
                        ? ` · ${lead.phone}`
                        : ""}
                    </p>

                    {/* DATA */}
                    {lead.createdAt && (
                      <p className="mt-2 text-[11px] text-surface/50">
                        {formatDate(
                          lead.createdAt
                        )}
                      </p>
                    )}
                  </div>

                  {/* ESTADO DO LEAD */}
                  <span className="shrink-0 rounded-full border border-accent/25 bg-accent/10 px-3 py-1 text-[10px] font-semibold text-accent">
                    {lead.status ?? "—"}
                  </span>
                </article>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
}