import { useEffect, useState } from "react";

import type { ReactNode } from "react";

import { Link } from "react-router-dom";

import { useAuth } from "../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../config/api";

// ==========================================
// TIPOS
// ==========================================

type StatAccent = "accent" | "blue" | "red";

interface StatCardProps {
  label: string;
  value: number;
  icon: ReactNode;
  accent?: StatAccent;
  loading: boolean;
}

interface DashboardProperty {
  realEstateId: number;
  isActive?: boolean | null;
}

interface LeadContact {
  email?: string | null;
}

interface DashboardLead {
  inquiryId: number;
  clientName: string;
  status: string;
  message?: string | null;
  createdAt?: string | null;
  contact?: LeadContact | null;
}

interface PendingEvaluation {
  evaluationId: number;
}

interface PendingUser {
  userId: number;
}

interface DashboardData {
  properties: DashboardProperty[];
  leads: DashboardLead[];
  pendingEvaluations: PendingEvaluation[];
  pendingUsers: PendingUser[];
}

interface QuickLink {
  to: string;
  label: string;
}

// ==========================================
// IDENTIDADE VISUAL
// ==========================================

/**
 * Cores dos indicadores.
 *
 * Accent: cobre oficial da marca.
 * Blue: informação e contactos.
 * Red: ações que requerem atenção.
 *
 * Os fundos e bordas seguem
 * a identidade do AdminDashboard.
 */
const ACCENT_CLASSES: Record<
  StatAccent,
  string
> = {
  accent:
    "text-accent bg-accent/10 border-accent/25",

  blue:
    "text-blue-400 bg-blue-500/10 border-blue-500/20",

  red:
    "text-red-400 bg-red-500/10 border-red-500/20",
};

// ==========================================
// ESTADOS DAS LEADS
// ==========================================

const LEAD_STATUS_STYLES: Record<
  string,
  string
> = {
  Novo:
    "bg-blue-500/10 text-blue-400 border-blue-500/20",

  "Em contacto":
    "bg-accent/10 text-accent border-accent/25",

  Fechado:
    "bg-emerald-500/10 text-emerald-400 border-emerald-500/20",
};

const DEFAULT_STATUS_STYLE =
  "bg-white/5 text-surface/70 border-white/10";

// ==========================================
// ACESSOS RÁPIDOS
// ==========================================

const QUICK_LINKS: QuickLink[] = [
  {
    to: "/admin/gestaoimoveis",
    label: "Gerir imóveis",
  },
  {
    to: "/admin/leads",
    label: "Ver leads",
  },
  {
    to: "/admin/avaliacoes",
    label: "Avaliações pendentes",
  },
  {
    to: "/admin/clientes",
    label: "Aprovar utilizadores",
  },
];

// ==========================================
// ESTADO INICIAL
// ==========================================

const EMPTY_DASHBOARD: DashboardData = {
  properties: [],
  leads: [],
  pendingEvaluations: [],
  pendingUsers: [],
};

// ==========================================
// FUNÇÕES DE VALIDAÇÃO
// ==========================================

/**
 * Confirma se o valor recebido
 * é um objeto que pode ser inspecionado.
 */
function isRecord(
  value: unknown
): value is Record<string, unknown> {
  return (
    typeof value === "object" &&
    value !== null &&
    !Array.isArray(value)
  );
}

/**
 * Valida os campos essenciais
 * de cada imóvel.
 */
function isDashboardProperty(
  value: unknown
): value is DashboardProperty {
  return (
    isRecord(value) &&
    typeof value.realEstateId === "number" &&
    (
      value.isActive == null ||
      typeof value.isActive === "boolean"
    )
  );
}

/**
 * Valida os campos essenciais
 * dos leads apresentados no painel.
 */
function isDashboardLead(
  value: unknown
): value is DashboardLead {
  return (
    isRecord(value) &&
    typeof value.inquiryId === "number" &&
    typeof value.clientName === "string" &&
    typeof value.status === "string" &&
    (
      value.createdAt == null ||
      typeof value.createdAt === "string"
    ) &&
    (
      value.message == null ||
      typeof value.message === "string"
    )
  );
}

/**
 * Valida o identificador
 * de um pedido de avaliação.
 */
