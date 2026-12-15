import { useState } from "react";

import {
  Link,
  NavLink,
  Outlet,
  useNavigate,
} from "react-router-dom";

import { useAuth } from "../features/auth/hooks/useAuth";

import NotificationBell from "../features/notifications/components/NotificationBell";

// ==========================================
// ÍCONES
// ==========================================

function DashboardIcon() {
  return (
    <svg
      className="h-5 w-5"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.5"
      viewBox="0 0 24 24"
      aria-hidden="true"
    >
      <rect
        x="3"
        y="3"
        width="7"
        height="7"
        rx="1"
      />
      <rect
        x="14"
        y="3"
        width="7"
        height="7"
        rx="1"
      />
      <rect
        x="3"
        y="14"
        width="7"
        height="7"
        rx="1"
      />
      <rect
        x="14"
        y="14"
        width="7"
        height="7"
        rx="1"
      />
    </svg>
  );
}

function MenuIcon() {
  return (
    <svg
      className="h-5 w-5"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      viewBox="0 0 24 24"
      aria-hidden="true"
    >
      <path
        d="M4 6h16M4 12h16M4 18h16"
        strokeLinecap="round"
      />
    </svg>
  );
}

function LogoutIcon() {
  return (
    <svg
      className="h-5 w-5"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.5"
      viewBox="0 0 24 24"
      aria-hidden="true"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"
      />
    </svg>
  );
}

// ==========================================
// NAVEGAÇÃO DO CONSULTOR
// ==========================================

const NAV_ITEMS = [
  {
    to: "/consultant",
    label: "Visão geral",
    end: true,
  },
] as const;

// ==========================================
// LAYOUT
// ==========================================

