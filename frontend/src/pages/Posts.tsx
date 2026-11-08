
import { useEffect, useState } from "react";
import type { FormEvent } from "react";

import { Link } from "react-router-dom";

import { API_BASE_URL as API_BASE } from "../config/api";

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

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=600&q=80";

const DEFAULT_POST_COUNT = 12;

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
 * português.
 */
function formatPostDate(
  value?: string | null
): string {
  if (!value) {
    return "";
  }

  const date = new Date(value);

  if (
    Number.isNaN(date.getTime())
  ) {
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

/**
 * Página pública de notícias
 * e artigos imobiliários.
 *
 * Permite:
 * - Consultar artigos publicados.
 * - Pesquisar por termo.
 * - Aceder ao detalhe de cada artigo.
 */
export default function Posts() {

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

  useEffect(() => {
    const controller =
      new AbortController();

    const fetchPosts = async (): Promise<void> => {
      setLoading(true);
      setError("");

      try {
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

        if (
          controller.signal.aborted
        ) {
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
        if (
          controller.signal.aborted
        ) {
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
        if (
          !controller.signal.aborted
        ) {
          setLoading(false);
        }
      }
    };

    void fetchPosts();

    return () => {
      controller.abort();
    };
  }, [appliedSearch]);

  const handleSearch = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    const normalizedTerm =
      searchTerm.trim();

    setAppliedSearch(normalizedTerm);
  };

  return (
    <div className="min-h-screen bg-slate-950 px-6 pt-28 pb-20 text-white md:px-12">

      <div className="mx-auto max-w-6xl">

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <div className="mb-10 space-y-3 text-center">
          <span className="block text-xs font-bold tracking-widest text-orange-500 uppercase">
            Mercado em Foco
          </span>

          <h1 className="text-3xl font-black md:text-4xl">
            Notícias e conselhos imobiliários
          </h1>
        </div>

        {/* ===================================
            PESQUISA
           =================================== */}

        <form
          onSubmit={handleSearch}
          role="search"
          className="mx-auto mb-12 flex max-w-md gap-2"
        >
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
            className="min-w-0 flex-1 rounded-xl border border-white/10 bg-slate-900 px-4 py-2.5 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
          />

          <button
            type="submit"
            disabled={loading}
            className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
          >
            {loading
              ? "A procurar..."
              : "Procurar"}
          </button>
        </form>

        {/* ===================================
            ERRO
           =================================== */}

        {error && (
          <p
            role="alert"
            className="mb-6 text-center text-sm text-red-400"
          >
            {error}
          </p>
        )}

        {/* ===================================
            CARREGAMENTO
           =================================== */}

        {loading ? (
          <div
            role="status"
            aria-label="A carregar artigos"
            className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3"
          >
            {[1, 2, 3].map(
              (item) => (
                <div
                  key={item}
                  className="h-64 animate-pulse rounded-2xl bg-white/5"
                />
              )
            )}
          </div>
        ) : error ? null : posts.length === 0 ? (

          /* ================================
              SEM RESULTADOS
             ================================ */

          <p className="text-center text-sm text-slate-500">
            {appliedSearch
              ? `Não foram encontrados artigos para "${appliedSearch}".`
              : "Ainda não há artigos publicados."}
          </p>

        ) : (

          /* ================================
              LISTA DE ARTIGOS
             ================================ */

          <div className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">

            {posts.map((post) => (
              <Link
                key={post.postId}
                to={`/mercado/${post.slug}`}
                className="group overflow-hidden rounded-2xl border border-white/10 bg-slate-900 transition-all hover:border-orange-500/30"
              >
                {/* IMAGEM */}
                <div className="aspect-video overflow-hidden bg-slate-800">
                  <img
                    src={
                      post.imageUrl ||
                      FALLBACK_IMAGE
                    }
                    alt={post.title}
                    loading="lazy"
                    className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
                  />
                </div>

                {/* INFORMAÇÃO */}
                <div className="p-5">

                  {/* TÍTULO */}
                  <h2 className="mb-2 line-clamp-2 text-lg font-bold text-white">
                    {post.title}
                  </h2>

                  {/* RESUMO */}
                  <p className="line-clamp-3 text-sm text-slate-400">
                    {post.summary ?? ""}
                  </p>

                  {/* METADADOS */}
                  <p className="mt-3 text-xs text-slate-500">

                    {formatPostDate(
                      post.createdAt
                    )}

                    {" · "}

                    {post.viewCount ?? 0}{" "}
                    {post.viewCount === 1
                      ? "vista"
                      : "vistas"}
                  </p>
                </div>
              </Link>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}