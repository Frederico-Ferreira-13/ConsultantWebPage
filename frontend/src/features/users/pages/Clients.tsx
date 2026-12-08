import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";

import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";
import { ROLES } from "../../../config/roles";

// ==========================================
// TIPOS
// ==========================================

type UserRole =
  | typeof ROLES.ADMIN
  | typeof ROLES.CONSULTANT
  | typeof ROLES.CLIENT;

type RoleFilter = "Todos" | UserRole;

/**
 * Estrutura dos utilizadores apresentados
 * na área administrativa.
 *
 * A correspondência entre usersRoleId
 * e role deve ser confirmada no Backend.
 */
interface PlatformUser {
  userId: number;
  fullName: string;
  email: string;
  phone?: string | null;
  createdAt?: string | null;
  usersRoleId?: number | null;
  role?: string | null;
  isApproved: boolean;
  isActive: boolean;
}

interface RoleBadgeProps {
  role?: string | null;
}

// ==========================================
// CONFIGURAÇÃO DOS PERFIS
// ==========================================

const ROLE_LABELS: Record<UserRole, string> = {
  [ROLES.ADMIN]: "Administrador",
  [ROLES.CONSULTANT]: "Consultor",
  [ROLES.CLIENT]: "Cliente",
};

/**
 * Identidade visual dos perfis:
 *
 * Administrador: cobre oficial
 * Consultor: azul identificativo
 * Cliente: neutro
 */
const ROLE_STYLES: Record<UserRole, string> = {
  [ROLES.ADMIN]:
    "border-accent/30 bg-accent/10 text-accent",

  [ROLES.CONSULTANT]:
    "border-blue-500/25 bg-blue-500/10 text-blue-400",

  [ROLES.CLIENT]:
    "border-white/15 bg-white/5 text-surface/75",
};

const DEFAULT_ROLE_STYLE =
  "border-white/15 bg-white/5 text-surface/60";

const ROLE_FILTER_OPTIONS: RoleFilter[] = [
  "Todos",
  ROLES.ADMIN,
  ROLES.CONSULTANT,
  ROLES.CLIENT,
];

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Confirma se a role recebida corresponde
 * a um dos papéis definidos na aplicação.
 */
function isUserRole(
  value?: string | null
): value is UserRole {
  return (
    value === ROLES.ADMIN ||
    value === ROLES.CONSULTANT ||
    value === ROLES.CLIENT
  );
}

/**
 * Verifica os campos essenciais
 * recebidos do Backend.
 */
function isPlatformUser(
  value: unknown
): value is PlatformUser {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.userId === "number" &&
    typeof item.fullName === "string" &&
    typeof item.email === "string" &&
    typeof item.isApproved === "boolean" &&
    typeof item.isActive === "boolean" &&
    (
      item.role == null ||
      typeof item.role === "string"
    ) &&
    (
      item.usersRoleId == null ||
      typeof item.usersRoleId === "number"
    ) &&
    (
      item.createdAt == null ||
      typeof item.createdAt === "string"
    ) &&
    (
      item.phone == null ||
      typeof item.phone === "string"
    )
  );
}

/**
 * Apresenta a data de registo
 * no formato português.
 */
