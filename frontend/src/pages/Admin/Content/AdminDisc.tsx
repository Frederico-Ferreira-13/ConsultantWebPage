import { useEffect, useMemo, useState } from "react";

import { useAuth } from "../../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

/**
 * Os quatro perfis DISC.
 */
type DiscProfile = "D" | "I" | "S" | "C";

/**
 * Filtros disponíveis no painel.
 */
type DiscFilter = "Todos" | DiscProfile;

/**
 * Dados associados ao contacto de um lead.
 */
interface LeadContact {
  email?: string | null;
  phoneNumber?: string | null;
}

/**
 * Estrutura dos leads utilizados nesta página.
 *
 * Deve corresponder aos dados devolvidos
 * pelo endpoint GET /leads.
 */
interface Lead {
  inquiryId: number;
  clientName: string;
  message?: string | null;
  contact?: LeadContact | null;
  createdAt?: string | null;
  status?: string | null;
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
  color: string;
  bg: string;
  border: string;
  text: string;
}

const PROFILE_META: Record<DiscProfile, ProfileMeta> = {
  D: {
    label: "Dominante",
    emoji: "🦁",
    color: "#E54040",
    bg: "bg-red-500/10",
    border: "border-red-500/20",
    text: "text-red-400",
  },

  I: {
    label: "Influente",
    emoji: "🌟",
    color: "#F59E0B",
    bg: "bg-amber-500/10",
    border: "border-amber-500/20",
    text: "text-amber-400",
  },

  S: {
    label: "Estável",
    emoji: "🏡",
    color: "#10B981",
    bg: "bg-emerald-500/10",
    border: "border-emerald-500/20",
    text: "text-emerald-400",
  },

  C: {
    label: "Consciencioso",
    emoji: "🔬",
    color: "#6366F1",
    bg: "bg-indigo-500/10",
    border: "border-indigo-500/20",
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

/**
 * Verifica se uma string representa
 * um dos quatro perfis DISC.
 */
function isDiscProfile(
  value: string
): value is DiscProfile {
  return DISC_PROFILES.some(
    (profile) => profile === value
  );
}

/**
 * Extrai o perfil DISC de uma mensagem.
 *
 * Exemplo:
 * "Perfil Dominante (D)"
 *
 * Resultado:
 * "D"
 *
 * Se não encontrar um perfil válido,
 * devolve null.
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
 * Confirma os campos essenciais
 * de um lead recebido da API.
 *
 * A validação pode ser alargada
 * quando confirmarmos o DTO definitivo.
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
    (
      item.message === undefined ||
      item.message === null ||
      typeof item.message === "string"
    )
  );
}

/**
 * Apresenta a data no formato português.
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

export default function AdminDisc() {
  const { token } = useAuth();

  const [leads, setLeads] =
    useState<Lead[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [activeFilter, setActiveFilter] =
    useState<DiscFilter>("Todos");

  useEffect(() => {
    if (!token) {
      return;
    }

    const controller = new AbortController();

    const fetchLeads = async (): Promise<void> => {
      setLoading(true);
      setError("");

      try {
        const response = await fetch(
          `${API_BASE}/leads`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os resultados do DISC."
          );
        }

        const data: unknown = await response.json();

        if (controller.signal.aborted) {
          return;
        }

        const validLeads: Lead[] =
          Array.isArray(data)
            ? data.filter(isLead)
            : [];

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
          "Não foi possível carregar os resultados do DISC."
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
  }, [token]);

  /**
   * Processa os leads e mantém apenas
   * aqueles que contêm um perfil DISC.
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

  /**
   * Calcula quantos contactos existem
   * em cada perfil comportamental.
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

  /**
   * Apresenta todos os resultados
   * ou apenas os do perfil selecionado.
   */
  const filteredLeads = useMemo<DiscLead[]>(() => {
    if (activeFilter === "Todos") {
      return discLeads;
    }

    return discLeads.filter(
      (lead) =>
        lead.discProfile === activeFilter
    );
  }, [discLeads, activeFilter]);

  if (!token) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-white/10 bg-slate-900 p-6 text-sm text-slate-300"
      >
        É necessário iniciar sessão para consultar
        os resultados DISC.
      </div>
    );
  }

  return (
    <div className="space-y-6">

      {/* ===================================
          CABEÇALHO
         =================================== */}

      <div>
        <h1 className="text-2xl font-bold text-white">
          Perfis DISC
        </h1>

        <p className="mt-1 text-sm text-slate-500">
          {discLeads.length}{" "}
          {discLeads.length === 1
            ? "pessoa fez"
            : "pessoas fizeram"}{" "}
          o teste DISC
        </p>
      </div>

      {/* ===================================
          DISTRIBUIÇÃO POR PERFIL
         =================================== */}

      <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
        {DISC_PROFILES.map((profile) => {
          const meta = PROFILE_META[profile];

          return (
            <div
              key={profile}
              className={`rounded-2xl border bg-slate-900 p-5 ${meta.border}`}
            >
              <div className="mb-2 text-2xl">
                {meta.emoji}
              </div>

              <p
                className={`text-2xl font-black ${meta.text}`}
              >
                {counts[profile]}
              </p>

              <p className="mt-1 text-xs text-slate-500">
                {meta.label}
              </p>
            </div>
          );
        })}
      </div>

      {/* ===================================
          FILTROS
         =================================== */}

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
              className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all ${
                activeFilter === filter
                  ? "border-orange-500 bg-orange-500 text-white"
                  : "border-white/10 bg-white/5 text-slate-400 hover:border-white/30"
              }`}
            >
              {label}
            </button>
          );
        })}
      </div>

      {/* ===================================
          MENSAGEM DE ERRO
         =================================== */}

      {error && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-400"
        >
          {error}
        </div>
      )}

      {/* ===================================
          LISTA DE RESULTADOS
         =================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-slate-900">

        {loading ? (
          <div
            className="space-y-2 p-6"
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
          <p className="p-6 text-sm text-slate-500">
            Nenhum resultado do DISC encontrado
            para este filtro.
          </p>
        ) : (
          <div className="divide-y divide-white/5">
            {filteredLeads.map((lead) => {
              const meta =
                PROFILE_META[lead.discProfile];

              return (
                <article
                  key={lead.inquiryId}
                  className="flex items-center justify-between gap-4 px-6 py-4"
                >
                  <div className="min-w-0 flex-1">

                    {/* Nome e perfil */}
                    <div className="mb-1 flex flex-wrap items-center gap-2">
                      <p className="truncate text-sm font-medium text-white">
                        {lead.clientName}
                      </p>

                      <span
                        className={`rounded-full border px-2 py-0.5 text-[10px] font-semibold ${meta.bg} ${meta.border} ${meta.text}`}
                      >
                        {meta.emoji} {meta.label}
                      </span>
                    </div>

                    {/* Contactos */}
                    <p className="truncate text-xs text-slate-500">
                      {lead.contact?.email ?? "—"}

                      {lead.contact?.phoneNumber
                        ? ` · ${lead.contact.phoneNumber}`
                        : ""}
                    </p>

                    {/* Data */}
                    {lead.createdAt && (
                      <p className="mt-1 text-[11px] text-slate-500">
                        {formatDate(lead.createdAt)}
                      </p>
                    )}
                  </div>

                  {/* Estado do lead */}
                  <span className="shrink-0 rounded-full border border-white/10 bg-white/5 px-2.5 py-1 text-[10px] font-semibold text-slate-400">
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