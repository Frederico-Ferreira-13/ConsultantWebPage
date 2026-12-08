import {
  useRef,
  useState,
} from "react";

import type {
  FormEvent,
} from "react";

import {
  Link,
  useNavigate,
} from "react-router-dom";

// ==========================================
// TIPOS
// ==========================================

interface HeroSlide {
  id: string;
  eyebrow: string;
  title: string;
  highlight: string;
  description: string;
  image: string;
  primaryLabel: string;
  primaryLink: string;
  secondaryLabel: string;
  secondaryLink: string;
}

interface ExperienceCard {
  id: string;
  category: string;
  title: string;
  description: string;
  image: string;
  to: string;
  label: string;
}

interface CollectionRowProps {
  eyebrow: string;
  title: string;
  description?: string;
  items: ExperienceCard[];
}

// ==========================================
// CONTEÚDO DO HERO
// ==========================================

/**
 * Os destaques apresentam experiências
 * e funcionalidades reais da plataforma.
 *
 * As fotografias são ilustrativas.
 * Não representam imóveis disponíveis.
 */
const HERO_SLIDES: HeroSlide[] = [
  {
    id: "discover",
    eyebrow: "PEDRO FERNANDES · REAL ESTATE",
    title: "Não procure apenas uma casa.",
    highlight: "Descubra a sua próxima história.",
    description:
      "Uma nova forma de explorar o imobiliário. " +
      "Visual, envolvente e criada à medida da sua vida.",
    image:
      "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=2200&q=85",
    primaryLabel: "Explorar imóveis",
    primaryLink: "/imoveis",
    secondaryLabel: "Conhecer o consultor",
    secondaryLink: "/sobre",
  },
  {
    id: "market",
    eyebrow: "INTELIGÊNCIA IMOBILIÁRIA",
    title: "Conhecer o mercado.",
    highlight: "Decidir com confiança.",
    description:
      "Explore ferramentas de análise e descubra " +
      "informação que o ajuda a preparar a sua próxima decisão.",
    image:
      "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=2200&q=85",
    primaryLabel: "Explorar o mercado",
    primaryLink: "/observatorio",
    secondaryLabel: "Pedir estudo de mercado",
    secondaryLink: "/avaliacao",
  },
  {
    id: "personal",
    eyebrow: "UMA EXPERIÊNCIA MAIS PESSOAL",
    title: "Cada pessoa é diferente.",
    highlight: "A sua procura também.",
    description:
      "Descubra o seu perfil DISC e perceba como " +
      "as suas preferências podem orientar a experiência imobiliária.",
    image:
      "https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?auto=format&fit=crop&w=2200&q=85",
    primaryLabel: "Descobrir o meu perfil",
    primaryLink: "/discquiz",
    secondaryLabel: "Saber mais",
    secondaryLink: "/sobre",
  },
];

// ==========================================
// COLEÇÕES DA HOMEPAGE
// ==========================================

/**
 * Coleção inicial de descoberta.
 *
 * Estas entradas levam a páginas existentes.
 * Não são anúncios de imóveis individuais.
 */
const DISCOVER_COLLECTION: ExperienceCard[] = [
  {
    id: "properties",
    category: "CATÁLOGO IMOBILIÁRIO",
    title: "Encontre o espaço certo",
    description:
      "Explore os imóveis disponíveis e imagine o seu próximo capítulo.",
    image:
      "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=900&q=80",
    to: "/imoveis",
    label: "Explorar imóveis",
  },
  {
    id: "evaluation",
    category: "ESTUDO DE MERCADO",
    title: "Quanto vale o seu imóvel?",
    description:
      "Experimente a simulação e solicite uma avaliação personalizada.",
    image:
      "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=900&q=80",
    to: "/avaliacao",
    label: "Começar estudo",
  },
  {
    id: "observatory",
    category: "DADOS E TENDÊNCIAS",
    title: "O mercado em perspetiva",
    description:
      "Conheça o Observatório de Mercado e as suas ferramentas.",
    image:
      "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=900&q=80",
    to: "/observatorio",
    label: "Ver observatório",
  },
  {
    id: "disc",
    category: "EXPERIÊNCIA PERSONALIZADA",
    title: "Qual é o seu perfil?",
    description:
      "Descubra como prefere comunicar, analisar e decidir.",
    image:
      "https://images.unsplash.com/photo-1600566753086-00f18fb6b3ea?auto=format&fit=crop&w=900&q=80",
    to: "/discquiz",
    label: "Descobrir perfil",
  },
];