export default function ConsultantLayout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const [collapsed, setCollapsed] =
    useState(false);

  const [mobileOpen, setMobileOpen] =
    useState(false);

  const displayName =
    user?.userName || "Consultor";

  const userInitial =
    displayName.charAt(0).toUpperCase();

  // ========================================
  // LOGOUT
  // ========================================

  function handleLogout(): void {
    logout();
    void navigate("/login", {
      replace: true,
    });
  }

  return (
    <div className="flex min-h-screen bg-primary">

      {/* =====================================
          FUNDO DO MENU MOBILE
         ===================================== */}

      {mobileOpen && (
        <button
          type="button"
          className="fixed inset-0 z-30 bg-black/60 md:hidden"
          aria-label="Fechar menu"
          onClick={() => setMobileOpen(false)}
        />
      )}

      {/* =====================================
          SIDEBAR
         ===================================== */}

      <aside
        aria-label="Navegação do consultor"
        className={`
          fixed inset-y-0 left-0 z-40
          flex flex-col
          border-r border-white/8
          bg-primary
          transition-all duration-300

          ${
            mobileOpen
              ? "translate-x-0"
              : "-translate-x-full"
          }

          w-60 md:static md:translate-x-0

          ${
            collapsed
              ? "md:w-16"
              : "md:w-60"
          }
        `}
      >

        {/* LOGÓTIPO */}

        <div className="flex min-h-20 items-center gap-3 border-b border-white/8 px-3 py-4">

          <Link
            to="/consultant"
            onClick={() => setMobileOpen(false)}
            className="flex min-w-0 flex-1 items-center gap-3"
          >
            <img
              src="/images/pedro-fernandes-logo.png"
              alt="Pedro Fernandes Real Estate"
              className="h-11 w-11 shrink-0 object-contain"
            />

            <div
              className={`
                min-w-0
                ${collapsed ? "md:hidden" : ""}
              `}
            >
              <p className="truncate text-sm font-semibold text-white">
                Pedro Fernandes
              </p>

              <p className="mt-1 text-[10px] font-semibold tracking-widest text-accent uppercase">
                Área do Consultor
              </p>
            </div>
          </Link>

          {/* FECHAR MENU MOBILE */}

          <button
            type="button"
            onClick={() => setMobileOpen(false)}
            className="text-slate-400 hover:text-white md:hidden"
            aria-label="Fechar menu"
          >
            ✕
          </button>

          {/* RECOLHER SIDEBAR DESKTOP */}

          <button
            type="button"
            onClick={() =>
              setCollapsed((current) => !current)
            }
            className="hidden shrink-0 text-slate-400 hover:text-white md:block"
            aria-label={
              collapsed
                ? "Expandir sidebar"
                : "Recolher sidebar"
            }
            title={
              collapsed
                ? "Expandir menu"
                : "Recolher menu"
            }
          >
            {collapsed ? "»" : "«"}
          </button>
        </div>

        {/* ===================================
            MENU PRINCIPAL
           =================================== */}

        <nav
          className="flex-1 space-y-3 overflow-y-auto px-2 py-5"
          aria-label="Menu principal"
        >

          <p
            className={`
              px-2 text-[10px] font-semibold
              tracking-widest text-slate-500 uppercase
              ${collapsed ? "md:hidden" : ""}
            `}
          >
            Geral
          </p>

          {NAV_ITEMS.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.end}
              title={item.label}
              onClick={() => setMobileOpen(false)}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-xl px-2 py-2.5 text-sm transition-colors ${
                  isActive
                    ? "bg-accent/15 text-accent"
                    : "text-slate-300 hover:bg-white/5 hover:text-white"
                }`
              }
            >
              <span className="shrink-0">
                <DashboardIcon />
              </span>

              <span
                className={
                  collapsed ? "md:hidden" : ""
                }
              >
                {item.label}
              </span>
            </NavLink>
          ))}

        </nav>

        {/* ===================================
            IDENTIFICAÇÃO DO UTILIZADOR
           =================================== */}

        <div className="border-t border-white/8 p-3">

          <div className="flex items-center gap-3">

            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl border border-white/10 bg-slate-800">
              <span className="text-sm font-semibold text-white">
                {userInitial}
              </span>
            </div>

            <div
              className={`
                min-w-0 flex-1
                ${collapsed ? "md:hidden" : ""}
              `}
            >
              <p className="truncate text-xs font-medium text-white">
                {displayName}
              </p>

              <p className="truncate text-[10px] text-slate-500">
                {user?.email ?? ""}
              </p>
            </div>

          </div>

          {/* LOGOUT */}

          <button
            type="button"
            onClick={handleLogout}
            className="mt-4 flex w-full items-center gap-3 rounded-lg px-2 py-2 text-sm text-slate-400 transition-colors hover:bg-white/5 hover:text-red-400"
            title="Terminar sessão"
          >
            <LogoutIcon />

            <span
              className={
                collapsed ? "md:hidden" : ""
              }
            >
              Terminar sessão
            </span>
          </button>

        </div>
      </aside>

      {/* =====================================
          CONTEÚDO PRINCIPAL
         ===================================== */}

      <div className="flex min-w-0 flex-1 flex-col">

        {/* TOPBAR */}

        <header className="flex h-16 shrink-0 items-center justify-between border-b border-white/8 bg-primary px-4 sm:px-6">

          <div className="flex min-w-0 items-center gap-3">

            <button
              type="button"
              onClick={() => setMobileOpen(true)}
              className="text-slate-300 hover:text-white md:hidden"
              aria-label="Abrir menu"
            >
              <MenuIcon />
            </button>

            <div className="min-w-0">
              <p className="truncate text-sm font-medium text-white">
                Área do Consultor
              </p>

              <p className="hidden text-[11px] text-slate-500 sm:block">
                Bem-vindo, {displayName}
              </p>
            </div>

          </div>

          <div className="flex items-center gap-3">

            {/* NOTIFICAÇÕES */}

            <NotificationBell />

            {/* WEBSITE PÚBLICO */}

            <Link
              to="/"
              className="rounded-lg border border-white/10 px-3 py-2 text-xs text-slate-300 transition-colors hover:border-accent/50 hover:text-white"
            >
              Ver site
            </Link>

          </div>

        </header>

        {/* ROTAS FILHAS */}

        <main className="flex-1 p-4 text-white sm:p-6">
          <Outlet />
        </main>

      </div>
    </div>
  );
}