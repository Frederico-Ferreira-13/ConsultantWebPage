
import {
  useCallback,
  useEffect,
  useState,
} from "react";

import type {
  ChangeEventHandler,
  FormEvent,
} from "react";

import ReactMarkdown from "react-markdown";
import type { Components } from "react-markdown";

import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// INTERFACES
// ==========================================

interface Post {
  postId: number;
  title: string;
  slug: string;
  summary?: string | null;
  content?: string | null;
  imageUrl?: string | null;
  isPublished: boolean;
  viewCount?: number | null;
}

interface PostForm {
  title: string;
  slug: string;
  summary: string;
  content: string;
  imageUrl: string;
  isPublished: boolean;
}

interface FieldProps {
  id: string;
  label: string;
  value: string;
  onChange: ChangeEventHandler<HTMLInputElement>;
  placeholder?: string;
  required?: boolean;
  hint?: string;
}

type FeedbackType = "success" | "error" | "";

interface FeedbackState {
  message: string;
  type: FeedbackType;
}

interface PostRequest {
  authorId: number;
  categoryId: number;
  title: string;
  slug: string;
  content: string;
  summary: string;
  imageUrl: string | null;
}

interface CreatePostRequest extends PostRequest {
  status: "Published" | "Draft";
}

interface UpdatePostRequest extends PostRequest {
  isPublished: boolean;
}

// ==========================================
// CONSTANTES
// ==========================================

// Temporário: confirmar posteriormente
// com as categorias do Backend.
const DEFAULT_CATEGORY_ID = 1;

const EMPTY_FORM: PostForm = {
  title: "",
  slug: "",
  summary: "",
  content: "",
  imageUrl: "",
  isPublished: false,
};

const EMPTY_FEEDBACK: FeedbackState = {
  message: "",
  type: "",
};

// ==========================================
// PREVIEW MARKDOWN
// ==========================================

/**
 * Personaliza a apresentação do Markdown
 * utilizando as cores oficiais da marca.
 */
const PREVIEW_COMPONENTS: Components = {
  h1: (props) => (
    <h1
      {...props}
      className="mt-6 mb-3 text-xl font-bold text-white"
    />
  ),

  h2: (props) => (
    <h2
      {...props}
      className="mt-5 mb-2 text-lg font-bold text-white"
    />
  ),

  h3: (props) => (
    <h3
      {...props}
      className="mt-4 mb-2 text-base font-bold text-white"
    />
  ),

  p: (props) => (
    <p
      {...props}
      className="mb-3 text-sm leading-relaxed text-surface/80"
    />
  ),

  a: (props) => (
    <a
      {...props}
      className="text-accent underline transition-colors hover:text-white"
    />
  ),

  ul: (props) => (
    <ul
      {...props}
      className="mb-3 list-inside list-disc space-y-1 text-sm text-surface/80"
    />
  ),

  ol: (props) => (
    <ol
      {...props}
      className="mb-3 list-inside list-decimal space-y-1 text-sm text-surface/80"
    />
  ),

  blockquote: (props) => (
    <blockquote
      {...props}
      className="my-3 border-l-4 border-accent pl-3 text-sm text-surface/70 italic"
    />
  ),

  code: (props) => (
    <code
      {...props}
      className="rounded bg-white/10 px-1.5 py-0.5 text-xs text-accent"
    />
  ),

  strong: (props) => (
    <strong
      {...props}
      className="font-semibold text-white"
    />
  ),
};

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Converte o título num slug
 * adequado para URLs.
 *
 * Exemplo:
 * "Como vender uma casa em Almada?"
 *
 * Resultado:
 * "como-vender-uma-casa-em-almada"
 */
function slugify(text: string): string {
  return text
    .toLowerCase()
    .trim()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/[^a-z0-9\s-]/g, "")
    .replace(/\s+/g, "-")
    .replace(/-+/g, "-");
}

/**
 * Confirma os campos essenciais
 * de um artigo recebido da API.
 */