function formatDate(
  value?: string | null
): string {
  if (!value) return "—";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "—";
  }

  return date.toLocaleDateString("pt-PT", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

// ==========================================
// COMPONENTE ROLE BADGE
// ==========================================

/**
 * Apresenta o perfil do utilizador
 * com a respetiva identificação visual.
 */
function RoleBadge({
  role,
}: RoleBadgeProps) {
  const knownRole = isUserRole(role);

  const label = knownRole
    ? ROLE_LABELS[role]
    : "Desconhecido";

  const style = knownRole
    ? ROLE_STYLES[role]
    : DEFAULT_ROLE_STYLE;

  return (
    <span
      className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${style}`}
    >
      {label}
    </span>
  );
}

// ==========================================
// CLIENTES E UTILIZADORES
// ==========================================

export default function Clients() {
  const { user, token } = useAuth();

  /**
   * A gestão de contas exige
   * permissões administrativas.
   *
   * A API também deve validar
   * as permissões no servidor.
   */
  const isAdmin = user?.usersRoleId === 1;

  // ========================================
  // ESTADOS
  // ========================================

  const [users, setUsers] =
    useState<PlatformUser[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [roleFilter, setRoleFilter] =
    useState<RoleFilter>("Todos");

  const [actioningId, setActioningId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR UTILIZADORES
  // ========================================

  /**
   * Consulta os utilizadores registados
   * na plataforma através da API.
   */
  const fetchUsers = useCallback(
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
          `${API_BASE}/users`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os utilizadores."
          );
        }

        const data: unknown =
          await response.json();

        if (signal?.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API devolveu uma lista de utilizadores inválida."
          );
        }

        if (!data.every(isPlatformUser)) {
          throw new Error(
            "A API devolveu utilizadores com dados inválidos."
          );
        }

        setUsers(data);
      } catch (err: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar utilizadores:",
          err
        );

        setError(
          err instanceof Error
            ? err.message
            : "Não foi possível carregar os utilizadores."
        );

        setUsers([]);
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

    void fetchUsers(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchUsers]);

  // ========================================
  // ATIVAR / DESATIVAR UTILIZADOR
  // ========================================

  /**
   * Altera o estado ativo de uma conta.
   *
   * Impede a desativação da própria
   * conta através desta interface.
   */
  const handleToggleActive = async (
    targetUser: PlatformUser
  ): Promise<void> => {
    if (
      !isAdmin ||
      !token ||
      actioningId !== null ||
      targetUser.userId === user?.userId
    ) {
      return;
    }

    setActioningId(targetUser.userId);
    setError("");

    try {
      const action = targetUser.isActive
        ? "deactivate"
        : "activate";

      const response = await fetch(
        `${API_BASE}/users/${targetUser.userId}/${action}`,
        {
          method: "PATCH",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível alterar o estado desta conta."
        );
      }

      setUsers((current) =>
        current.map((item) =>
          item.userId === targetUser.userId
            ? {
                ...item,
                isActive: !targetUser.isActive,
              }
            : item
        )
      );
    } catch (err: unknown) {
      console.error(
        "Erro ao alterar estado da conta:",
        err
      );

      setError(
        err instanceof Error
          ? err.message
          : "Não foi possível alterar o estado desta conta."
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // APROVAR UTILIZADOR
  // ========================================

  /**
   * Aprova uma conta que se encontra
   * pendente de aprovação.
   */
  const handleApprove = async (
    targetUser: PlatformUser
  ): Promise<void> => {
    if (
      !isAdmin ||
      !token ||
      actioningId !== null ||
      targetUser.isApproved
    ) {
      return;
    }

    setActioningId(targetUser.userId);
    setError("");

    try {
      const response = await fetch(
        `${API_BASE}/users/${targetUser.userId}/approve`,
        {
          method: "PATCH",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível aprovar esta conta."
        );
      }

      setUsers((current) =>
        current.map((item) =>
          item.userId === targetUser.userId
            ? {
                ...item,
                isApproved: true,
              }
            : item
        )
      );
    } catch (err: unknown) {
      console.error(
        "Erro ao aprovar utilizador:",
        err
      );

      setError(
        err instanceof Error
          ? err.message
          : "Não foi possível aprovar esta conta."
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // FILTRAR UTILIZADORES
  // ========================================

  /**
   * Filtra os utilizadores pelo papel
   * textual devolvido pela API.
   */
  const filteredUsers = useMemo<
    PlatformUser[]
  >(() => {
    if (roleFilter === "Todos") {
      return users;
    }

    return users.filter(
      (item) => item.role === roleFilter
    );
  }, [users, roleFilter]);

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
        consultar os utilizadores.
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
          Clientes e Utilizadores
        </h1>

        <p className="mt-1 text-sm text-surface/65">
          {users.length}{" "}
          {users.length === 1
            ? "utilizador registado"
            : "utilizadores registados"}
        </p>
      </div>

      {/* =====================================
          FILTROS POR PERFIL
         ===================================== */}

      <div
        className="flex flex-wrap items-center gap-2"
        aria-label="Filtrar utilizadores por perfil"
      >
        {ROLE_FILTER_OPTIONS.map((role) => {
          const label =
            role === "Todos"
              ? "Todos"
              : ROLE_LABELS[role];

          return (
            <button
              key={role}
              type="button"
              onClick={() =>
                setRoleFilter(role)
              }
              aria-pressed={
                roleFilter === role
              }
              className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all duration-300 ${
                roleFilter === role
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
          LISTAGEM DE UTILIZADORES
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">

        {/* CARREGAMENTO */}
        {loading ? (
          <div
            role="status"
            aria-label="A carregar utilizadores"
            className="space-y-3 p-6"
          >
            {[1, 2, 3, 4].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredUsers.length === 0 ? (

          /* SEM UTILIZADORES */
          <div className="flex flex-col items-center justify-center px-6 py-12 text-center">

            <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/30 bg-accent/10 text-2xl text-accent">
              ♙
            </div>

            <p className="text-sm font-semibold text-white">
              Nenhum utilizador encontrado
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Não existem utilizadores
              associados ao filtro selecionado.
            </p>
          </div>
        ) : (
          <div className="divide-y divide-white/10">

            {filteredUsers.map((targetUser) => (
              <article
                key={targetUser.userId}
                className="flex flex-col gap-3 px-6 py-5 transition-colors duration-300 hover:bg-white/5 md:flex-row md:items-center md:gap-6"
              >
                {/* =================================
                    INFORMAÇÃO DO UTILIZADOR
                   ================================= */}

                <div className="min-w-0 flex-1">

                  {/* NOME E ESTADOS */}
                  <div className="mb-2 flex flex-wrap items-center gap-2">

                    <p className="truncate text-sm font-semibold text-white">
                      {targetUser.fullName}
                    </p>

                    {/* PERFIL */}
                    <RoleBadge
                      role={targetUser.role}
                    />

                    {/* PENDENTE */}
                    {!targetUser.isApproved && (
                      <span className="rounded-full border border-accent/30 bg-accent/10 px-2.5 py-1 text-[10px] font-semibold text-accent">
                        Pendente
                      </span>
                    )}

                    {/* INATIVO */}
                    {!targetUser.isActive && (
                      <span className="rounded-full border border-red-500/25 bg-red-500/10 px-2.5 py-1 text-[10px] font-semibold text-red-400">
                        Inativo
                      </span>
                    )}
                  </div>

                  {/* CONTACTOS */}
                  <p className="truncate text-xs text-surface/70">
                    {targetUser.email}

                    {targetUser.phone
                      ? ` · ${targetUser.phone}`
                      : ""}
                  </p>

                  {/* DATA DE REGISTO */}
                  <p className="mt-2 text-[11px] text-surface/50">
                    Registado em{" "}
                    {formatDate(
                      targetUser.createdAt
                    )}
                  </p>
                </div>

                {/* =================================
                    AÇÕES ADMINISTRATIVAS
                   ================================= */}

                {isAdmin && (
                  <div className="flex shrink-0 flex-wrap items-center gap-2">

                    {/* APROVAR */}
                    {!targetUser.isApproved && (
                      <button
                        type="button"
                        onClick={() =>
                          void handleApprove(
                            targetUser
                          )
                        }
                        disabled={actioningId !== null}
                        className="rounded-lg border border-emerald-500/30 bg-emerald-500/10 px-3 py-2 text-xs font-medium text-emerald-400 transition-all duration-300 hover:bg-emerald-500/20 disabled:cursor-not-allowed disabled:opacity-50"
                      >
                        {actioningId === targetUser.userId
                          ? "A processar..."
                          : "Aprovar"}
                      </button>
                    )}

                    {/* ATIVAR / DESATIVAR */}
                    <button
                      type="button"
                      onClick={() =>
                        void handleToggleActive(
                          targetUser
                        )
                      }
                      disabled={
                        actioningId !== null ||
                        targetUser.userId === user?.userId
                      }
                      title={
                        targetUser.userId === user?.userId
                          ? "Não podes desativar a tua própria conta aqui."
                          : ""
                      }
                      className={`rounded-lg border px-3 py-2 text-xs font-medium transition-all duration-300 disabled:cursor-not-allowed disabled:opacity-50 ${
                        targetUser.isActive
                          ? "border-red-500/25 bg-red-500/10 text-red-400 hover:bg-red-500/20"
                          : "border-emerald-500/30 bg-emerald-500/10 text-emerald-400 hover:bg-emerald-500/20"
                      }`}
                    >
                      {targetUser.isActive
                        ? "Desativar"
                        : "Ativar"}
                    </button>
                  </div>
                )}
              </article>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}