function isPendingEvaluation(
  value: unknown
): value is PendingEvaluation {
  return (
    isRecord(value) &&
    typeof value.evaluationId === "number"
  );
}

/**
 * Valida o identificador
 * de um utilizador pendente.
 */
function isPendingUser(
  value: unknown
): value is PendingUser {
  return (
    isRecord(value) &&
    typeof value.userId === "number"
  );
}

/**
 * Converte uma resposta JSON
 * numa lista validada.
 */
function parseArray<T>(
  value: unknown,
  validator: (item: unknown) => item is T
): T[] {
  if (!Array.isArray(value)) {
    throw new Error(
      "A API devolveu uma lista inválida."
    );
  }

  if (!value.every(validator)) {
    throw new Error(
      "A API devolveu dados incompletos ou inválidos."
    );
  }

  return value;
}

/**
 * O endpoint das avaliações pendentes
 * poderá devolver um array ou um objeto
 * com a propriedade hasProfile.
 *
 * Mantemos a implementação existente.
 */
function parsePendingEvaluations(
  value: unknown
): PendingEvaluation[] {
  if (Array.isArray(value)) {
    return parseArray(
      value,
      isPendingEvaluation
    );
  }

  if (isRecord(value)) {
    return parseArray(
      value.hasProfile,
      isPendingEvaluation
    );
  }

  throw new Error(
    "A API devolveu avaliações pendentes inválidas."
  );
}

// ==========================================
// COMPONENTE STAT CARD
// ==========================================

/**
 * Apresenta um indicador estatístico
 * com a identidade visual oficial.
 */
function StatCard({
  label,
  value,
  icon,
  accent = "accent",
  loading,
}: StatCardProps) {
  return (
    <div className="group flex items-start justify-between rounded-2xl border border-white/10 bg-primary p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/30 hover:shadow-lg hover:shadow-black/10">

      {/* INDICADOR */}
      <div>
        <p className="mb-2 text-xs font-semibold tracking-wider text-surface/65 uppercase">
          {label}
        </p>

        {loading ? (
          <div className="h-8 w-14 animate-pulse rounded bg-white/10" />
        ) : (
          <p className="text-3xl font-black text-white">
            {value}
          </p>
        )}
      </div>

      {/* ÍCONE */}
      <div
        className={`shrink-0 rounded-xl border p-3 transition-transform duration-300 group-hover:scale-105 ${
          ACCENT_CLASSES[accent]
        }`}
      >
        {icon}
      </div>
    </div>
  );
}

// ==========================================
// OVERVIEW
// ==========================================

/**
 * Página principal do painel administrativo.
 *
 * Apresenta:
 * - Imóveis ativos.
 * - Leads por tratar.
 * - Avaliações pendentes.
 * - Utilizadores por aprovar.
 * - Leads recentes.
 * - Acessos rápidos.
 */
