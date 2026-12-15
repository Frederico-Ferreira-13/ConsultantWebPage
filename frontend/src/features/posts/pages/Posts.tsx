import { useEffect, useState } from "react";
import type { FormEvent } from "react";

import { Link } from "react-router-dom";

import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

/**
 * Representa um artigo devolvido
 * pela API de posts.
 */
interface Post {
  postId: number;
  slug: string;
  title: string;
  summary?: string | null;
  imageUrl?: string | null;
  createdAt?: string | null;
  viewCount?: number | null;
  isPublished: boolean;
}

// ==========================================
// CONSTANTES
// ==========================================

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=600&q=80";

const DEFAULT_POST_COUNT = 12;

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Confirma que um valor é um objeto.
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
 * Valida os campos necessários
 * para apresentar um artigo.
 *
 * Não substitui a validação do Backend.
 */
function isPost(
  value: unknown
): value is Post {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.postId === "number" &&
    typeof value.slug === "string" &&
    typeof value.title === "string" &&
    typeof value.isPublished === "boolean" &&
    (
      value.summary == null ||
      typeof value.summary === "string"
    ) &&
    (
      value.imageUrl == null ||
      typeof value.imageUrl === "string"
    ) &&
    (
      value.createdAt == null ||
      typeof value.createdAt === "string"
    ) &&
    (
      value.viewCount == null ||
      typeof value.viewCount === "number"
    )
  );
}

/**
 * Apresenta uma data no formato
 * português de Portugal.
 */
