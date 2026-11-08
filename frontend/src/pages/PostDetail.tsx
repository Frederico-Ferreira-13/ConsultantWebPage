
import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import ReactMarkdown from "react-markdown";

import { API_BASE_URL as API_BASE } from "../config/api";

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
      <div className="flex min-h-screen flex-col items-center justify-center gap-6 bg-slate-950 px-6 text-center text-white">
        <h1 className="text-2xl font-bold">
          Artigo não encontrado
        </h1>

        <Link
          to="/mercado"
          className="text-sm font-semibold text-orange-400 hover:text-orange-300"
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
        className="min-h-screen bg-slate-950 px-6 pt-28 pb-20 text-white"
      >
        <div className="mx-auto max-w-4xl animate-pulse space-y-6">

          <div className="h-5 w-32 rounded bg-white/10" />

          <div className="h-12 w-3/4 rounded bg-white/10" />

          <div className="h-5 w-1/2 rounded bg-white/10" />

          <div className="aspect-video rounded-2xl bg-white/10" />

          <div className="space-y-3">
            <div className="h-4 rounded bg-white/10" />
            <div className="h-4 rounded bg-white/10" />
            <div className="h-4 w-4/5 rounded bg-white/10" />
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
      <div className="flex min-h-screen flex-col items-center justify-center gap-6 bg-slate-950 px-6 text-center text-white">

        <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-orange-500/10 text-3xl">
          📄
        </div>

        <h1 className="text-2xl font-black">
          Não foi possível apresentar o artigo
        </h1>

        <p
          role="alert"
          className="max-w-md text-sm text-slate-400"
        >
          {error || "Artigo indisponível."}
        </p>

        <Link
          to="/mercado"
          className="rounded-xl bg-orange-500 px-6 py-3 text-sm font-semibold text-white transition-colors hover:bg-orange-600"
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
    <div className="min-h-screen bg-slate-950 px-6 pt-28 pb-24 text-white md:px-12">

      <article className="mx-auto max-w-4xl">

        {/* ===================================
            VOLTAR À LISTA
           =================================== */}

        <Link
          to="/mercado"
          className="mb-10 inline-flex items-center gap-2 text-sm font-medium text-slate-400 transition-colors hover:text-orange-400"
        >
          <span aria-hidden="true">←</span>
          Voltar ao Mercado em Foco
        </Link>

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <header className="mb-10 space-y-5">

          <div className="inline-flex items-center gap-2 rounded-full border border-orange-500/20 bg-orange-500/10 px-3 py-1 text-xs font-bold tracking-widest text-orange-400 uppercase">
            Mercado em Foco
          </div>

          {/* TÍTULO */}
          <h1 className="text-3xl leading-tight font-black tracking-tight md:text-5xl">
            {post.title}
          </h1>

          {/* RESUMO */}
          {post.summary && (
            <p className="max-w-3xl text-base leading-relaxed text-slate-400 md:text-lg">
              {post.summary}
            </p>
          )}

          {/* METADADOS */}
          <div className="flex flex-wrap items-center gap-4 border-b border-white/10 pb-6 text-xs text-slate-500">

            {publishedDate && (
              <span className="inline-flex items-center gap-2">
                <svg
                  className="h-4 w-4"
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

                <time dateTime={post.createdAt ?? undefined}>
                  {publishedDate}
                </time>
              </span>
            )}

            {post.viewCount != null && (
              <span className="inline-flex items-center gap-2">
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

        <div className="mb-12 aspect-video overflow-hidden rounded-2xl border border-white/10 bg-slate-900 shadow-2xl">
          <img
            src={post.imageUrl || FALLBACK_IMAGE}
            alt={post.title}
            className="h-full w-full object-cover"
          />
        </div>

        {/* ===================================
            CONTEÚDO DO ARTIGO
           =================================== */}

        <div className="rounded-2xl border border-white/10 bg-slate-900/60 p-6 md:p-10">

          <div className="space-y-5 text-sm leading-8 text-slate-300 md:text-base">

            <ReactMarkdown
              components={{
                h1: ({ children }) => (
                  <h2 className="mt-8 mb-4 text-3xl font-bold text-white">
                    {children}
                  </h2>
                ),

                h2: ({ children }) => (
                  <h2 className="mt-8 mb-4 text-2xl font-bold text-white">
                    {children}
                  </h2>
                ),

                h3: ({ children }) => (
                  <h3 className="mt-6 mb-3 text-xl font-semibold text-white">
                    {children}
                  </h3>
                ),

                p: ({ children }) => (
                  <p className="mb-5 leading-8 text-slate-300">
                    {children}
                  </p>
                ),

                ul: ({ children }) => (
                  <ul className="mb-5 list-disc space-y-2 pl-6 text-slate-300">
                    {children}
                  </ul>
                ),

                ol: ({ children }) => (
                  <ol className="mb-5 list-decimal space-y-2 pl-6 text-slate-300">
                    {children}
                  </ol>
                ),

                blockquote: ({ children }) => (
                  <blockquote className="my-6 border-l-4 border-orange-500 bg-white/5 py-3 pl-5 italic text-slate-300">
                    {children}
                  </blockquote>
                ),

                a: ({ children, href }) => (
                  <a
                    href={href}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="font-medium text-orange-400 underline underline-offset-4 hover:text-orange-300"
                  >
                    {children}
                  </a>
                ),

                strong: ({ children }) => (
                  <strong className="font-bold text-white">
                    {children}
                  </strong>
                ),

                img: ({ src, alt }) => (
                  <img
                    src={src}
                    alt={alt ?? ""}
                    loading="lazy"
                    className="my-6 h-auto max-w-full rounded-xl"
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

        <footer className="mt-10 border-t border-white/10 pt-8">

          <div className="flex flex-col items-start justify-between gap-6 sm:flex-row sm:items-center">

            <div>
              <p className="mb-1 font-semibold text-white">
                Quer continuar a explorar?
              </p>

              <p className="text-sm text-slate-500">
                Descubra mais artigos e conselhos
                sobre o mercado imobiliário.
              </p>
            </div>

            <Link
              to="/mercado"
              className="shrink-0 rounded-xl bg-orange-500 px-6 py-3 text-sm font-semibold text-white transition-colors hover:bg-orange-600"
            >
              Ver mais artigos
            </Link>
          </div>
        </footer>
      </article>
    </div>
  );
}