export default function Overview() {
  const { user, token } = useAuth();

  const userId = user?.userId;

  // ========================================
  // ESTADOS
  // ========================================

  const [dashboard, setDashboard] =
    useState<DashboardData>(EMPTY_DASHBOARD);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  // ========================================
  // CARREGAMENTO DOS DADOS
  // ========================================

  useEffect(() => {
    if (userId == null || !token) {
      return;
    }

    const controller =
      new AbortController();

    const fetchAll = async (): Promise<void> => {
      setLoading(true);
      setError("");

      try {
        const requestOptions: RequestInit = {
          headers: {
            Authorization: `Bearer ${token}`,
          },
          signal: controller.signal,
        };

        /**
         * Carrega os quatro conjuntos
         * de dados em paralelo.
         *
         * Os endpoints são mantidos
         * nesta atualização visual.
         */
        const [
          propertiesResponse,
          leadsResponse,
          evaluationsResponse,
          usersResponse,
        ] = await Promise.all([
          fetch(
            `${API_BASE}/realestate`,
            requestOptions
          ),

          fetch(
            `${API_BASE}/leads`,
            requestOptions
          ),

          fetch(
            `${API_BASE}/PropertyEvaluation/consultant/${userId}/pending`,
            requestOptions
          ),

          fetch(
            `${API_BASE}/users/pending`,
            requestOptions
          ),
        ]);

        if (
          !propertiesResponse.ok ||
          !leadsResponse.ok ||
          !evaluationsResponse.ok ||
          !usersResponse.ok
        ) {
          throw new Error(
            "Não foi possível carregar todos os dados do painel."
          );
        }

        // Converte as respostas para JSON.
        const [
          propertiesData,
          leadsData,
          evaluationsData,
          usersData,
        ]: unknown[] = await Promise.all([
          propertiesResponse.json(),
          leadsResponse.json(),
          evaluationsResponse.json(),
          usersResponse.json(),
        ]);

        if (controller.signal.aborted) {
          return;
        }

        const newDashboard: DashboardData = {
          properties: parseArray(
            propertiesData,
            isDashboardProperty
          ),

          leads: parseArray(
            leadsData,
            isDashboardLead
          ),

          pendingEvaluations:
            parsePendingEvaluations(
              evaluationsData
            ),

          pendingUsers: parseArray(
            usersData,
            isPendingUser
          ),
        };

        setDashboard(newDashboard);
      } catch (err: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar o dashboard:",
          err
        );

        setError(
          err instanceof Error
            ? err.message
            : "Não foi possível carregar os dados do painel."
        );

        setDashboard(EMPTY_DASHBOARD);
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchAll();

    return () => {
      controller.abort();
    };
  }, [userId, token]);

  // ========================================
  // CONTAGEM DE IMÓVEIS
  // ========================================

  /**
   * Conta os imóveis que não estão
   * explicitamente marcados como inativos.
   */
  const activePropertiesCount =
    dashboard.properties.filter(
      (property) =>
        property.isActive !== false
    ).length;

  // ========================================
  // CONTAGEM DE LEADS
  // ========================================

  /**
   * Conta os leads com estado Novo.
   */
  const newLeadsCount =
    dashboard.leads.filter(
      (lead) =>
        lead.status === "Novo"
    ).length;

  // ========================================
  // LEADS RECENTES
  // ========================================

  /**
   * Obtém os cinco leads mais recentes,
   * ordenados pela data de criação.
   */
  const recentLeads = [
    ...dashboard.leads,
  ]
    .sort((first, second) => {
      const firstDate = first.createdAt
        ? new Date(first.createdAt).getTime()
        : 0;

      const secondDate = second.createdAt
        ? new Date(second.createdAt).getTime()
        : 0;

      return (
        (Number.isNaN(secondDate)
          ? 0
          : secondDate) -
        (Number.isNaN(firstDate)
          ? 0
          : firstDate)
      );
    })
    .slice(0, 5);

  // ========================================
  // NOME DO ADMINISTRADOR
  // ========================================

  const firstName =
    user?.userName
      ?.trim()
      .split(/\s+/)[0] ||
    "Admin";

  // ========================================
  // SESSÃO INDISPONÍVEL
  // ========================================

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="rounded-2xl border border-white/10 bg-primary p-6 text-sm text-surface/80"
      >
        Não foi possível identificar
        a sessão do administrador.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-8">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div>
        <h1 className="text-2xl font-bold text-white">
          Bem-vindo, {firstName}
        </h1>

        <p className="mt-1 text-sm text-surface/65">
          Aqui está o que se passa
          na tua plataforma hoje.
        </p>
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
          INDICADORES PRINCIPAIS
         ===================================== */}

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">

        {/* IMÓVEIS ATIVOS */}
        <StatCard
          label="Imóveis ativos"
          value={activePropertiesCount}
          loading={loading}
          accent="accent"
          icon={
            <svg
              className="h-5 w-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4"
              />
            </svg>
          }
        />

        {/* LEADS POR TRATAR */}
        <StatCard
          label="Leads por tratar"
          value={newLeadsCount}
          loading={loading}
          accent="blue"
          icon={
            <svg
              className="h-5 w-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656-.126-1.283-.356-1.857M7 16.143a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0z"
              />
            </svg>
          }
        />

        {/* AVALIAÇÕES PENDENTES */}
        <StatCard
          label="Avaliações pendentes"
          value={
            dashboard.pendingEvaluations.length
          }
          loading={loading}
          accent="accent"
          icon={
            <svg
              className="h-5 w-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M9 7h6m0 10v-3m-3 3h.01M9 17h.01M9 14h.01M12 14h.01M15 11h.01M12 11h.01M9 11h.01M7 21h10a2 2 0 002-2V5a2 2 0 00-2-2H7a2 2 0 00-2 2v14a2 2 0 002 2z"
              />
            </svg>
          }
        />

        {/* UTILIZADORES POR APROVAR */}
        <StatCard
          label="Utilizadores por aprovar"
          value={dashboard.pendingUsers.length}
          loading={loading}
          accent="red"
          icon={
            <svg
              className="h-5 w-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"
              />
            </svg>
          }
        />
      </div>

      {/* =====================================
          LEADS RECENTES E ACESSOS RÁPIDOS
         ===================================== */}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">

        {/* =================================
            LEADS RECENTES
           ================================= */}

        <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm lg:col-span-2">

          {/* CABEÇALHO */}
          <div className="flex items-center justify-between border-b border-white/10 px-6 py-4">

            <h2 className="text-sm font-semibold text-white">
              Leads recentes
            </h2>

            <Link
              to="/admin/leads"
              className="inline-flex items-center gap-1 text-xs font-semibold text-accent transition-colors duration-300 hover:text-white"
            >
              Ver todos
              <span aria-hidden="true">→</span>
            </Link>
          </div>

          {/* CARREGAMENTO */}
          {loading ? (
            <div
              role="status"
              aria-label="A carregar leads recentes"
              className="space-y-3 p-6"
            >
              {[1, 2, 3].map((item) => (
                <div
                  key={item}
                  className="h-12 animate-pulse rounded-xl bg-white/5"
                />
              ))}
            </div>
          ) : recentLeads.length === 0 ? (

            /* SEM LEADS */
            <div className="flex flex-col items-center justify-center px-6 py-12 text-center">

              <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/25 bg-accent/10 text-accent">
                <svg
                  className="h-6 w-6"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="1.5"
                    d="M8 10h8m-8 4h5m-9 6 3.5-3H18a3 3 0 003-3V6a3 3 0 00-3-3H6a3 3 0 00-3 3v8a3 3 0 003 3h1"
                  />
                </svg>
              </div>

              <p className="text-sm font-semibold text-white">
                Ainda não há leads registados
              </p>

              <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
                Os contactos recebidos
                através da plataforma
                aparecerão nesta secção.
              </p>
            </div>
          ) : (

            /* LISTAGEM */
            <div className="divide-y divide-white/10">

              {recentLeads.map((lead) => {
                const statusStyle =
                  LEAD_STATUS_STYLES[
                    lead.status
                  ] ?? DEFAULT_STATUS_STYLE;

                return (
                  <article
                    key={lead.inquiryId}
                    className="flex items-center justify-between gap-4 px-6 py-4 transition-colors duration-300 hover:bg-white/5"
                  >
                    {/* INFORMAÇÃO */}
                    <div className="min-w-0">

                      <p className="truncate text-sm font-medium text-white">
                        {lead.clientName}
                      </p>

                      <p className="mt-1 truncate text-xs text-surface/65">
                        {lead.contact?.email ??
                          lead.message?.slice(0, 60) ??
                          "—"}
                      </p>
                    </div>

                    {/* ESTADO */}
                    <span
                      className={`shrink-0 rounded-full border px-2.5 py-1 text-[10px] font-semibold ${statusStyle}`}
                    >
                      {lead.status}
                    </span>
                  </article>
                );
              })}
            </div>
          )}
        </div>

        {/* =================================
            ACESSOS RÁPIDOS
           ================================= */}

        <div className="space-y-3 rounded-2xl border border-white/10 bg-primary p-6 shadow-sm">

          <h2 className="mb-2 text-sm font-semibold text-white">
            Acesso rápido
          </h2>

          {QUICK_LINKS.map((link) => (
            <Link
              key={link.to}
              to={link.to}
              className="group flex items-center justify-between rounded-xl border border-white/10 bg-white/5 px-4 py-3 text-sm text-surface/80 transition-all duration-300 hover:border-accent/40 hover:bg-accent/10 hover:text-white"
            >
              {link.label}

              <svg
                className="h-4 w-4 text-surface/60 transition-all duration-300 group-hover:translate-x-1 group-hover:text-accent"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M9 5l7 7-7 7"
                />
              </svg>
            </Link>
          ))}
        </div>
      </div>
    </div>
  );
}