function isPost(value: unknown): value is Post {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.postId === "number" &&
    typeof item.title === "string" &&
    typeof item.slug === "string" &&
    typeof item.isPublished === "boolean"
  );
}

// ==========================================
// COMPONENTE FIELD
// ==========================================

/**
 * Campo reutilizável para o formulário.
 */
function Field({
  id,
  label,
  value,
  onChange,
  placeholder,
  required = false,
  hint,
}: FieldProps) {
  return (
    <div>
      <label
        htmlFor={id}
        className="mb-1.5 block text-xs font-medium text-surface/80"
      >
        {label}

        {required && (
          <span className="ml-1 text-red-400">
            *
          </span>
        )}
      </label>

      <input
        id={id}
        type="text"
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        required={required}
        className="w-full rounded-xl border border-white/15 bg-white/5 px-4 py-2.5 text-sm text-white placeholder:text-surface/35 transition-colors duration-300 focus:border-accent focus:bg-white/10 focus:outline-none focus:ring-1 focus:ring-accent/20"
      />

      {hint && (
        <p className="mt-1 text-xs text-surface/50">
          {hint}
        </p>
      )}
    </div>
  );
}

// ==========================================
// COMPONENTE FEEDBACK
// ==========================================

/**
 * Apresenta mensagens de sucesso
 * ou erro das operações.
 */
function Feedback({
  message,
  type,
}: FeedbackState) {
  if (!message) {
    return null;
  }

  return (
    <p
      role={type === "error" ? "alert" : "status"}
      className={`rounded-xl border px-4 py-3 text-sm ${
        type === "error"
          ? "border-red-500/25 bg-red-500/10 text-red-300"
          : "border-emerald-500/25 bg-emerald-500/10 text-emerald-300"
      }`}
    >
      {type === "success" ? "✓ " : "✕ "}
      {message}
    </p>
  );
}

// ==========================================
// ADMIN POSTS
// ==========================================