/**
 * Coleção de conteúdos e apresentação.
 */
const EDITORIAL_COLLECTION: ExperienceCard[] = [
  {
    id: "market-content",
    category: "MERCADO EM FOCO",
    title: "Histórias do mercado",
    description:
      "Notícias, análises e conselhos imobiliários.",
    image:
      "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=900&q=80",
    to: "/mercado",
    label: "Explorar artigos",
  },
  {
    id: "consultant",
    category: "PEDRO FERNANDES",
    title: "Conheça quem está por trás",
    description:
      "Uma abordagem imobiliária que combina relação humana e tecnologia.",
    image:
      "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=900&q=80",
    to: "/sobre",
    label: "Conhecer a abordagem",
  },
  {
    id: "portfolio",
    category: "DESCOBERTA IMOBILIÁRIA",
    title: "O seu próximo capítulo",
    description:
      "Descubra oportunidades através do catálogo de imóveis.",
    image:
      "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=900&q=80",
    to: "/imoveis",
    label: "Ver catálogo",
  },
];

// ==========================================
// ÍCONES
// ==========================================

function ArrowIcon() {
  return (
    <svg
      className="h-4 w-4"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.8"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M5 12h14M13 6l6 6-6 6" />
    </svg>
  );
}

function ChevronIcon({
  direction,
}: {
  direction: "left" | "right";
}) {
  return (
    <svg
      className="h-5 w-5"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      {direction === "left" ? (
        <path d="m15 18-6-6 6-6" />
      ) : (
        <path d="m9 18 6-6-6-6" />
      )}
    </svg>
  );
}

// ==========================================
// CARTÃO DE EXPERIÊNCIA
// ==========================================

/**
 * Cartão inspirado na apresentação
 * de conteúdos das plataformas
 * de streaming.
 *
 * Não representa um anúncio
 * imobiliário individual.
 */
