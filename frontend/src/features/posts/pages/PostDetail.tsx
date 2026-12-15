import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import ReactMarkdown from "react-markdown";

import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

/**
 * Representa o artigo devolvido pela API.
 *
 * A estrutura definitiva deverá ser
 * confirmada com o DTO do Backend.
 */
interface PostDetailData {
  postId: number;
  slug: string;
  title: string;
  content: string;
  summary?: string | null;
  imageUrl?: string | null;
  createdAt?: string | null;
  updatedAt?: string | null;
  viewCount?: number | null;
  isPublished: boolean;
}

// ==========================================
// CONSTANTES
// ==========================================

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=1200&q=85";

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
 * Valida os campos essenciais
 * do artigo recebido da API.
 */
function isPostDetail(
  value: unknown
): value is PostDetailData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.postId === "number" &&
    typeof value.slug === "string" &&
    typeof value.title === "string" &&
    typeof value.content === "string" &&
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
      value.updatedAt == null ||
      typeof value.updatedAt === "string"
    ) &&
    (
      value.viewCount == null ||
      typeof value.viewCount === "number"
    )
  );
}

/**
 * Formata a data de publicação.
 */
function formatDate(
  value?: string | null
): string {
  if (!value) {
    return "";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleDateString("pt-PT", {
    day: "2-digit",
    month: "long",
    year: "numeric",
  });
}

// ==========================================
// COMPONENTE POST DETAIL
// ==========================================

/**
 * Página pública de detalhe de um artigo.
 *
 * Responsabilidades:
 * - Obter o slug através da rota.
 * - Consultar a API.
 * - Apresentar apenas artigos publicados.
 * - Renderizar o conteúdo Markdown.
 * - Tratar carregamento e erros.
 *
 * Identidade visual:
 * Pedro Fernandes Real Estate.
 */
export default function PostDetail() {
  // ========================================
  // PARÂMETROS DA ROTA
  // ========================================

  const { slug } = useParams<{
    slug: string;
  }>();

  // ========================================
  // ESTADOS
  // ========================================

  const [post, setPost] =
    useState<PostDetailData | null>(null);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  // ========================================
  // CARREGAR ARTIGO
  // ========================================

  useEffect(() => {
    if (!slug) {
      return;
    }

    const controller = new AbortController();

    const fetchPost = async (): Promise<void> => {
      setLoading(true);
      setError("");
      setPost(null);

      try {
        /**
         * IMPORTANTE:
         *
         * Confirmar esta rota no PostsController:
         *
         * GET /posts/slug/{slug}
         */
        const response = await fetch(
          `${API_BASE}/posts/slug/${encodeURIComponent(slug)}`,
          {
            signal: controller.signal,
          }
        );

        if (response.status === 404) {
          throw new Error(
            "O artigo que procura não foi encontrado."
          );
        }

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar o artigo."
          );
        }

        const data: unknown =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        if (!isPostDetail(data)) {
          throw new Error(
            "A API devolveu dados inválidos para este artigo."
          );
        }

        if (!data.isPublished) {
          throw new Error(
            "Este artigo não está disponível."
          );
        }

        setPost(data);
      } catch (err: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar artigo:",
          err
        );

        setError(
          err instanceof Error
            ? err.message
            : "Ocorreu um erro ao carregar o artigo."
        );
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchPost();

    return () => {
      controller.abort();
    };
  }, [slug]);

  // ========================================
  // SLUG INDISPONÍVEL
  // ========================================

  if (!slug) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-6 bg-background px-6 text-center text-primary">

        {/* ÍCONE */}
        <div className="flex h-16 w-16 items-center justify-center rounded-2xl border border-accent/20 bg-accent/10 text-accent">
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

        <h1 className="text-2xl font-bold text-primary">
          Artigo não encontrado
        </h1>

        <Link
          to="/mercado"
          className="text-sm font-semibold text-accent transition-colors duration-300 hover:text-primary"
        >
          ← Voltar aos artigos
        </Link>
      </div>
    );
  }

  // ========================================
  // CARREGAMENTO
  // ========================================

  if (loading) {
    return (
      <div
        role="status"
        aria-label="A carregar artigo"
        className="min-h-screen bg-background px-6 pt-28 pb-20 text-primary"
      >
        <div className="mx-auto max-w-4xl animate-pulse space-y-6">

          {/* CATEGORIA */}
          <div className="h-5 w-32 rounded bg-accent/15" />

          {/* TÍTULO */}
          <div className="h-12 w-3/4 rounded bg-surface" />

          {/* RESUMO */}
          <div className="h-5 w-1/2 rounded bg-surface/70" />

          {/* IMAGEM */}
          <div className="aspect-video rounded-2xl bg-surface/60" />

          {/* TEXTO */}
          <div className="space-y-3">
            <div className="h-4 rounded bg-surface" />
            <div className="h-4 rounded bg-surface" />
            <div className="h-4 w-4/5 rounded bg-surface" />
          </div>
        </div>
      </div>
    );
  }

  // ========================================
  // ERRO OU ARTIGO INDISPONÍVEL
  // ========================================

  if (error || !post) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-6 bg-background px-6 text-center text-primary">

        {/* ÍCONE */}
        <div className="flex h-16 w-16 items-center justify-center rounded-2xl border border-accent/20 bg-accent/10 text-accent">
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
        <h1 className="max-w-lg text-2xl font-black text-primary">
          Não foi possível apresentar o artigo
        </h1>

        {/* MENSAGEM */}
        <p
          role="alert"
          className="max-w-md text-sm leading-relaxed text-primary/60"
        >
          {error || "Artigo indisponível."}
        </p>

        {/* VOLTAR */}
        <Link
          to="/mercado"
          className="rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md"
        >
          Voltar aos artigos
        </Link>
      </div>
    );
  }

  // ========================================
  // DADOS DE APRESENTAÇÃO
  // ========================================

  const publishedDate =
    formatDate(post.createdAt);

  // ========================================
  // RENDERIZAÇÃO DO ARTIGO
  // ========================================

  return (
    <div className="min-h-screen bg-background px-6 pt-28 pb-24 text-primary md:px-12">

      <article className="mx-auto max-w-4xl">

        {/* ===================================
            VOLTAR À LISTA
           =================================== */}

        <Link
          to="/mercado"
          className="mb-10 inline-flex items-center gap-2 text-sm font-medium text-primary/55 transition-colors duration-300 hover:text-accent"
        >
          <span aria-hidden="true">←</span>
          Voltar ao Mercado em Foco
        </Link>

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <header className="mb-10 space-y-5">

          {/* CATEGORIA */}
          <div className="inline-flex items-center gap-2 rounded-full border border-accent/25 bg-accent/10 px-4 py-1.5 text-xs font-bold tracking-widest text-accent uppercase">
            <span aria-hidden="true">✦</span>
            Mercado em Foco
          </div>

          {/* TÍTULO */}
          <h1 className="text-3xl leading-tight font-black tracking-tight text-primary md:text-5xl">
            {post.title}
          </h1>

          {/* RESUMO */}
          {post.summary && (
            <p className="max-w-3xl text-base leading-relaxed text-primary/65 md:text-lg">
              {post.summary}
            </p>
          )}

          {/* METADADOS */}
          <div className="flex flex-wrap items-center gap-5 border-b border-primary/10 pb-6 text-xs text-primary/55">

            {/* DATA DE PUBLICAÇÃO */}
            {publishedDate && (
              <span className="inline-flex items-center gap-2">
                <svg
                  className="h-4 w-4 text-accent"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <rect
                    x="3"
                    y="5"
                    width="18"
                    height="16"
                    rx="2"
                  />
                  <path d="M16 3v4M8 3v4M3 10h18" />
                </svg>

                <time
                  dateTime={
                    post.createdAt ?? undefined
                  }
                >
                  {publishedDate}
                </time>
              </span>
            )}

            {/* NÚMERO DE VISUALIZAÇÕES */}
            {post.viewCount != null && (
              <span className="inline-flex items-center gap-2">
                <svg
                  className="h-4 w-4 text-accent"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="1.5"
                    d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z"
                  />
                  <circle
                    cx="12"
                    cy="12"
                    r="3"
                    strokeWidth="1.5"
                  />
                </svg>

                {post.viewCount}{" "}
                {post.viewCount === 1
                  ? "visualização"
                  : "visualizações"}
              </span>
            )}
          </div>
        </header>

        {/* ===================================
            IMAGEM PRINCIPAL
           =================================== */}

        <div className="mb-12 aspect-video overflow-hidden rounded-2xl border border-primary/10 bg-surface/40 shadow-lg shadow-primary/5">
          <img
            src={post.imageUrl || FALLBACK_IMAGE}
            alt={post.title}
            className="h-full w-full object-cover"
          />
        </div>

        {/* ===================================
            CONTEÚDO DO ARTIGO
           =================================== */}

        <div className="rounded-2xl border border-primary/10 bg-surface/20 p-6 shadow-sm md:p-10">

          <div className="space-y-5 text-sm leading-8 text-primary/75 md:text-base">

            <ReactMarkdown
              components={{

                // TÍTULO DE NÍVEL 1
                h1: ({ children }) => (
                  <h2 className="mt-8 mb-4 text-3xl font-bold tracking-tight text-primary">
                    {children}
                  </h2>
                ),

                // TÍTULO DE NÍVEL 2
                h2: ({ children }) => (
                  <h2 className="mt-8 mb-4 text-2xl font-bold text-primary">
                    {children}
                  </h2>
                ),

                // TÍTULO DE NÍVEL 3
                h3: ({ children }) => (
                  <h3 className="mt-6 mb-3 text-xl font-semibold text-primary">
                    {children}
                  </h3>
                ),

                // PARÁGRAFOS
                p: ({ children }) => (
                  <p className="mb-5 leading-8 text-primary/75">
                    {children}
                  </p>
                ),

                // LISTAS NÃO ORDENADAS
                ul: ({ children }) => (
                  <ul className="mb-5 list-disc space-y-2 pl-6 text-primary/75 marker:text-accent">
                    {children}
                  </ul>
                ),

                // LISTAS ORDENADAS
                ol: ({ children }) => (
                  <ol className="mb-5 list-decimal space-y-2 pl-6 text-primary/75 marker:font-semibold marker:text-accent">
                    {children}
                  </ol>
                ),

                // CITAÇÕES
                blockquote: ({ children }) => (
                  <blockquote className="my-6 rounded-r-xl border-l-4 border-accent bg-accent/10 px-5 py-4 italic text-primary/80">
                    {children}
                  </blockquote>
                ),

                // LINKS
                a: ({ children, href }) => (
                  <a
                    href={href}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="font-semibold text-accent underline decoration-accent/40 underline-offset-4 transition-colors duration-300 hover:text-primary"
                  >
                    {children}
                  </a>
                ),

                // TEXTO EM DESTAQUE
                strong: ({ children }) => (
                  <strong className="font-bold text-primary">
                    {children}
                  </strong>
                ),

                // IMAGENS NO CONTEÚDO
                img: ({ src, alt }) => (
                  <img
                    src={src}
                    alt={alt ?? ""}
                    loading="lazy"
                    className="my-6 h-auto max-w-full rounded-xl border border-primary/10 shadow-sm"
                  />
                ),
              }}
            >
              {post.content}
            </ReactMarkdown>
          </div>
        </div>

        {/* ===================================
            NAVEGAÇÃO INFERIOR
           =================================== */}

        <footer className="mt-10 border-t border-primary/10 pt-8">

          <div className="flex flex-col items-start justify-between gap-6 sm:flex-row sm:items-center">

            {/* MENSAGEM */}
            <div>
              <p className="mb-1 font-semibold text-primary">
                Quer continuar a explorar?
              </p>

              <p className="text-sm leading-relaxed text-primary/55">
                Descubra mais artigos e conselhos
                sobre o mercado imobiliário.
              </p>
            </div>

            {/* VER MAIS ARTIGOS */}
            <Link
              to="/mercado"
              className="inline-flex shrink-0 items-center gap-2 rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md"
            >
              Ver mais artigos
              <span aria-hidden="true">→</span>
            </Link>
          </div>
        </footer>
      </article>
    </div>
  );
}