
import { useState } from "react";
import type { FormEvent } from "react";

import { Link, useNavigate } from "react-router-dom";

interface MarketArticle {
  category: string;
  title: string;
  description: string;
}

const CONSULTANT_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=800&q=80";

/**
 * Conteúdo editorial demonstrativo.
 *
 * Posteriormente, estes artigos poderão
 * ser carregados através da API de posts.
 */
const MARKET_ARTICLES: MarketArticle[] = [
  {
    category: "Dicas",
    title: "3 pormenores que valorizam a sua casa",
    description:
      "Pequenas reparações e organização podem contribuir para tornar o seu imóvel mais apelativo.",
  },
  {
    category: "Mercado",
    title: "Tendências de 2026: Comprar ou esperar?",
    description:
      "Temas a acompanhar: taxas de juro, acesso ao crédito e evolução da oferta imobiliária.",
  },
];

/**
 * Página inicial da plataforma.
 *
 * Inclui:
 * - Hero com pesquisa de imóveis.
 * - Apresentação do consultor.
 * - Acesso ao questionário DISC.
 * - Destaques editoriais.
 */
export default function Home() {
  const navigate = useNavigate();

  const [searchQuery, setSearchQuery] =
    useState<string>("");

  /**
   * Encaminha o utilizador para a
   * página de imóveis, incluindo
   * a pesquisa na query string.
   *
   * A página Properties deverá ler
   * o parâmetro "search".
   */
  const handleSearch = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    const normalizedQuery =
      searchQuery.trim();

    if (!normalizedQuery) {
      void navigate("/imoveis");
      return;
    }

    const params = new URLSearchParams({
      search: normalizedQuery,
    });

    void navigate(
      `/imoveis?${params.toString()}`
    );
  };

  return (
    <div className="min-h-screen bg-slate-50 font-sans text-slate-800 antialiased">

      {/* =====================================
          1. HERO SECTION
         ===================================== */}

      <section className="relative overflow-hidden bg-slate-950 px-6 py-24 text-white md:py-32">

        {/* EFEITOS VISUAIS */}
        <div className="pointer-events-none absolute top-0 right-0 h-96 w-96 rounded-full bg-orange-500/10 blur-3xl" />

        <div className="pointer-events-none absolute bottom-0 left-0 h-96 w-96 rounded-full bg-blue-600/10 blur-3xl" />

        <div className="relative z-10 mx-auto max-w-5xl text-center">

          {/* IDENTIFICAÇÃO */}
          <span className="rounded-full bg-orange-500/10 px-3 py-1 text-sm font-semibold tracking-widest text-orange-500 uppercase">
            Serviço Imobiliário Personalizado
          </span>

          {/* TÍTULO */}
          <h1 className="mt-4 mb-6 text-4xl leading-tight font-extrabold tracking-tight md:text-6xl">
            Onde as grandes histórias
            <br />

            <span className="bg-linear-to-r from-orange-400 to-orange-600 bg-clip-text text-transparent">
              ganham um novo lar.
            </span>
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mx-auto mb-10 max-w-2xl text-base text-slate-400 md:text-xl">
            Encontre o imóvel ideal com o
            acompanhamento de um consultor
            focado em transformar os seus
            objetivos em realidade.
          </p>

          {/* =================================
              PESQUISA DE IMÓVEIS
             ================================= */}

          <form
            onSubmit={handleSearch}
            role="search"
            className="mx-auto flex max-w-3xl flex-col gap-2 rounded-2xl border border-slate-200 bg-white p-2 text-slate-900 shadow-2xl md:flex-row"
          >
            <div className="flex flex-1 items-center px-3">

              {/* ÍCONE */}
              <svg
                className="mr-2 h-5 w-5 shrink-0 text-slate-400"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                />
              </svg>

              {/* INPUT */}
              <input
                type="search"
                name="search"
                aria-label="Pesquisar imóveis"
                placeholder="Ex: Apartamento T2 em Lisboa..."
                value={searchQuery}
                onChange={(event) =>
                  setSearchQuery(
                    event.target.value
                  )
                }
                className="w-full bg-transparent py-3 text-slate-700 focus:outline-none"
              />
            </div>

            {/* SUBMETER */}
            <button
              type="submit"
              className="rounded-xl bg-orange-500 px-8 py-3.5 font-medium text-white shadow-lg shadow-orange-500/20 transition-all hover:bg-orange-600 active:scale-95"
            >
              Descobrir Imóveis
            </button>
          </form>
        </div>
      </section>

      {/* =====================================
          2. SECÇÃO DO CONSULTOR
         ===================================== */}

      <section className="mx-auto max-w-6xl px-6 py-20">

        <div className="grid grid-cols-1 items-center gap-12 lg:grid-cols-12">

          {/* APRESENTAÇÃO */}
          <div className="space-y-6 lg:col-span-5">

            <div className="h-1 w-12 rounded bg-orange-500" />

            <h2 className="text-3xl font-bold tracking-tight text-slate-900 md:text-4xl">
              Olá, sou o Frederico.
              <br />
              O seu parceiro nesta viagem.
            </h2>

            <p className="leading-relaxed text-slate-600">
              Com uma visão moderna e
              apoiado nas melhores ferramentas
              tecnológicas do mercado,
              foco-me em descomplicar o
              processo de compra e venda
              de casa.
            </p>

            {/* LINK SOBRE MIM */}
            <div className="pt-4">
              <Link
                to="/sobre"
                className="inline-flex items-center font-semibold text-orange-500 transition-colors hover:text-orange-600"
              >
                Saber mais sobre o meu percurso

                <svg
                  className="ml-2 h-5 w-5"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="2"
                    d="M14 5l7 7m0 0l-7 7m7-7H3"
                  />
                </svg>
              </Link>
            </div>
          </div>

          {/* =================================
              IMAGEM DO CONSULTOR
             ================================= */}

          <div className="lg:col-span-7">
            <div className="group relative aspect-video overflow-hidden rounded-2xl border border-slate-200 bg-slate-900 shadow-2xl">

              <img
                src={CONSULTANT_IMAGE}
                alt="Imagem ilustrativa da atividade imobiliária"
                loading="lazy"
                className="h-full w-full object-cover opacity-80 transition-transform duration-500 group-hover:scale-105"
              />

              {/* CONTEÚDO VISUAL */}
              <div className="pointer-events-none absolute inset-0 bg-linear-to-t from-slate-950/30 to-transparent" />
            </div>
          </div>
        </div>
      </section>

      {/* =====================================
          3. QUESTIONÁRIO DISC
         ===================================== */}

      <section className="bg-slate-900 px-6 py-20 text-center text-white">
        <div className="mx-auto max-w-3xl">

          <span className="mb-4 block text-xs font-bold tracking-widest text-orange-500 uppercase">
            Ferramenta Exclusiva
          </span>

          <h2 className="mb-6 text-3xl font-bold md:text-4xl">
            Como toma as suas decisões?
          </h2>

          <p className="mb-10 text-lg text-slate-400">
            Saber como prefere comunicar
            e decidir pode ajudar a tornar
            o processo imobiliário mais
            personalizado. Descubra o
            seu perfil DISC e entenda como
            posso ajudá-lo melhor.
          </p>

          {/* LINK PARA O QUIZ */}
          <Link
            to="/discquiz"
            className="inline-flex items-center rounded-xl bg-orange-500 px-8 py-4 font-bold text-white shadow-lg shadow-orange-500/20 transition-all hover:bg-orange-600 active:scale-95"
          >
            Fazer Teste DISC Gratuito

            <svg
              className="ml-2 h-5 w-5"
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
        </div>
      </section>

      {/* =====================================
          4. MERCADO EM FOCO
         ===================================== */}

      <section className="bg-slate-100 px-6 py-16">

        <div className="mx-auto max-w-6xl">

          {/* CABEÇALHO */}
          <div className="mb-10 flex flex-col items-end justify-between gap-4 md:flex-row">

            <div className="w-full md:w-auto">
              <h2 className="text-3xl font-bold text-slate-900">
                Mercado em Foco
              </h2>

              <p className="mt-1 text-sm text-slate-500">
                Notas e conselhos sobre
                o mercado imobiliário.
              </p>
            </div>

            {/* VER ARTIGOS */}
            <Link
              to="/mercado"
              className="rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 transition-colors hover:bg-slate-50"
            >
              Ver todas as notícias
            </Link>
          </div>

          {/* =================================
              ARTIGOS EM DESTAQUE
             ================================= */}

          <div className="grid grid-cols-1 gap-6 md:grid-cols-2">

            {MARKET_ARTICLES.map(
              (article) => (
                <article
                  key={article.title}
                  className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm transition-shadow hover:shadow-md"
                >
                  <span className="text-xs font-bold text-orange-500 uppercase">
                    {article.category}
                  </span>

                  <h3 className="mt-2 mb-3 text-lg font-bold text-slate-900">
                    {article.title}
                  </h3>

                  <p className="text-sm text-slate-600">
                    {article.description}
                  </p>
                </article>
              )
            )}
          </div>

          <p className="mt-4 text-xs text-slate-500">
            Artigos demonstrativos.
            Os conteúdos publicados
            serão integrados posteriormente
            com a API.
          </p>
        </div>
      </section>
    </div>
  );
}