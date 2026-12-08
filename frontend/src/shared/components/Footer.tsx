import { Link } from "react-router-dom";

// ==========================================
// TIPOS
// ==========================================

interface FooterLink {
  to: string;
  label: string;
}

interface SocialLink {
  label: string;
  href: string;
  icon: string;
}

// ==========================================
// DADOS DO CONSULTOR
// ==========================================

const CONSULTANT = {
  name: "Pedro Fernandes",
  role: "Real Estate",
  email: "admin.test@consultantwebpage.com",
  description:
    "Consultoria imobiliária moderna, apoiada em dados e tecnologia, para tornar cada compra ou venda de casa mais simples e transparente.",
};

// ==========================================
// NAVEGAÇÃO
// ==========================================

const QUICK_LINKS: FooterLink[] = [
  { to: "/imoveis", label: "Imóveis" },
  { to: "/sobre", label: "Sobre Mim" },
  { to: "/observatorio", label: "Mercado" },
];

const TOOLS_LINKS: FooterLink[] = [
  { to: "/discquiz", label: "Perfil DISC" },
  { to: "/avaliacao", label: "Estudo de Mercado" },
  { to: "/login", label: "Área Pessoal" },
];

// ==========================================
// REDES SOCIAIS
// ==========================================

const SOCIAL_LINKS: SocialLink[] = [
  {
    label: "Instagram",
    href: "",
    icon: "M7 2h10a5 5 0 015 5v10a5 5 0 01-5 5H7a5 5 0 01-5-5V7a5 5 0 015-5zm0 2a3 3 0 00-3 3v10a3 3 0 003 3h10a3 3 0 003-3V7a3 3 0 00-3-3H7zm5 3a5 5 0 110 10 5 5 0 010-10zm0 2a3 3 0 100 6 3 3 0 000-6zm5.5-3a1.5 1.5 0 100 3 1.5 1.5 0 000-3z",
  },
  {
    label: "Facebook",
    href: "",
    icon: "M22 12c0-5.523-4.477-10-10-10S2 6.477 2 12c0 4.991 3.657 9.128 8.438 9.879v-6.99h-2.54V12h2.54V9.797c0-2.506 1.492-3.89 3.777-3.89 1.094 0 2.238.195 2.238.195v2.46h-1.26c-1.243 0-1.63.771-1.63 1.562V12h2.773l-.443 2.89h-2.33v6.99C18.343 21.128 22 16.991 22 12z",
  },
  {
    label: "LinkedIn",
    href: "",
    icon: "M19 3a2 2 0 012 2v14a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h14zM8.34 18.34V9.68H5.67v8.66h2.67zM7.01 8.55a1.55 1.55 0 100-3.1 1.55 1.55 0 000 3.1zM18.34 18.34v-4.83c0-2.59-1.38-3.79-3.22-3.79-1.48 0-2.15.82-2.52 1.39v-1.2H9.93c.03.7 0 8.43 0 8.43h2.67v-4.71c0-.25.02-.5.1-.68.2-.5.67-1.03 1.45-1.03 1.03 0 1.44.78 1.44 1.93v4.49h2.75z",
  },
];

// ==========================================
// FOOTER
// ==========================================

/**
 * Rodapé principal do website.
 *
 * Utiliza a identidade visual oficial
 * da Pedro Fernandes Real Estate.
 *
 * Inclui:
 * - Logótipo
 * - Apresentação do consultor
 * - Navegação
 * - Ferramentas
 * - Redes sociais
 * - Direitos de autor
 */
