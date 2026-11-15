
import { useState } from "react";

import type { ReactNode } from "react";

import {
  Link,
  NavLink,
  Outlet,
  useNavigate,
} from "react-router-dom";

import { useAuth } from "../../context/useAuth";

/**
 * Representa uma ligação do menu lateral.
 */
interface AdminNavItem {
  to: string;
  label: string;
  icon: ReactNode;
  end?: boolean;
}

/**
 * Agrupa várias opções de navegação
 * numa secção da sidebar.
 */
interface AdminNavGroup {
  label: string;
  items: AdminNavItem[];
}

const NAV_GROUPS: AdminNavGroup[] = [
  {
    label: "Geral",
    items: [
      {
        to: "/admin",
        end: true,
        label: "Visão geral",
        icon: (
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
              d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"
            />
          </svg>
        ),
      },
    ],
  },

  {
    label: "Conteúdo",
    items: [
      {
        to: "/admin/gestaoimoveis",
        label: "Imóveis",
        icon: (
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
        ),
      },

      {
        to: "/admin/posts",
        label: "Posts",
        icon: (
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
              d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
            />
          </svg>
        ),
      },

      {
        to: "/admin/sobre-mim",
        label: "Sobre mim",
        icon: (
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
              d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"
            />
          </svg>
        ),
      },

      {
        to: "/admin/testemunhos",
        label: "Testemunhos",
        icon: (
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
              d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"
            />
          </svg>
        ),
      },
    ],
  },

  {
    label: "CRM",
    items: [
      {
        to: "/admin/leads",
        label: "Leads",
        icon: (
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
              d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0z"
            />
          </svg>
        ),
      },

      {
        to: "/admin/avaliacoes",
        label: "Avaliações",
        icon: (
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
        ),
      },

      {
        to: "/admin/disc",
        label: "Perfis DISC",
        icon: (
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
              d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"
            />
          </svg>
        ),
      },
    ],
  },

  {
    label: "Utilizadores",
    items: [
      {
        to: "/admin/clientes",
        label: "Clientes",
        icon: (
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
        ),
      },
    ],
  },
  {
  label: "Conta",
    items: [
      {
        to: "/admin/definicoes",
        label: "Definições",
        icon: (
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
              d="M12 15.5a3.5 3.5 0 100-7 3.5 3.5 0 000 7z"
            />
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth="1.5"
              d="M19.4 15a1.65 1.65 0 00.33 1.82l.06.06-1.91 1.91-.06-.06A1.65 1.65 0 0016 18.4a1.65 1.65 0 00-1 1.52V20h-2.7v-.08A1.65 1.65 0 0011.3 18.4a1.65 1.65 0 00-1.82.33l-.06.06-1.91-1.91.06-.06A1.65 1.65 0 007.9 15a1.65 1.65 0 00-1.52-1H6.3v-2.7h.08A1.65 1.65 0 007.9 10.3a1.65 1.65 0 00-.33-1.82l-.06-.06 1.91-1.91.06.06A1.65 1.65 0 0011.3 6.9a1.65 1.65 0 001-1.52V5.3H15v.08a1.65 1.65 0 001 1.52 1.65 1.65 0 001.82-.33l.06-.06 1.91 1.91-.06.06A1.65 1.65 0 0019.4 10.3a1.65 1.65 0 001.52 1h.08V14h-.08A1.65 1.65 0 0019.4 15z"
            />
          </svg>
        ),
      },
    ],
  },
];

/**
 * Estrutura principal do painel Admin.
 *
 * Inclui:
 * - Sidebar de navegação.
 * - Menu expansível/recolhível.
 * - Informações do utilizador.
 * - Logout.
 * - Barra superior.
 * - Conteúdo das rotas filhas.
 */