export default function AdminPosts() {
  const { user, token } = useAuth();

  // Lista de artigos.
  const [posts, setPosts] =
    useState<Post[]>([]);

  // Estado de carregamento.
  const [loading, setLoading] =
    useState<boolean>(true);

  // Mensagem de erro de carregamento.
  const [error, setError] =
    useState<string>("");

  // Controla a visibilidade do formulário.
  const [showForm, setShowForm] =
    useState<boolean>(false);

  // ID do artigo em edição.
  const [editingId, setEditingId] =
    useState<number | null>(null);

  // Indica se o slug foi editado manualmente.
  const [slugTouched, setSlugTouched] =
    useState<boolean>(false);

  // Dados do formulário.
  const [formData, setFormData] =
    useState<PostForm>({
      ...EMPTY_FORM,
    });

  // Alterna entre editor e preview Markdown.
  const [showPreview, setShowPreview] =
    useState<boolean>(false);

  // Mensagens de operações.
  const [feedback, setFeedback] =
    useState<FeedbackState>(
      EMPTY_FEEDBACK
    );

  // Estado de gravação.
  const [submitting, setSubmitting] =
    useState<boolean>(false);

  // ========================================
  // CARREGAR POSTS
  // ========================================

  /**
   * Consulta os artigos associados ao autor.
   *
   * O Backend exige authorId para
   * executar GetAllPostsQuery.
   */
  const fetchPosts = useCallback(
    async (signal?: AbortSignal): Promise<void> => {
      if (user?.userId == null) {
        setPosts([]);

        setError(
          "Não foi possível identificar o autor."
        );

        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        const response = await fetch(
          `${API_BASE}/posts?authorId=${user.userId}`,
          {
            method: "GET",
            headers: token
              ? {
                  Authorization: `Bearer ${token}`,
                }
              : undefined,
            signal,
          }
        );

        if (!response.ok) {
          const details =
            await response.text();

          throw new Error(
            `Não foi possível carregar os posts. HTTP ${response.status}. ${details}`
          );
        }

        const data: unknown =
          await response.json();

        if (signal?.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API não devolveu uma lista de posts válida."
          );
        }

        const validPosts: Post[] =
          data.filter(isPost);

        setPosts(validPosts);
      } catch (error: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar posts:",
          error
        );

        setError(
          error instanceof Error
            ? error.message
            : "Não foi possível carregar os posts."
        );

        setPosts([]);
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [user?.userId, token]
  );

  // ========================================
  // CARREGAMENTO INICIAL
  // ========================================

  useEffect(() => {
    const controller =
      new AbortController();

    void fetchPosts(
      controller.signal
    );

    return () => {
      controller.abort();
    };
  }, [fetchPosts]);

  // ========================================
  // FORMULÁRIO
  // ========================================

  /**
   * Limpa os dados do formulário.
   */
  const resetForm = (): void => {
    setFormData({
      ...EMPTY_FORM,
    });

    setEditingId(null);
    setSlugTouched(false);
    setShowPreview(false);
  };

  /**
   * Abre ou fecha o formulário
   * de criação de artigos.
   */
  const toggleForm = (): void => {
    resetForm();

    setFeedback(
      EMPTY_FEEDBACK
    );

    setShowForm(
      (current) => !current
    );
  };

  /**
   * Atualiza o título e gera o slug
   * automaticamente enquanto o utilizador
   * não o tiver editado manualmente.
   */
  const handleTitleChange = (
    title: string
  ): void => {
    setFormData((current) => ({
      ...current,
      title,
      slug: slugTouched
        ? current.slug
        : slugify(title),
    }));
  };

  /**
   * Preenche o formulário com
   * os dados do artigo selecionado.
   */
  const handleEdit = (
    post: Post
  ): void => {
    setEditingId(
      post.postId
    );

    setFormData({
      title: post.title,
      slug: post.slug,
      summary: post.summary ?? "",
      content: post.content ?? "",
      imageUrl: post.imageUrl ?? "",
      isPublished: post.isPublished,
    });

    setSlugTouched(true);
    setShowForm(true);
    setShowPreview(false);

    setFeedback(
      EMPTY_FEEDBACK
    );
  };

  /**
   * Atualiza um campo do formulário,
   * preservando os restantes valores.
   */
  const updateField = (
    field:
      | "slug"
      | "summary"
      | "content"
      | "imageUrl",
    value: string
  ): void => {
    setFormData((current) => ({
      ...current,
      [field]: value,
    }));
  };

  // ========================================
  // CRIAR / ATUALIZAR POST
  // ========================================

  /**
   * Cria um novo artigo ou
   * atualiza um artigo existente.
   *
   * Preserva os contratos da API.
   */
  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (submitting) {
      return;
    }

    if (
      user?.userId == null ||
      !token
    ) {
      setFeedback({
        message:
          "É necessário iniciar sessão para guardar artigos.",
        type: "error",
      });

      return;
    }

    if (
      !formData.title.trim() ||
      !formData.slug.trim() ||
      !formData.content.trim()
    ) {
      setFeedback({
        message:
          "Preencha o título, slug e conteúdo do artigo.",
        type: "error",
      });

      return;
    }

    setSubmitting(true);

    setFeedback(
      EMPTY_FEEDBACK
    );

    try {
      const isEditing =
        editingId !== null;

      const url = isEditing
        ? `${API_BASE}/posts/${editingId}`
        : `${API_BASE}/posts`;

      const method =
        isEditing ? "PUT" : "POST";

      const commonData: PostRequest = {
        authorId: user.userId,
        categoryId: DEFAULT_CATEGORY_ID,
        title: formData.title.trim(),
        slug: formData.slug.trim(),
        content: formData.content.trim(),
        summary: formData.summary.trim(),
        imageUrl:
          formData.imageUrl.trim() || null,
      };

      // Preserva os formatos de pedido
      // existentes no Frontend.
      const body:
        | CreatePostRequest
        | UpdatePostRequest = isEditing
        ? {
            ...commonData,
            isPublished:
              formData.isPublished,
          }
        : {
            ...commonData,
            status: formData.isPublished
              ? "Published"
              : "Draft",
          };

      const response =
        await fetch(url, {
          method,

          headers: {
            "Content-Type":
              "application/json",
            Authorization:
              `Bearer ${token}`,
          },

          body: JSON.stringify(body),
        });

      if (!response.ok) {
        const message =
          await response.text();

        throw new Error(
          message ||
            "Não foi possível guardar o post."
        );
      }

      // Limpa e fecha o formulário.
      resetForm();
      setShowForm(false);

      // Mantém o feedback visível.
      setFeedback({
        message: isEditing
          ? "Post atualizado com sucesso."
          : "Post criado com sucesso.",
        type: "success",
      });

      // Atualiza a listagem.
      await fetchPosts();
    } catch (err: unknown) {
      setFeedback({
        message:
          err instanceof Error
            ? err.message
            : "Erro ao guardar o post.",
        type: "error",
      });
    } finally {
      setSubmitting(false);
    }
  };

  // ========================================
  // ELIMINAR POST
  // ========================================

  /**
   * Elimina um artigo depois
   * da confirmação do utilizador.
   */
  const handleDelete = async (
    postId: number
  ): Promise<void> => {
    if (
      !window.confirm(
        "Eliminar este post permanentemente?"
      )
    ) {
      return;
    }

    if (!token) {
      setError(
        "É necessário iniciar sessão para eliminar artigos."
      );

      return;
    }

    try {
      const response = await fetch(
        `${API_BASE}/posts/${postId}`,
        {
          method: "DELETE",

          headers: {
            Authorization:
              `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          "Não foi possível eliminar este post."
        );
      }

      setPosts((current) =>
        current.filter(
          (post) =>
            post.postId !== postId
        )
      );

      setError("");

      setFeedback({
        message:
          "Post eliminado com sucesso.",
        type: "success",
      });
    } catch (err: unknown) {
      console.error(
        "Erro ao eliminar post:",
        err
      );

      setError(
        "Não foi possível eliminar este post."
      );
    }
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-6">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div className="flex items-center justify-between gap-4">

        <div>
          <h1 className="text-2xl font-bold text-white">
            Posts
          </h1>

          <p className="mt-1 text-sm text-surface/65">
            Gere os artigos do blogue
            (Mercado em Foco).
          </p>
        </div>

        {/* NOVO POST / CANCELAR */}
        <button
          type="button"
          onClick={toggleForm}
          className="shrink-0 rounded-xl bg-accent px-4 py-2.5 text-sm font-medium text-white shadow-sm shadow-accent/15 transition-all duration-300 hover:bg-white hover:text-primary"
        >
          {showForm
            ? "Cancelar"
            : "+ Novo Post"}
        </button>
      </div>

      {/* =====================================
          FEEDBACK GLOBAL
         ===================================== */}

      <Feedback {...feedback} />

      {/* =====================================
          FORMULÁRIO
         ===================================== */}

      {showForm && (
        <div className="rounded-2xl border border-white/10 bg-primary p-6 shadow-sm">

          {/* TÍTULO DO FORMULÁRIO */}
          <h2 className="mb-5 text-base font-semibold text-white">
            {editingId !== null
              ? "Editar Post"
              : "Novo Post"}
          </h2>

          <form
            onSubmit={(event) =>
              void handleSubmit(event)
            }
            className="space-y-5"
          >
            {/* =================================
                TÍTULO
               ================================= */}

            <Field
              id="post-title"
              label="Título"
              value={formData.title}
              onChange={(event) =>
                handleTitleChange(
                  event.target.value
                )
              }
              placeholder="3 pormenores que valorizam a sua casa"
              required
            />

            {/* =================================
                SLUG
               ================================= */}

            <Field
              id="post-slug"
              label="Slug"
              value={formData.slug}
              onChange={(event) => {
                setSlugTouched(true);

                updateField(
                  "slug",
                  event.target.value
                );
              }}
              placeholder="3-pormenores-que-valorizam-a-sua-casa"
              required
              hint="Gerado automaticamente a partir do título — podes editar."
            />

            {/* =================================
                RESUMO
               ================================= */}

            <div>
              <label
                htmlFor="post-summary"
                className="mb-1.5 block text-xs font-medium text-surface/80"
              >
                Resumo
              </label>

              <textarea
                id="post-summary"
                value={formData.summary}
                onChange={(event) =>
                  updateField(
                    "summary",
                    event.target.value
                  )
                }
                placeholder="Resumo curto para a listagem (aparece nos cartões)"
                rows={2}
                maxLength={500}
                className="w-full resize-none rounded-xl border border-white/15 bg-white/5 px-4 py-2.5 text-sm text-white placeholder:text-surface/35 transition-colors duration-300 focus:border-accent focus:bg-white/10 focus:outline-none focus:ring-1 focus:ring-accent/20"
              />
            </div>

            {/* =================================
                IMAGEM DE CAPA
               ================================= */}

            <Field
              id="post-image"
              label="URL da imagem de capa"
              value={formData.imageUrl}
              onChange={(event) =>
                updateField(
                  "imageUrl",
                  event.target.value
                )
              }
              placeholder="https://..."
            />

            {/* =================================
                EDITOR MARKDOWN
               ================================= */}

            <div>
              <div className="mb-2 flex items-center justify-between gap-3">

                <label
                  htmlFor="post-content"
                  className="block text-xs font-medium text-surface/80"
                >
                  Conteúdo (Markdown)

                  <span className="ml-1 text-red-400">
                    *
                  </span>
                </label>

                {/* ALTERNAR EDITOR/PREVIEW */}
                <button
                  type="button"
                  onClick={() =>
                    setShowPreview(
                      (current) =>
                        !current
                    )
                  }
                  className="text-xs font-medium text-accent transition-colors hover:text-white"
                >
                  {showPreview
                    ? "Ver editor"
                    : "Ver pré-visualização"}
                </button>
              </div>

              {/* PRÉ-VISUALIZAÇÃO */}
              {showPreview ? (
                <div className="min-h-62.5 w-full overflow-y-auto rounded-xl border border-white/15 bg-white/5 px-4 py-3">

                  {formData.content ? (
                    <ReactMarkdown
                      components={
                        PREVIEW_COMPONENTS
                      }
                    >
                      {formData.content}
                    </ReactMarkdown>
                  ) : (
                    <p className="text-sm text-surface/50">
                      Sem conteúdo para
                      pré-visualizar.
                    </p>
                  )}
                </div>
              ) : (
                // EDITOR MARKDOWN
                <textarea
                  id="post-content"
                  required
                  value={formData.content}
                  onChange={(event) =>
                    updateField(
                      "content",
                      event.target.value
                    )
                  }
                  placeholder={
                    "Escreve em Markdown — ex:\n\n## Subtítulo\n\nTexto normal, **negrito**, [link](https://...)\n\n- item 1\n- item 2"
                  }
                  rows={14}
                  className="w-full resize-none rounded-xl border border-white/15 bg-white/5 px-4 py-3 font-mono text-sm text-white placeholder:text-surface/35 transition-colors duration-300 focus:border-accent focus:bg-white/10 focus:outline-none focus:ring-1 focus:ring-accent/20"
                />
              )}
            </div>

            {/* =================================
                PUBLICAÇÃO
               ================================= */}

            <div className="flex items-center gap-2 rounded-xl border border-white/10 bg-white/5 px-4 py-3">

              <input
                type="checkbox"
                id="isPublished"
                checked={
                  formData.isPublished
                }
                onChange={(event) =>
                  setFormData(
                    (current) => ({
                      ...current,
                      isPublished:
                        event.target.checked,
                    })
                  )
                }
                className="h-4 w-4 rounded border-white/20 bg-primary text-accent accent-accent focus:ring-accent"
              />

              <label
                htmlFor="isPublished"
                className="text-sm text-surface/80"
              >
                Publicar imediatamente
              </label>
            </div>

            {/* =================================
                GUARDAR
               ================================= */}

            <div className="flex items-center justify-end border-t border-white/10 pt-5">

              <button
                type="submit"
                disabled={submitting}
                className="rounded-xl bg-accent px-6 py-2.5 text-sm font-semibold text-white shadow-md shadow-accent/15 transition-all duration-300 hover:bg-white hover:text-primary disabled:cursor-not-allowed disabled:opacity-50"
              >
                {submitting
                  ? "A guardar..."
                  : editingId !== null
                    ? "Guardar alterações"
                    : "Criar Post"}
              </button>
            </div>
          </form>
        </div>
      )}

      {/* =====================================
          ERRO DE CARREGAMENTO
         ===================================== */}

      {error && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300"
        >
          {error}
        </div>
      )}

      {/* =====================================
          LISTAGEM DOS POSTS
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">

        {/* CARREGAMENTO */}
        {loading ? (
          <div
            role="status"
            className="space-y-3 p-6"
          >
            {[1, 2, 3].map(
              (item) => (
                <div
                  key={item}
                  className="h-16 animate-pulse rounded-xl bg-white/5"
                />
              )
            )}
          </div>
        ) : posts.length === 0 ? (
          // SEM ARTIGOS
          <div className="flex flex-col items-center justify-center px-6 py-12 text-center">

            <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full border border-accent/25 bg-accent/10 text-2xl text-accent">
              ✎
            </div>

            <p className="text-sm font-semibold text-white">
              Nenhum post criado ainda
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-surface/60">
              Os artigos do blogue
              aparecerão nesta lista
              depois de serem criados.
            </p>
          </div>
        ) : (
          // LISTAGEM
          <div className="divide-y divide-white/10">

            {posts.map((post) => (
              <article
                key={post.postId}
                className="flex items-center justify-between gap-4 px-6 py-5 transition-colors duration-300 hover:bg-white/5"
              >
                <div className="min-w-0 flex-1">

                  {/* TÍTULO E ESTADO */}
                  <div className="mb-2 flex flex-wrap items-center gap-2">

                    <p className="truncate text-sm font-semibold text-white">
                      {post.title}
                    </p>

                    {/* PUBLICADO / RASCUNHO */}
                    <span
                      className={`shrink-0 rounded-full border px-2.5 py-1 text-[10px] font-semibold ${
                        post.isPublished
                          ? "border-emerald-500/25 bg-emerald-500/10 text-emerald-400"
                          : "border-accent/25 bg-accent/10 text-accent"
                      }`}
                    >
                      {post.isPublished
                        ? "Publicado"
                        : "Rascunho"}
                    </span>
                  </div>

                  {/* SLUG E VISUALIZAÇÕES */}
                  <p className="truncate text-xs text-surface/60">
                    /{post.slug} ·{" "}
                    {post.viewCount ?? 0}{" "}
                    vistas
                  </p>
                </div>

                {/* =================================
                    AÇÕES
                   ================================= */}

                <div className="flex shrink-0 items-center gap-2">

                  {/* EDITAR */}
                  <button
                    type="button"
                    onClick={() =>
                      handleEdit(post)
                    }
                    className="rounded-lg border border-accent/30 bg-accent/10 px-3 py-1.5 text-xs font-medium text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white"
                  >
                    Editar
                  </button>

                  {/* ELIMINAR */}
                  <button
                    type="button"
                    onClick={() =>
                      void handleDelete(
                        post.postId
                      )
                    }
                    className="rounded-lg border border-red-500/25 bg-red-500/10 px-3 py-1.5 text-xs font-medium text-red-400 transition-all duration-300 hover:bg-red-500/20"
                  >
                    Eliminar
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}