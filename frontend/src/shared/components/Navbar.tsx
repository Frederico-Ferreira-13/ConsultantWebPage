import { useEffect, useState } from "react";
import type { MouseEvent } from "react";
import { Link, useNavigate } from "react-router-dom";

import { useAuth } from "../../features/auth/hooks/useAuth";

import { ROLE_IDS } from "../../config/roles";

interface NavLinkProps {
  to: string;
  icon: string;
  label: string;
  isScrolled: boolean;
  onClick?: () => void;
}

const ICONS = {
  home: "M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6",
  about: "M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z",
  market: "M13 7h8m0 0v8m0-8l-8 8-4-4-6 6",
  user: "M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z",
  logout: "M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1",
  favorites: "M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z",
  admin: "M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z M15 12a3 3 0 11-6 0 3 3 0 016 0z",
};

export default function Navbar() {
  const [isScrolled, setIsScrolled] = useState(false);
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);
  const [isLoggingOut, setIsLoggingOut] = useState(false);

  const { user, logout } = useAuth();
  const navigate = useNavigate();

  // Mantemos temporariamente o contrato atual.
  // Posteriormente será substituído por uma role
  // normalizada devolvida pelo Backend.
  const isAdmin =
    user?.usersRoleId === ROLE_IDS.ADMIN;

  const isConsultant =
    user?.usersRoleId === ROLE_IDS.CONSULTANT;

  const isClient =
    user?.usersRoleId === ROLE_IDS.CLIENT;

  const dashboardLink = isAdmin
    ? "/admin"
    : isConsultant
      ? "/consultant"
      : isClient
        ? "/dashboard/favoritos"
      : "/";

  const dashboardLabel = isAdmin
    ? "Painel Admin"
    : isConsultant
      ? "Painel do Consultor"
      : isClient
      ? "Área Pessoal"
      : "Página Inicial";

  useEffect(() => {
    const handleScroll = (): void => {
      setIsScrolled(window.scrollY > 50);
    };

    handleScroll();

    window.addEventListener("scroll", handleScroll, {
      passive: true,
    });

    return () => {
      window.removeEventListener("scroll", handleScroll);
    };
  }, []);

  const closeMobileMenu = (): void => {
    setIsMobileMenuOpen(false);
  };

  const handleLogout = async (): Promise<void> => {
    if (isLoggingOut) return;

    setIsLoggingOut(true);

    try {
      await logout();
      closeMobileMenu();
      navigate("/");
    } catch (error) {
      console.error("Erro ao terminar sessão:", error);
    } finally {
      setIsLoggingOut(false);
    }
  };

  const handleAvaliarClick = (
    event: MouseEvent<HTMLAnchorElement>
  ): void => {
    closeMobileMenu();

    if (!user) {
      event.preventDefault();
      navigate("/login");
    }
  };

  const favoritesLink = isAdmin
    ? "/admin"
    : isClient
      ? "/dashboard/favoritos"
      : user
        ? "/"
        : "/login";

  return (
    <>
      <nav
        aria-label="Navegação principal"
        className={`
          fixed z-50
          rounded-2xl
          border border-accent/20
          bg-primary/95
          shadow-[0_10px_35px_rgba(0,0,0,0.30)]
          backdrop-blur-2xl
          transition-all duration-500 ease-in-out
          ${
            isScrolled
              ? "top-4 left-1/2 flex w-[95%] -translate-x-1/2 flex-row items-center justify-between px-4 py-3 md:top-6 md:right-6 md:left-auto md:w-16 md:translate-x-0 md:flex-col md:px-2 md:py-6"
              : "top-4 left-1/2 flex w-[95%] max-w-6xl -translate-x-1/2 flex-row items-center justify-between px-4 py-4 md:px-6"
          }
        `}
      >
        {/* IDENTIDADE VISUAL */}

        <Link
          to="/"
          onClick={closeMobileMenu}
          className="group flex min-w-0 shrink-0 items-center gap-3"
          aria-label="Pedro Fernandes Real Estate - Página inicial"
        >
          {/* Monograma provisório.
              Substituiremos pelo logótipo oficial. */}

          <div
            className="
              flex h-20 w-20 shrink-0
              items-center justify-center
              transition-transform duration-300
              group-hover:scale-105
            "
          >
            <img
              src="/images/pedro-fernandes-logo.png"
              alt="Pedro Fernandes Real Estate"
              className="h-full w-full object-contain"
            />
          </div>

          {!isScrolled && (
            <div className="flex min-w-0 flex-col">
              <span
                className="
                  text-xs leading-none
                  font-semibold tracking-[0.12em]
                  text-white
                  sm:text-sm
                "
              >
                PEDRO FERNANDES
              </span>

              <span
                className="
                  mt-1 text-[10px]
                  font-medium tracking-[0.25em]
                  text-accent uppercase
                "
              >
                REAL ESTATE
              </span>
            </div>
          )}
        </Link>

        {/* NAVEGAÇÃO DESKTOP */}

        <div
          className={`hidden items-center transition-all duration-500 md:flex ${
            isScrolled
              ? "mt-8 flex-col gap-6"
              : "flex-row gap-6"
          }`}
        >
          <NavLink
            to={isAdmin ? "/admin/gestaoimoveis" : "/imoveis"}
            icon={ICONS.home}
            label={isAdmin ? "Gerir Imóveis" : "Imóveis"}
            isScrolled={isScrolled}
          />

          <NavLink
            to="/sobre"
            icon={ICONS.about}
            label="Sobre Mim"
            isScrolled={isScrolled}
          />

          <NavLink
            to="/observatorio"
            icon={ICONS.market}
            label="Mercado"
            isScrolled={isScrolled}
          />

          {user ? (
            <>
              <NavLink
                to={dashboardLink}
                icon={isAdmin ? ICONS.admin : ICONS.user}
                label={dashboardLabel}
                isScrolled={isScrolled}
              />

              <button
                type="button"
                onClick={() => void handleLogout()}
                disabled={isLoggingOut}
                title="Terminar sessão"
                aria-label="Terminar sessão"
                className="
                  group mr-4
                  flex items-center justify-center
                  text-white/70
                  transition-colors duration-300
                  hover:text-red-300
                  disabled:opacity-50
                "
              >
                <div
                  className="
                    rounded-xl
                    border border-white/10
                    bg-white/5 p-3
                    transition-all duration-300
                    group-hover:border-red-400/30
                    group-hover:bg-red-400/10
                  "
                >
                  <NavIcon path={ICONS.logout} />
                </div>

                {!isScrolled && (
                  <span className="ml-3 text-sm font-medium">
                    Sair
                  </span>
                )}
              </button>
            </>
          ) : (
            <NavLink
              to="/login"
              icon={ICONS.user}
              label="Login"
              isScrolled={isScrolled}
            />
          )}
        </div>

        {/* AÇÕES DESKTOP */}

        <div
          className={`hidden items-center transition-all duration-500 md:flex ${
            isScrolled
              ? "mt-6 flex-col gap-4"
              : "flex-row gap-3"
          }`}
        >
          {/* Favoritos */}

          <Link
            to={favoritesLink}
            className="
              relative rounded-xl
              border border-white/10
              bg-white/5 p-3
              text-white/70
              transition-all duration-300
              hover:border-accent/40
              hover:bg-accent/10
              hover:text-accent
            "
            title="Favoritos"
            aria-label="Favoritos"
          >
            <NavIcon path={ICONS.favorites} />
          </Link>

          {/* Avaliar imóvel */}

          <Link
            to="/avaliacao"
            onClick={handleAvaliarClick}
            className="
              flex shrink-0
              items-center justify-center
              rounded-xl
              bg-accent p-3
              font-semibold text-primary
              shadow-lg shadow-black/10
              transition-all duration-300
              hover:bg-[#c5a08a]
              hover:shadow-xl
            "
            title="Avaliar imóvel"
          >
            {isScrolled ? (
              <span aria-hidden="true">✦</span>
            ) : (
              <span className="px-4 py-1 text-sm">
                Avaliar
              </span>
            )}
          </Link>
        </div>

        {/* BOTÃO MENU MOBILE */}

        <button
          type="button"
          onClick={() =>
            setIsMobileMenuOpen((current) => !current)
          }
          aria-label={
            isMobileMenuOpen
              ? "Fechar menu"
              : "Abrir menu"
          }
          aria-expanded={isMobileMenuOpen}
          aria-controls="mobile-navigation"
          className="
            flex h-10 w-10
            items-center justify-center
            rounded-xl
            border border-accent/30
            bg-accent/10
            text-accent
            transition-colors duration-300
            hover:bg-accent/20
            md:hidden
          "
        >
          <span aria-hidden="true" className="text-xl">
            {isMobileMenuOpen ? "×" : "☰"}
          </span>
        </button>
      </nav>

      {/* NAVEGAÇÃO MOBILE */}

      {isMobileMenuOpen && (
        <div
          id="mobile-navigation"
          className="
            fixed top-20 right-4 left-4 z-40
            rounded-2xl
            border border-accent/20
            bg-primary
            p-4
            shadow-2xl
            md:hidden
          "
        >
          <div className="flex flex-col gap-2">
            <MobileLink
              to={isAdmin ? "/admin/gestaoimoveis" : "/imoveis"}
              label={isAdmin ? "Gerir Imóveis" : "Imóveis"}
              onClick={closeMobileMenu}
            />

            <MobileLink
              to="/sobre"
              label="Sobre Mim"
              onClick={closeMobileMenu}
            />

            <MobileLink
              to="/observatorio"
              label="Mercado"
              onClick={closeMobileMenu}
            />

            <MobileLink
              to={favoritesLink}
              label="Favoritos"
              onClick={closeMobileMenu}
            />

            <MobileLink
              to={user ? "/avaliacao" : "/login"}
              label="Avaliar Imóvel"
              onClick={closeMobileMenu}
            />

            {user ? (
              <>
                <MobileLink
                  to={dashboardLink}
                  label={dashboardLabel}
                  onClick={closeMobileMenu}
                />

                <button
                  type="button"
                  disabled={isLoggingOut}
                  onClick={() => void handleLogout()}
                  className="
                    rounded-xl px-4 py-3
                    text-left text-sm font-medium
                    text-red-300
                    transition-colors
                    hover:bg-white/5
                    disabled:opacity-50
                  "
                >
                  Terminar sessão
                </button>
              </>
            ) : (
              <MobileLink
                to="/login"
                label="Entrar"
                onClick={closeMobileMenu}
              />
            )}
          </div>
        </div>
      )}
    </>
  );
}

function NavIcon({ path }: { path: string }) {
  return (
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
        d={path}
      />
    </svg>
  );
}

function NavLink({
  to,
  icon,
  label,
  isScrolled,
  onClick,
}: NavLinkProps) {
  return (
    <Link
      to={to}
      onClick={onClick}
      className="
        group flex items-center justify-center
        text-white/75
        transition-colors duration-300
        hover:text-accent
      "
      title={label}
      aria-label={label}
    >
      <div
        className="
          rounded-xl
          border border-white/10
          bg-white/5 p-3
          transition-all duration-300
          group-hover:border-accent/40
          group-hover:bg-accent/10
        "
      >
        <NavIcon path={icon} />
      </div>

      {!isScrolled && (
        <span className="ml-3 text-sm font-medium">
          {label}
        </span>
      )}
    </Link>
  );
}

function MobileLink({
  to,
  label,
  onClick,
}: {
  to: string;
  label: string;
  onClick: () => void;
}) {
  return (
    <Link
      to={to}
      onClick={onClick}
      className="
        rounded-xl px-4 py-3
        text-sm font-medium
        text-white/80
        transition-all duration-300
        hover:bg-accent/10
        hover:text-accent
      "
    >
      {label}
    </Link>
  );
}