
import type { ReactNode } from "react";

import {
  Link,
  NavLink,
  Outlet,
  useNavigate,
} from "react-router-dom";

import { useAuth } from "../../context/useAuth";

/**
 * Representa uma opção da barra
 * de navegação da área pessoal.
 */
interface DashboardNavItem {
  to: string;
  label: string;
  icon: ReactNode;
}

const NAV_ITEMS: DashboardNavItem[] = [
  {
    to: "/dashboard/favoritos",
    label: "Favoritos",
    icon: (
      <svg
        className="h-4 w-4"
        fill="none"
        stroke="currentColor"
        viewBox="0 0 24 24"
        aria-hidden="true"
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth="1.5"
          d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z"
        />
      </svg>
    ),
  },

  {
    to: "/observatorio",
    label: "Mercado",
    icon: (
      <svg
        className="h-4 w-4"
        fill="none"
        stroke="currentColor"
        viewBox="0 0 24 24"
        aria-hidden="true"
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth="1.5"
          d="M13 7h8m0 0v8m0-8l-8 8-4-4-6 6"
        />
      </svg>
    ),
  },

  {
    to: "/avaliacao",
    label: "Estudo de Mercado",
    icon: (
      <svg
        className="h-4 w-4"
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
    ),
  },

  {
    to: "/discquiz",
    label: "Perfil DISC",
    icon: (
      <svg
        className="h-4 w-4"
        fill="none"
        stroke="currentColor"
        viewBox="0 0 24 24"
        aria-hidden="true"
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth="1.5"
          d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"
        />
      </svg>
    ),
  },

  {
    to: "/dashboard/definicoes",
    label: "Definições",
    icon: (
      <svg
        className="h-4 w-4"
        fill="none"
        stroke="currentColor"
        viewBox="0 0 24 24"
        aria-hidden="true"
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth="1.5"
          d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z"
        />
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          strokeWidth="1.5"
          d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"
        />
      </svg>
    ),
  },
];

/**
 * Estrutura principal da área pessoal
 * dos utilizadores autenticados.
 *
 * Inclui:
 * - Barra de navegação horizontal.
 * - Informações do utilizador.
 * - Logout.
 * - Conteúdo das rotas filhas.
 */
export default function DashboardLayout() {
  const { user, logout } = useAuth();

  const isAdmin = user?.usersRoleId === 1;

  const navigate = useNavigate();

  // ========================================
  // DADOS DO UTILIZADOR
  // ========================================

  const displayName =
    user?.userName || "Cliente";

  const userInitial =
    displayName.charAt(0).toUpperCase();

  // ========================================
  // LOGOUT
  // ========================================

  /**
   * Termina a sessão e redireciona
   * o utilizador para a página inicial.
   */
  const handleLogout = (): void => {
    logout();
    void navigate("/");
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen bg-slate-50">

      {/* =====================================
          BARRA DE NAVEGAÇÃO
         ===================================== */}

      <header className="sticky top-0 z-40 border-b border-slate-200 bg-white">

        <div className="mx-auto flex h-14 max-w-6xl items-center justify-between gap-4 px-6">

          {/* LOGÓTIPO */}
          <Link
            to="/"
            className="group flex shrink-0 items-center gap-2"
          >
            <div className="flex h-7 w-7 items-center justify-center rounded-lg bg-orange-500 transition-transform group-hover:rotate-6">
              <span className="text-xs font-black text-white">
                F
              </span>
            </div>

            <span className="hidden text-sm font-semibold text-slate-800 sm:block">
              Área Pessoal
            </span>
          </Link>

          {/* =================================
              NAVEGAÇÃO CENTRAL
             ================================= */}

          <nav
            className="flex items-center gap-1 overflow-x-auto"
            aria-label="Navegação da área pessoal"
          >
            {/* ACESSO AO DASHBOARD ADMINISTRATIVO */}
            {isAdmin && (
              <NavLink
                to="/admin"
                title="Dashboard Administrativo"
                className={({ isActive }) =>
                  `flex items-center gap-1.5 whitespace-nowrap rounded-lg px-3 py-1.5 text-xs font-semibold transition-all ${
                    isActive
                      ? "bg-[#AD816B] text-white"
                      : "bg-[#152131] text-white hover:bg-[#233244]"
                  }`
                }
              >
                <svg
                  className="h-4 w-4"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <rect
                    x="3"
                    y="3"
                    width="7"
                    height="7"
                    rx="1"
                    strokeWidth="1.5"
                  />
                  <rect
                    x="14"
                    y="3"
                    width="7"
                    height="7"
                    rx="1"
                    strokeWidth="1.5"
                  />
                  <rect
                    x="3"
                    y="14"
                    width="7"
                    height="7"
                    rx="1"
                    strokeWidth="1.5"
                  />
                  <rect
                    x="14"
                    y="14"
                    width="7"
                    height="7"
                    rx="1"
                    strokeWidth="1.5"
                  />
                </svg>

                <span>Dashboard</span>
              </NavLink>
            )}

            {/* RESTANTES OPÇÕES DA ÁREA PESSOAL */}
            {NAV_ITEMS.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                title={item.label}
                className={({ isActive }) =>
                  `flex items-center gap-1.5 whitespace-nowrap rounded-lg px-3 py-1.5 text-xs font-medium transition-all ${
                    isActive
                      ? "bg-orange-50 text-orange-600"
                      : "text-slate-500 hover:bg-slate-100 hover:text-slate-800"
                  }`
                }
              >
                {item.icon}

                <span className="hidden md:block">
                  {item.label}
                </span>
              </NavLink>
            ))}
          </nav>

          {/* =================================
              UTILIZADOR E LOGOUT
             ================================= */}

          <div className="flex shrink-0 items-center gap-3">

            {/* INFORMAÇÕES DO UTILIZADOR */}
            <div className="hidden flex-col items-end sm:flex">
              <span className="text-xs font-medium text-slate-800">
                {displayName}
              </span>

              <span className="text-[10px] text-slate-400">
                {user?.email ?? ""}
              </span>
            </div>

            {/* AVATAR */}
            <div
              className="flex h-7 w-7 items-center justify-center rounded-lg border border-slate-200 bg-slate-100 text-xs font-semibold text-slate-600"
              title={displayName}
            >
              {userInitial}
            </div>

            {/* TERMINAR SESSÃO */}
            <button
              type="button"
              onClick={handleLogout}
              className="text-slate-400 transition-colors hover:text-red-500"
              aria-label="Terminar sessão"
              title="Sair"
            >
              <svg
                className="h-4 w-4"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"
                />
              </svg>
            </button>
          </div>
        </div>
      </header>

      {/* =====================================
          CONTEÚDO PRINCIPAL
         ===================================== */}

      <main className="mx-auto max-w-6xl px-6 py-8">
        <Outlet />
      </main>
    </div>
  );
}