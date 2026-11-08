import { Link } from 'react-router-dom';

interface FooterLink {
  to: string;
  label: string;
}

interface SocialLink {
  label: string;
  href: string;
  icon: string;
}

const CONSULTANT = {
  name: "FREDERICO",
  role: "Consultor",
  email: "admin.test@consultantwebpage.com",
  description:
    "Consultoria imobiliária moderna, apoiada em dados e tecnologia, para tornar cada compra ou venda de casa mais simples e transparente.",
};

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

export default function Footer() {
  const year: number = new Date().getFullYear();

  const activeSocialLinks = SOCIAL_LINKS.filter(
    (social) => social.href.trim().length > 0
  );

  const consultantInitial =
    CONSULTANT.name.charAt(0).toUpperCase();

  return (
    <footer className="border-t border-white/5 bg-slate-950 px-6 pt-16 pb-8 text-slate-400 md:px-12">
      <div className="mx-auto max-w-6xl">
        <div className="mb-12 grid grid-cols-1 gap-10 md:grid-cols-4">

          <div className="space-y-4 md:col-span-2">
            <Link
              to="/"
              className="group flex w-fit items-center gap-2"
              aria-label="Ir para a página inicial"
            >
              <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-linear-to-tr from-orange-500 to-orange-600 shadow-lg shadow-orange-500/20 transition-transform group-hover:rotate-6">
                <span className="text-base font-black text-white">
                  {consultantInitial}
                </span>
              </div>

              <div className="flex flex-col">
                <span className="text-sm leading-none font-bold tracking-tight text-white">
                  {CONSULTANT.name}
                </span>

                <span className="mt-1 text-[9px] font-semibold tracking-[0.2em] text-orange-500 uppercase">
                  {CONSULTANT.role}
                </span>
              </div>
            </Link>

            <p className="max-w-sm text-sm leading-relaxed">
              {CONSULTANT.description}
            </p>

            {/* Redes sociais configuradas */}
            {activeSocialLinks.length > 0 && (
              <div className="flex items-center gap-2 pt-2">
                {activeSocialLinks.map((social) => (
                  <a
                    key={social.label}
                    href={social.href}
                    target="_blank"
                    rel="noopener noreferrer"
                    aria-label={`Visitar ${social.label}`}
                    title={social.label}
                    className="flex h-9 w-9 items-center justify-center rounded-lg border border-white/10 bg-white/5 text-slate-400 transition-all hover:border-orange-500/30 hover:bg-orange-500/10 hover:text-orange-400"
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
                ))}
              </div>
            )}
          </div>

          <nav aria-label="Navegação do rodapé">
            <h3 className="mb-4 text-xs font-bold tracking-wider text-white uppercase">
              Navegação
            </h3>

            <ul className="space-y-2.5">
              {QUICK_LINKS.map((link) => (
                <li key={link.to}>
                  <Link
                    to={link.to}
                    className="text-sm transition-colors hover:text-orange-400"
                  >
                    {link.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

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
                      className="text-sm transition-colors hover:text-orange-400"
                    >
                      {link.label}
                    </Link>
                  </li>
                ))}
              </ul>
            </nav>

            <a
              href={`mailto:${CONSULTANT.email}`}
              className="block text-sm transition-colors hover:text-orange-400"
            >
              {CONSULTANT.email}
            </a>
          </div>
        </div>

        <div className="flex flex-col items-center justify-between gap-3 border-t border-white/5 pt-6 sm:flex-row">
          <p className="text-xs text-slate-600">
            © {year} {CONSULTANT.name} {CONSULTANT.role}.
            {" "}Todos os direitos reservados.
          </p>

          <p className="text-xs text-slate-700">
            Feito com dedicação em Portugal 🇵🇹
          </p>
        </div>
      </div>
    </footer>
  );
}