export default function Footer() {
  // Ano atual.
  const year = new Date().getFullYear();

  // Apresenta apenas redes sociais
  // que tenham um endereço configurado.
  const activeSocialLinks = SOCIAL_LINKS.filter(
    (social) =>
      social.href.trim().length > 0
  );

  return (
    <footer className="border-t border-white/10 bg-primary px-6 pt-16 pb-8 text-surface/80 md:px-12">

      <div className="mx-auto max-w-6xl">

        {/* =====================================
            CONTEÚDO PRINCIPAL
           ===================================== */}

        <div className="mb-12 grid grid-cols-1 gap-10 md:grid-cols-4">

          {/* =====================================
              IDENTIDADE DO CONSULTOR
             ===================================== */}

          <div className="space-y-4 md:col-span-2">

            {/* LOGÓTIPO */}
            <Link
              to="/"
              className="group flex w-fit items-center gap-3"
              aria-label="Ir para a página inicial"
            >
              <div className="flex h-16 w-16 shrink-0 items-center justify-center transition-transform duration-300 group-hover:scale-105">
                <img
                  src="/images/pedro-fernandes-logo.png"
                  alt="Pedro Fernandes Real Estate"
                  className="h-full w-full object-contain"
                />
              </div>

              {/* NOME E MARCA */}
              <div className="flex flex-col">
                <span className="text-base leading-none font-bold tracking-tight text-white">
                  {CONSULTANT.name}
                </span>

                <span className="mt-1 text-[10px] font-semibold tracking-[0.2em] text-accent uppercase">
                  {CONSULTANT.role}
                </span>
              </div>
            </Link>

            {/* DESCRIÇÃO */}
            <p className="max-w-sm text-sm leading-relaxed text-surface/75">
              {CONSULTANT.description}
            </p>

            {/* =================================
                REDES SOCIAIS
               ================================= */}

            {activeSocialLinks.length > 0 && (
              <div className="flex items-center gap-2 pt-2">

                {activeSocialLinks.map(
                  (social) => (
                    <a
                      key={social.label}
                      href={social.href}
                      target="_blank"
                      rel="noopener noreferrer"
                      aria-label={`Visitar ${social.label}`}
                      title={social.label}
                      className="flex h-9 w-9 items-center justify-center rounded-lg border border-white/15 bg-white/5 text-surface/70 transition-all duration-300 hover:border-accent/50 hover:bg-accent/15 hover:text-accent"
                    >
                      <svg
                        className="h-4 w-4"
                        fill="currentColor"
                        viewBox="0 0 24 24"
                        aria-hidden="true"
                      >
                        <path d={social.icon} />
                      </svg>
                    </a>
                  )
                )}
              </div>
            )}
          </div>

          {/* =====================================
              NAVEGAÇÃO
             ===================================== */}

          <nav aria-label="Navegação do rodapé">

            <h3 className="mb-4 text-xs font-bold tracking-wider text-white uppercase">
              Navegação
            </h3>

            <ul className="space-y-2.5">

              {QUICK_LINKS.map((link) => (
                <li key={link.to}>
                  <Link
                    to={link.to}
                    className="text-sm text-surface/75 transition-colors duration-300 hover:text-accent"
                  >
                    {link.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

          {/* =====================================
              FERRAMENTAS E CONTACTO
             ===================================== */}

          <div>

            <nav aria-label="Ferramentas do rodapé">

              <h3 className="mb-4 text-xs font-bold tracking-wider text-white uppercase">
                Ferramentas
              </h3>

              <ul className="mb-6 space-y-2.5">
                {TOOLS_LINKS.map((link) => (
                  <li key={link.to}>
                    <Link
                      to={link.to}
                      className="text-sm text-surface/75 transition-colors duration-300 hover:text-accent"
                    >
                      {link.label}
                    </Link>
                  </li>
                ))}
              </ul>
            </nav>

            {/* EMAIL */}
            <a
              href={`mailto:${CONSULTANT.email}`}
              className="block text-sm text-surface/75 transition-colors duration-300 hover:text-accent"
            >
              {CONSULTANT.email}
            </a>
          </div>
        </div>

        {/* =====================================
            DIREITOS DE AUTOR
           ===================================== */}

        <div className="flex flex-col items-center justify-between gap-3 border-t border-white/10 pt-6 sm:flex-row">

          <p className="text-xs text-surface/60">
            © {year} {CONSULTANT.name}{" "}
            {CONSULTANT.role}. Todos os direitos
            reservados.
          </p>

          <p className="text-xs text-surface/50">
            Feito com dedicação em Portugal 🇵🇹
          </p>
        </div>
      </div>
    </footer>
  );
}