export default function AdminLayout() {
  const { user, logout } = useAuth();

  const navigate = useNavigate();

  const [collapsed, setCollapsed] =
    useState<boolean>(false);

  const displayName =
    user?.userName || "Admin";

  const userInitial =
    displayName.charAt(0).toUpperCase();

  /**
   * Termina a sessão e redireciona
   * o utilizador para a página inicial.
   */
  const handleLogout = (): void => {
    logout();
    void navigate("/");
  };

  return (
    <div className="flex min-h-screen bg-primary">

      <aside
        className={`flex shrink-0 flex-col border-r border-white/8 bg-primary transition-all duration-300 ${
          collapsed ? "w-16" : "w-60"
        }`}
        aria-label="Navegação administrativa"
      >

        {/* ===================================
            LOGÓTIPO
           =================================== */}

        <div className="flex items-center gap-3 border-b border-white/8 px-4 py-5">

          <Link
            to="/"
            className="group flex shrink-0 items-center gap-3"
            title="Página inicial"
          >
            <div className="flex h-12 w-12 shrink-0 items-center justify-center transition-transform duration-300 group-hover:scale-105">
                <img
                  src="/images/pedro-fernandes-logo.png"
                  alt="Pedro Fernandes Real Estate"
                  className="h-full w-full object-contain"
                />
              </div>

            {!collapsed && (
              <div className="flex flex-col overflow-hidden">
                <span className="whitespace-nowrap text-sm font-semibold leading-none text-white">
                  Pedro Fernandes
                </span>

                <span className="mt-1 whitespace-nowrap text-[10px] leading-none tracking-widest text-accent uppercase">
                  Administração
                </span>
              </div>
            )}
          </Link>

          {/* RECOLHER SIDEBAR */}
          {!collapsed && (
            <button
              type="button"
              onClick={() =>
                setCollapsed(true)
              }
              className="ml-auto text-slate-500 transition-colors hover:text-white"
              aria-label="Recolher sidebar"
              title="Recolher menu"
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
                  d="M11 19l-7-7 7-7m8 14l-7-7 7-7"
                />
              </svg>
            </button>
          )}

          {/* EXPANDIR SIDEBAR */}
          {collapsed && (
            <button
              type="button"
              onClick={() =>
                setCollapsed(false)
              }
              className="mx-auto text-slate-500 transition-colors hover:text-white"
              aria-label="Expandir sidebar"
              title="Expandir menu"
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
                  d="M13 5l7 7-7 7M5 5l7 7-7 7"
                />
              </svg>
            </button>
          )}
        </div>

        {/* ===================================
            MENU DE NAVEGAÇÃO
           =================================== */}

        <nav
          className="flex-1 space-y-6 overflow-y-auto px-2 py-4"
          aria-label="Menu principal do administrador"
        >
          {NAV_GROUPS.map((group) => (
            <div key={group.label}>

              {/* TÍTULO DA SECÇÃO */}
              {!collapsed && (
                <p className="mb-2 px-2 text-[10px] font-semibold tracking-widest text-slate-600 uppercase">
                  {group.label}
                </p>
              )}

              {/* OPÇÕES */}
              <ul className="space-y-0.5">
                {group.items.map((item) => (
                  <li key={item.to}>

                    <NavLink
                      to={item.to}
                      end={item.end}
                      title={
                        collapsed
                          ? item.label
                          : undefined
                      }
                      aria-label={item.label}
                      className={({ isActive }) =>
                        `group flex items-center gap-3 rounded-xl px-2 py-2 text-sm transition-all ${
                          isActive
                            ? "bg-accent/15 text-accent"
                            : "text-slate-300 hover:bg-white/5 hover:text-white"
                        }`
                      }
                    >
                      {({ isActive }) => (
                        <>
                          {/* ÍCONE */}
                          <span
                            className={`shrink-0 transition-colors ${
                            isActive
                              ? "text-accent"
                              : "text-slate-400 group-hover:text-white"
                          }`}
                          >
                            {item.icon}
                          </span>

                          {/* TEXTO */}
                          {!collapsed && (
                            <span className="whitespace-nowrap">
                              {item.label}
                            </span>
                          )}
                        </>
                      )}
                    </NavLink>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </nav>

        {/* ===================================
            UTILIZADOR E LOGOUT
           =================================== */}

        <div className="border-t border-white/8 p-3">
          <div
            className={`flex items-center gap-3 ${
              collapsed
                ? "justify-center"
                : ""
            }`}
          >
            {/* AVATAR */}
            <div
              className="flex h-8 w-8 shrink-0 items-center justify-center rounded-xl border border-white/10 bg-slate-800"
              title={displayName}
            >
              <span className="text-xs font-semibold text-white">
                {userInitial}
              </span>
            </div>

            {/* INFORMAÇÃO */}
            {!collapsed && (
              <div className="min-w-0 flex-1">
                <p className="truncate text-xs font-medium text-white">
                  {displayName}
                </p>

                <p className="truncate text-[10px] text-slate-500">
                  {user?.email ?? ""}
                </p>
              </div>
            )}

            {/* TERMINAR SESSÃO */}
            {!collapsed && (
              <button
                type="button"
                onClick={handleLogout}
                className="shrink-0 text-slate-500 transition-colors hover:text-red-400"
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
            )}
          </div>

          {/* LOGOUT COM MENU RECOLHIDO */}
          {collapsed && (
            <button
              type="button"
              onClick={handleLogout}
              className="mt-3 flex w-full justify-center text-slate-500 transition-colors hover:text-red-400"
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
          )}
        </div>
      </aside>

      {/* =====================================
          CONTEÚDO PRINCIPAL
         ===================================== */}

      <div className="flex min-w-0 flex-1 flex-col">

        {/* TOPBAR */}
        <header className="flex h-14 shrink-0 items-center justify-between border-b border-white/8 bg-primary px-6">

          {/* BOAS-VINDAS */}
          <div className="flex items-center gap-3">

            <button
              type="button"
              onClick={() =>
                setCollapsed((current) => !current)
              }
              className="text-slate-500 transition-colors hover:text-white md:hidden"
              aria-label={
                collapsed
                  ? "Expandir menu"
                  : "Recolher menu"
              }
              title="Alternar menu"
            >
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
                  strokeWidth="2"
                  d="M4 6h16M4 12h16M4 18h16"
                />
              </svg>
            </button>

            <span className="hidden text-sm text-slate-500 md:block">
              Bem-vindo,{" "}
              <span className="text-white">
                {displayName}
              </span>
            </span>
          </div>

          {/* AÇÕES DO TOPO */}
          <div className="flex items-center gap-3">

            {/* NOTIFICAÇÕES - FUTURA INTEGRAÇÃO */}
            <span
              className="relative text-slate-500"
              role="img"
              aria-label="Notificações: funcionalidade em desenvolvimento"
              title="Notificações em desenvolvimento"
            >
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
                  d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"
                />
              </svg>
            </span>

            {/* VER SITE */}
            <Link
              to="/"
              className="flex items-center gap-1.5 rounded-lg border border-white/10 px-3 py-1.5 text-xs text-slate-500 transition-colors hover:border-white/20 hover:text-white"
            >
              <svg
                className="h-3.5 w-3.5"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M10 6H6a2 2 0 00-2 2v10a2 2 0 002 2h10a2 2 0 002-2v-4M14 4h6m0 0v6m0-6L10 14"
                />
              </svg>

              Ver site
            </Link>
          </div>
        </header>

        {/* ===================================
            CONTEÚDO DAS PÁGINAS
           =================================== */}

        <main className="flex-1 overflow-auto p-6 text-white">
          <Outlet />
        </main>
      </div>
    </div>
  );
}