function formatPostDate(
  value?: string | null
): string {
  if (!value) {
    return "";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleDateString(
    "pt-PT",
    {
      day: "2-digit",
      month: "long",
      year: "numeric",
    }
  );
}

// ==========================================
// PÁGINA POSTS
// ==========================================

/**
 * Página pública de notícias
 * e artigos imobiliários.
 *
 * Permite:
 * - Consultar artigos publicados.
 * - Pesquisar por termo.
 * - Aceder ao detalhe de cada artigo.
 *
 * Identidade visual:
 * Pedro Fernandes Real Estate.
 */
export default function Posts() {

  // ========================================
  // ESTADOS
  // ========================================

  const [posts, setPosts] =
    useState<Post[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [searchTerm, setSearchTerm] =
    useState<string>("");

  /**
   * Termo efetivamente submetido.
   *
   * Separar searchTerm de appliedSearch
   * evita fazer um pedido à API por cada
   * carácter introduzido.
   */
  const [appliedSearch, setAppliedSearch] =
    useState<string>("");

  // ========================================
  // CARREGAR ARTIGOS
  // ========================================

  useEffect(() => {
    const controller =
      new AbortController();

    const fetchPosts = async (): Promise<void> => {
      setLoading(true);
      setError("");

      try {
        /**
         * Mantemos os endpoints atuais.
         *
         * Sem pesquisa:
         * GET /posts/latest?count=12
         *
         * Com pesquisa:
         * GET /posts/search?term=...
         */
        const url = appliedSearch
          ? `${API_BASE}/posts/search?term=${encodeURIComponent(
              appliedSearch
            )}`
          : `${API_BASE}/posts/latest?count=${DEFAULT_POST_COUNT}`;

        const response = await fetch(
          url,
          {
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os artigos."
          );
        }

        const data: unknown =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API devolveu um formato de artigos inválido."
          );
        }

        const publishedPosts =
          data
            .filter(isPost)
            .filter(
              (post) =>
                post.isPublished
            );

        setPosts(publishedPosts);
      } catch (error: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar artigos:",
          error
        );

        setError(
          error instanceof Error
            ? error.message
            : "Não foi possível carregar os artigos."
        );

        setPosts([]);
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchPosts();

    return () => {
      controller.abort();
    };
  }, [appliedSearch]);

  // ========================================
  // PESQUISA
  // ========================================

  const handleSearch = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    const normalizedTerm =
      searchTerm.trim();

    setAppliedSearch(normalizedTerm);
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen bg-background px-6 pt-28 pb-24 text-primary md:px-12">

      <div className="mx-auto max-w-6xl">

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <header className="mb-12 space-y-5 text-center">

          {/* IDENTIFICAÇÃO */}
          <div className="inline-flex items-center gap-2 rounded-full border border-accent/25 bg-accent/10 px-4 py-1.5">

            <span
              className="text-accent"
              aria-hidden="true"
            >
              ✦
            </span>

            <span className="text-xs font-bold tracking-widest text-accent uppercase">
              Mercado em Foco
            </span>
          </div>

          {/* TÍTULO */}
          <h1 className="text-3xl font-black tracking-tight text-primary md:text-4xl">
            Notícias e conselhos imobiliários
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mx-auto max-w-2xl text-sm leading-relaxed text-primary/60 md:text-base">
            Descubra tendências, análises de mercado
            e informações úteis para tomar decisões
            mais informadas sobre o setor imobiliário.
          </p>

          {/* SEPARADOR DECORATIVO */}
          <div className="mx-auto h-1 w-14 rounded-full bg-accent" />
        </header>

        {/* ===================================
            PESQUISA DE ARTIGOS
           =================================== */}

        <form
          onSubmit={handleSearch}
          role="search"
          className="mx-auto mb-12 flex max-w-xl flex-col gap-3 sm:flex-row"
        >

          {/* CAMPO DE PESQUISA */}
          <div className="relative min-w-0 flex-1">

            {/* ÍCONE */}
            <svg
              className="pointer-events-none absolute top-1/2 left-4 h-5 w-5 -translate-y-1/2 text-primary/40"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <circle
                cx="11"
                cy="11"
                r="7"
                strokeWidth="1.5"
              />

              <path
                d="m20 20-4-4"
                strokeWidth="1.5"
                strokeLinecap="round"
              />
            </svg>

            {/* INPUT */}
            <input
              type="search"
              name="search"
              aria-label="Pesquisar artigos"
              placeholder="Pesquisar artigos..."
              value={searchTerm}
              onChange={(event) =>
                setSearchTerm(
                  event.target.value
                )
              }
              className="w-full rounded-xl border border-primary/15 bg-surface/25 py-3 pr-4 pl-12 text-sm text-primary placeholder:text-primary/40 shadow-sm transition-all duration-300 focus:border-accent focus:bg-background focus:ring-2 focus:ring-accent/10 focus:outline-none"
            />
          </div>

          {/* BOTÃO DE PESQUISA */}
          <button
            type="submit"
            disabled={loading}
            className="inline-flex items-center justify-center gap-2 rounded-xl bg-accent px-7 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md disabled:cursor-not-allowed disabled:opacity-50"
          >
            {loading
              ? "A procurar..."
              : "Procurar"}
          </button>
        </form>

        {/* ===================================
            INFORMAÇÃO SOBRE A PESQUISA
           =================================== */}

        {!loading && !error && appliedSearch && (
          <div className="mb-8 flex flex-wrap items-center justify-between gap-3 rounded-xl border border-primary/10 bg-surface/25 px-5 py-4">

            {/* PESQUISA ATIVA */}
            <p className="text-sm text-primary/65">
              Resultados da pesquisa por{" "}

              <span className="font-semibold text-primary">
                "{appliedSearch}"
              </span>
            </p>

            {/* LIMPAR PESQUISA */}
            <button
              type="button"
              onClick={() => {
                setSearchTerm("");
                setAppliedSearch("");
              }}
              className="text-xs font-semibold text-accent transition-colors duration-300 hover:text-primary"
            >
              Limpar pesquisa
            </button>
          </div>
        )}

        {/* ===================================
            MENSAGEM DE ERRO
           =================================== */}

        {error && (
          <div
            role="alert"
            className="mb-8 flex items-start gap-3 rounded-2xl border border-red-200 bg-red-50 p-5 text-sm text-red-700"
          >
            {/* ÍCONE */}
            <svg
              className="mt-0.5 h-5 w-5 shrink-0"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M12 9v4m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"
              />
            </svg>

            <p>{error}</p>
          </div>
        )}

        {/* ===================================
            CARREGAMENTO
           =================================== */}

        {loading ? (
          <div
            role="status"
            aria-label="A carregar artigos"
            className="grid grid-cols-1 gap-7 md:grid-cols-2 lg:grid-cols-3"
          >
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="animate-pulse overflow-hidden rounded-2xl border border-primary/10 bg-background shadow-sm"
              >
                {/* IMAGEM */}
                <div className="aspect-video bg-surface/65" />

                {/* CONTEÚDO */}
                <div className="space-y-4 p-6">
                  <div className="h-5 w-3/4 rounded bg-surface" />
                  <div className="h-3 w-full rounded bg-surface/80" />
                  <div className="h-3 w-2/3 rounded bg-surface/65" />
                  <div className="h-3 w-1/3 rounded bg-surface/60" />
                </div>
              </div>
            ))}
          </div>
        ) : error ? null : posts.length === 0 ? (

          /* =================================
              SEM RESULTADOS
             ================================= */

          <div className="flex flex-col items-center justify-center rounded-2xl border border-primary/10 bg-surface/25 px-6 py-16 text-center">

            {/* ÍCONE */}
            <div className="mb-5 flex h-16 w-16 items-center justify-center rounded-2xl border border-accent/25 bg-accent/10 text-accent">
              <svg
                className="h-8 w-8"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="1.5"
                  d="M8 10h8m-8 4h5M6 3h9l4 4v13a1 1 0 01-1 1H6a1 1 0 01-1-1V4a1 1 0 011-1z"
                />
              </svg>
            </div>

            {/* TÍTULO */}
            <h2 className="mb-2 text-lg font-semibold text-primary">
              {appliedSearch
                ? "Nenhum artigo encontrado"
                : "Ainda não há artigos publicados"}
            </h2>

            {/* DESCRIÇÃO */}
            <p className="max-w-md text-sm leading-relaxed text-primary/60">
              {appliedSearch
                ? `Não foram encontrados artigos para "${appliedSearch}". Experimente pesquisar por outro termo.`
                : "Os próximos artigos sobre o mercado imobiliário serão apresentados nesta página."}
            </p>

            {/* LIMPAR PESQUISA */}
            {appliedSearch && (
              <button
                type="button"
                onClick={() => {
                  setSearchTerm("");
                  setAppliedSearch("");
                }}
                className="mt-6 rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary"
              >
                Ver todos os artigos
              </button>
            )}
          </div>

        ) : (

          /* =================================
              LISTA DE ARTIGOS
             ================================= */

          <div className="grid grid-cols-1 gap-7 md:grid-cols-2 lg:grid-cols-3">

            {posts.map((post) => (
              <Link
                key={post.postId}
                to={`/mercado/${post.slug}`}
                className="group flex h-full flex-col overflow-hidden rounded-2xl border border-primary/10 bg-background shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/40 hover:shadow-lg hover:shadow-primary/10"
              >
                {/* =================================
                    IMAGEM
                   ================================= */}

                <div className="relative aspect-video overflow-hidden bg-surface/50">

                  <img
                    src={
                      post.imageUrl ||
                      FALLBACK_IMAGE
                    }
                    alt={post.title}
                    loading="lazy"
                    className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
                  />

                  {/* SOBREPOSIÇÃO */}
                  <div className="pointer-events-none absolute inset-0 bg-linear-to-t from-primary/20 to-transparent" />

                  {/* IDENTIFICAÇÃO */}
                  <span className="absolute right-3 bottom-3 rounded-lg border border-white/20 bg-primary/85 px-3 py-1.5 text-[10px] font-semibold tracking-wide text-white backdrop-blur-sm">
                    Mercado em Foco
                  </span>
                </div>

                {/* =================================
                    INFORMAÇÃO DO ARTIGO
                   ================================= */}

                <div className="flex flex-1 flex-col p-6">

                  {/* TÍTULO */}
                  <h2 className="mb-3 line-clamp-2 text-lg leading-snug font-bold text-primary transition-colors duration-300 group-hover:text-accent">
                    {post.title}
                  </h2>

                  {/* RESUMO */}
                  <p className="mb-5 line-clamp-3 flex-1 text-sm leading-relaxed text-primary/65">
                    {post.summary ?? ""}
                  </p>

                  {/* METADADOS */}
                  <div className="flex flex-wrap items-center justify-between gap-3 border-t border-primary/10 pt-4">

                    {/* DATA E VISUALIZAÇÕES */}
                    <p className="text-xs text-primary/50">
                      {formatPostDate(
                        post.createdAt
                      )}

                      {" · "}

                      {post.viewCount ?? 0}{" "}
                      {post.viewCount === 1
                        ? "vista"
                        : "vistas"}
                    </p>

                    {/* LER ARTIGO */}
                    <span className="inline-flex items-center gap-1 text-xs font-semibold text-accent transition-colors duration-300 group-hover:text-primary">
                      Ler artigo

                      <svg
                        className="h-3.5 w-3.5 transition-transform duration-300 group-hover:translate-x-1"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                        aria-hidden="true"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          strokeWidth="2"
                          d="M5 12h14m-7-7 7 7-7 7"
                        />
                      </svg>
                    </span>
                  </div>
                </div>
              </Link>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}