function ExperienceTile({
  item,
}: {
  item: ExperienceCard;
}) {
  return (
    <Link
      to={item.to}
      className="
        group relative block aspect-[4/3]
        w-[260px] shrink-0 snap-start
        overflow-hidden rounded-xl
        border border-white/10 bg-primary
        transition-all duration-500
        hover:-translate-y-1
        hover:border-accent/60
        hover:shadow-2xl hover:shadow-black/40
        focus-visible:outline-2
        focus-visible:outline-offset-4
        focus-visible:outline-accent
        sm:w-[320px]
        lg:w-[360px]
      "
      aria-label={`${item.title} — ${item.label}`}
    >
      {/* =====================================
          IMAGEM
         ===================================== */}

      <img
        src={item.image}
        alt=""
        loading="lazy"
        className="
          absolute inset-0 h-full w-full
          object-cover transition-transform
          duration-700
          group-hover:scale-110
        "
      />

      {/* =====================================
          SOBREPOSIÇÃO
         ===================================== */}

      <div
        className="
          absolute inset-0
          bg-linear-to-t
          from-primary
          via-primary/45
          to-primary/5
        "
      />

      {/* =====================================
          CONTEÚDO
         ===================================== */}

      <div className="absolute inset-0 flex flex-col justify-end p-5 sm:p-6">

        {/* CATEGORIA */}
        <p className="mb-2 text-[10px] font-bold tracking-[0.17em] text-[#D6AE98] uppercase">
          {item.category}
        </p>

        {/* TÍTULO */}
        <h3 className="max-w-[280px] text-xl leading-tight font-bold text-white sm:text-2xl">
          {item.title}
        </h3>

        {/* DESCRIÇÃO */}
        <p className="mt-2 line-clamp-2 max-w-[290px] text-xs leading-relaxed text-white/75">
          {item.description}
        </p>

        {/* AÇÃO */}
        <div
          className="
            mt-4 inline-flex items-center
            gap-2 text-xs font-semibold
            text-[#D6AE98]
            transition-all duration-300
            group-hover:gap-3
            group-hover:text-white
          "
        >
          {item.label}
          <ArrowIcon />
        </div>
      </div>
    </Link>
  );
}

// ==========================================
// LINHA DE COLEÇÃO
// ==========================================

/**
 * Coleção horizontal com scroll
 * por arrastamento ou botões.
 *
 * Em mobile, permite navegação
 * através do scroll horizontal.
 */
function CollectionRow({
  eyebrow,
  title,
  description,
  items,
}: CollectionRowProps) {
  const scrollRef =
    useRef<HTMLDivElement | null>(null);

  const scrollCollection = (
    direction: "left" | "right"
  ): void => {
    const container = scrollRef.current;

    if (!container) {
      return;
    }

    container.scrollBy({
      left: direction === "left" ? -360 : 360,
      behavior: "smooth",
    });
  };

  return (
    <section className="space-y-5">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div className="flex flex-wrap items-end justify-between gap-4 px-6 md:px-12">

        <div>
          <p className="mb-2 text-[10px] font-bold tracking-[0.2em] text-[#D6AE98] uppercase">
            {eyebrow}
          </p>

          <h2 className="text-2xl font-bold tracking-tight text-white md:text-3xl">
            {title}
          </h2>

          {description && (
            <p className="mt-2 max-w-xl text-sm text-white/55">
              {description}
            </p>
          )}
        </div>

        {/* SETAS DESKTOP */}
        <div className="hidden items-center gap-2 sm:flex">
          <button
            type="button"
            onClick={() =>
              scrollCollection("left")
            }
            aria-label={`Deslocar ${title} para a esquerda`}
            className="
              flex h-10 w-10 items-center
              justify-center rounded-full
              border border-white/20
              text-white/70 transition-colors
              hover:border-accent hover:bg-accent
              hover:text-white
            "
          >
            <ChevronIcon direction="left" />
          </button>

          <button
            type="button"
            onClick={() =>
              scrollCollection("right")
            }
            aria-label={`Deslocar ${title} para a direita`}
            className="
              flex h-10 w-10 items-center
              justify-center rounded-full
              border border-white/20
              text-white/70 transition-colors
              hover:border-accent hover:bg-accent
              hover:text-white
            "
          >
            <ChevronIcon direction="right" />
          </button>
        </div>
      </div>

      {/* =====================================
          COLEÇÃO
         ===================================== */}

      <div
        ref={scrollRef}
        className="
          flex snap-x snap-mandatory gap-4
          overflow-x-auto px-6 pb-5
          [scrollbar-width:none]
          [&::-webkit-scrollbar]:hidden
          md:px-12
        "
      >
        {items.map((item) => (
          <ExperienceTile
            key={item.id}
            item={item}
          />
        ))}
      </div>
    </section>
  );
}

// ==========================================
// HOMEPAGE
// ==========================================

/**
 * Página inicial cinematográfica
 * da Pedro Fernandes Real Estate.
 *
 * Experiência inspirada nas
 * plataformas de streaming.
 *
 * Inclui:
 * - Hero com destaques selecionáveis.
 * - Pesquisa de imóveis.
 * - Coleções horizontais.
 * - Ferramentas de descoberta.
 * - Apresentação do consultor.
 * - Acesso ao mercado editorial.
 *
 * Nesta fase, não são apresentados
 * imóveis fictícios.
 */
export default function Home() {
  const navigate = useNavigate();

  // ========================================
  // ESTADOS
  // ========================================

  const [activeSlide, setActiveSlide] =
    useState<number>(0);

  const [searchQuery, setSearchQuery] =
    useState<string>("");

  const currentSlide =
    HERO_SLIDES[activeSlide];

  // ========================================
  // PESQUISA
  // ========================================

  /**
   * Encaminha a pesquisa para
   * a página de imóveis.
   *
   * Mantém o parâmetro search
   * do Home anterior.
   */
  const handleSearch = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    const normalized =
      searchQuery.trim();

    if (!normalized) {
      void navigate("/imoveis");
      return;
    }

    const params = new URLSearchParams({
      search: normalized,
    });

    void navigate(
      `/imoveis?${params.toString()}`
    );
  };

  // ========================================
  // ALTERAR DESTAQUE
  // ========================================

  const selectSlide = (
    index: number
  ): void => {
    if (
      index < 0 ||
      index >= HERO_SLIDES.length
    ) {
      return;
    }

    setActiveSlide(index);
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen overflow-x-hidden bg-primary text-white">

      {/* =====================================
          1. HERO CINEMATOGRÁFICO
         ===================================== */}

      <section
        className="
          relative flex min-h-[610px]
          items-center overflow-hidden
          md:min-h-[680px]
        "
        aria-label="Destaques da plataforma"
      >
        {/* =================================
            IMAGEM DE FUNDO
           ================================= */}

        {HERO_SLIDES.map((slide, index) => (
          <img
            key={slide.id}
            src={slide.image}
            alt=""
            aria-hidden="true"
            fetchPriority={
              index === 0 ? "high" : "auto"
            }
            className={`
              absolute inset-0 h-full w-full
              object-cover
              transition-opacity duration-700
              ${
                activeSlide === index
                  ? "opacity-100"
                  : "pointer-events-none opacity-0"
              }
            `}
          />
        ))}

        {/* =================================
            GRADIENTES CINEMATOGRÁFICOS
           ================================= */}

        <div
          className="
            pointer-events-none absolute inset-0
            bg-linear-to-r
            from-primary via-primary/75
            to-primary/10
          "
        />

        <div
          className="
            pointer-events-none absolute inset-0
            bg-linear-to-t
            from-primary via-transparent
            to-primary/15
          "
        />

        {/* =================================
            CONTEÚDO HERO
           ================================= */}

        <div className="relative z-10 mx-auto w-full max-w-7xl px-6 py-20 md:px-12">

          <div className="max-w-2xl">

            {/* IDENTIFICAÇÃO */}
            <div className="mb-6 flex items-center gap-3">
              <span className="h-px w-9 bg-accent" />

              <span className="text-[11px] font-bold tracking-[0.2em] text-[#D6AE98] uppercase">
                {currentSlide.eyebrow}
              </span>
            </div>

            {/* TÍTULO */}
            <h1
              key={currentSlide.id}
              className="
                max-w-2xl text-4xl
                leading-[1.1] font-black
                tracking-tight text-white
                sm:text-5xl
                lg:text-6xl
              "
            >
              {currentSlide.title}

              <span className="mt-2 block text-[#D6AE98]">
                {currentSlide.highlight}
              </span>
            </h1>

            {/* DESCRIÇÃO */}
            <p
              className="
                mt-6 max-w-xl text-base
                leading-relaxed text-white/75
                md:text-lg
              "
            >
              {currentSlide.description}
            </p>

            {/* =================================
                AÇÕES
               ================================= */}

            <div className="mt-8 flex flex-wrap gap-3">

              {/* AÇÃO PRINCIPAL */}
              <Link
                to={currentSlide.primaryLink}
                className="
                  inline-flex items-center
                  justify-center gap-3
                  rounded-lg bg-accent
                  px-6 py-3.5 text-sm
                  font-bold text-white
                  shadow-lg shadow-black/20
                  transition-all duration-300
                  hover:bg-[#8F6755]
                  hover:shadow-xl
                  focus-visible:outline-2
                  focus-visible:outline-offset-2
                  focus-visible:outline-white
                "
              >
                {currentSlide.primaryLabel}
                <ArrowIcon />
              </Link>

              {/* AÇÃO SECUNDÁRIA */}
              <Link
                to={currentSlide.secondaryLink}
                className="
                  inline-flex items-center
                  justify-center rounded-lg
                  border border-white/30
                  bg-white/10 px-6 py-3.5
                  text-sm font-semibold text-white
                  backdrop-blur-md
                  transition-all duration-300
                  hover:border-white/60
                  hover:bg-white/20
                "
              >
                {currentSlide.secondaryLabel}
              </Link>
            </div>

            {/* =================================
                IDENTIFICAÇÃO DEMONSTRATIVA
               ================================= */}

            <p className="mt-6 text-[11px] text-white/45">
              Imagens ilustrativas de arquitetura
              e espaços habitacionais.
            </p>
          </div>
        </div>

        {/* =================================
            CONTROLOS DO HERO
           ================================= */}

        <div className="absolute right-6 bottom-10 left-6 z-20 flex items-center justify-between gap-4 md:right-12 md:left-12">

          {/* INDICADORES */}
          <div
            className="flex items-center gap-2"
            role="group"
            aria-label="Escolher destaque"
          >
            {HERO_SLIDES.map((slide, index) => (
              <button
                key={slide.id}
                type="button"
                onClick={() =>
                  selectSlide(index)
                }
                aria-label={`Mostrar destaque ${index + 1}`}
                aria-pressed={
                  activeSlide === index
                }
                className={`
                  h-1.5 rounded-full
                  transition-all duration-300
                  ${
                    activeSlide === index
                      ? "w-10 bg-accent"
                      : "w-5 bg-white/40 hover:bg-white"
                  }
                `}
              />
            ))}
          </div>

          {/* CONTADOR */}
          <p className="text-xs font-semibold tracking-widest text-white/60">
            0{activeSlide + 1}
            <span className="mx-2 text-accent">/</span>
            0{HERO_SLIDES.length}
          </p>
        </div>
      </section>

      {/* =====================================
          2. PESQUISA CINEMATOGRÁFICA
         ===================================== */}

      <section className="relative z-20 px-6 md:px-12">

        <div className="mx-auto -mt-1 max-w-7xl rounded-2xl border border-white/10 bg-[#1D2B3D] px-6 py-6 shadow-xl shadow-black/15 md:px-8">

          <div className="flex flex-col gap-5 lg:flex-row lg:items-center lg:justify-between">

            {/* TEXTO */}
            <div>
              <p className="text-xs font-semibold tracking-[0.14em] text-[#D6AE98] uppercase">
                Comece a sua descoberta
              </p>

              <h2 className="mt-1 text-lg font-bold text-white">
                O que procura para o seu próximo capítulo?
              </h2>
            </div>

            {/* PESQUISA */}
            <form
              onSubmit={handleSearch}
              role="search"
              className="flex w-full flex-col gap-2 sm:flex-row lg:max-w-xl"
            >
              <input
                type="search"
                name="search"
                aria-label="Pesquisar imóveis"
                placeholder="Localização, tipologia ou palavra-chave..."
                value={searchQuery}
                onChange={(event) =>
                  setSearchQuery(event.target.value)
                }
                className="
                  min-w-0 flex-1 rounded-lg
                  border border-white/15
                  bg-white/10 px-4 py-3
                  text-sm text-white
                  placeholder:text-white/45
                  outline-none transition-colors
                  focus:border-accent
                  focus:ring-2 focus:ring-accent/20
                "
              />

              <button
                type="submit"
                className="
                  shrink-0 rounded-lg
                  bg-accent px-6 py-3
                  text-sm font-semibold
                  text-white transition-colors
                  hover:bg-[#8F6755]
                "
              >
                Pesquisar
              </button>
            </form>
          </div>
        </div>
      </section>

      {/* =====================================
          3. DESCOBRIR EXPERIÊNCIAS
         ===================================== */}

      <div className="space-y-14 pt-16 pb-20 md:space-y-20 md:pt-20">

        <CollectionRow
          eyebrow="ESCOLHIDO PARA A SUA JORNADA"
          title="A sua próxima descoberta"
          description="Explore diferentes caminhos para encontrar, avaliar e compreender o mercado imobiliário."
          items={DISCOVER_COLLECTION}
        />

        {/* ===================================
            DESTAQUE EDITORIAL
           =================================== */}

        <section className="px-6 md:px-12">

          <div
            className="
              relative mx-auto max-w-7xl
              overflow-hidden rounded-2xl
              border border-white/10
              bg-[#1D2B3D]
            "
          >
            <div className="grid items-center gap-8 lg:grid-cols-2">

              {/* CONTEÚDO */}
              <div className="relative z-10 p-8 sm:p-12 lg:p-16">

                <p className="mb-4 text-[11px] font-bold tracking-[0.2em] text-[#D6AE98] uppercase">
                  MAIS DO QUE IMÓVEIS
                </p>

                <h2 className="max-w-lg text-3xl leading-tight font-black text-white md:text-4xl">
                  Não é apenas sobre encontrar uma casa.
                </h2>

                <p className="mt-5 max-w-lg text-sm leading-7 text-white/65 md:text-base">
                  É sobre perceber o que procura,
                  conhecer as suas prioridades e
                  descobrir as possibilidades.
                  Uma experiência com tecnologia,
                  informação e acompanhamento humano.
                </p>

                <Link
                  to="/sobre"
                  className="
                    mt-7 inline-flex items-center
                    gap-3 text-sm font-semibold
                    text-[#D6AE98]
                    transition-colors
                    hover:text-white
                  "
                >
                  Descubra a abordagem
                  <ArrowIcon />
                </Link>
              </div>

              {/* IMAGEM */}
              <div className="relative min-h-[280px] self-stretch lg:min-h-[420px]">

                <img
                  src="https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1200&q=85"
                  alt="Interior de arquitetura contemporânea"
                  loading="lazy"
                  className="absolute inset-0 h-full w-full object-cover"
                />

                <div className="absolute inset-0 bg-linear-to-r from-[#1D2B3D]/60 to-transparent lg:from-[#1D2B3D]/30" />
              </div>
            </div>
          </div>
        </section>

        {/* ===================================
            CONTEÚDOS E HISTÓRIAS
           =================================== */}

        <CollectionRow
          eyebrow="PARA EXPLORAR A SEGUIR"
          title="Mais para descobrir"
          description="Conteúdos, inspiração e informação para apoiar cada etapa da sua decisão."
          items={EDITORIAL_COLLECTION}
        />

        {/* ===================================
            CHAMADA FINAL
           =================================== */}

        <section className="px-6 md:px-12">

          <div className="mx-auto max-w-4xl border-t border-white/10 pt-14 text-center">

            <p className="mb-3 text-[11px] font-bold tracking-[0.2em] text-[#D6AE98] uppercase">
              PEDRO FERNANDES REAL ESTATE
            </p>

            <h2 className="text-3xl font-black tracking-tight text-white md:text-4xl">
              A próxima história pode ser a sua.
            </h2>

            <p className="mx-auto mt-4 max-w-xl text-sm leading-relaxed text-white/60 md:text-base">
              O primeiro passo não tem de ser complicado.
              Explore os imóveis ou conheça as ferramentas
              que preparámos para o ajudar a decidir.
            </p>

            <div className="mt-8 flex flex-wrap justify-center gap-3">

              <Link
                to="/imoveis"
                className="
                  inline-flex items-center gap-3
                  rounded-lg bg-accent px-6 py-3
                  text-sm font-semibold text-white
                  transition-colors hover:bg-[#8F6755]
                "
              >
                Começar a explorar
                <ArrowIcon />
              </Link>

              <Link
                to="/sobre"
                className="
                  rounded-lg border border-white/25
                  px-6 py-3 text-sm font-semibold
                  text-white transition-colors
                  hover:bg-white/10
                "
              >
                Conhecer Pedro Fernandes
              </Link>
            </div>
          </div>
        </section>
      </div>
    </div>
  );
}