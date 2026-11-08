
import {
  useCallback,
  useEffect,
  useState,
} from "react";

import { useAuth } from "../../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

/**
 * Separadores disponíveis na gestão
 * de testemunhos.
 */
type TestimonialTab = "pending" | "published";

/**
 * Estrutura dos testemunhos devolvidos
 * pelo Backend.
 *
 * Confirmar os campos com o DTO da API.
 */
interface Testimonial {
  testimonialId: number;
  clientName: string;
  testimonialText: string;
  rating: number;
  createdAt?: string | null;
  isVisible: boolean;
}

/**
 * Propriedades do componente Stars.
 */
interface StarsProps {
  value: number;
}

// ==========================================
// CONSTANTES
// ==========================================

/**
 * Identificador provisório do consultor.
 *
 * Futuramente deverá ser obtido da
 * associação entre o utilizador autenticado
 * e o respetivo consultor.
 */
const CONSULTANT_ID = 1;

const STAR_VALUES = [1, 2, 3, 4, 5];

// ==========================================
// VALIDAÇÃO
// ==========================================

/**
 * Confirma que um objeto recebido da API
 * contém os campos essenciais.
 */
function isTestimonial(
  value: unknown
): value is Testimonial {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.testimonialId === "number" &&
    typeof item.clientName === "string" &&
    typeof item.testimonialText === "string" &&
    typeof item.rating === "number"
  );
}

/**
 * Converte uma resposta da API
 * numa lista de testemunhos válidos.
 */
function parseTestimonials(
  value: unknown
): Testimonial[] {
  if (!Array.isArray(value)) {
    throw new Error(
      "A API devolveu uma lista de testemunhos inválida."
    );
  }

  if (!value.every(isTestimonial)) {
    throw new Error(
      "A API devolveu testemunhos com dados inválidos."
    );
  }

  return value;
}

// ==========================================
// FORMATAR DATA
// ==========================================

/**
 * Apresenta a data no formato português.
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
    month: "2-digit",
    year: "numeric",
  });
}

// ==========================================
// COMPONENTE STARS
// ==========================================

/**
 * Apresenta a classificação de um
 * testemunho entre 1 e 5 estrelas.
 */
function Stars({ value }: StarsProps) {
  return (
    <div
      className="flex items-center gap-0.5"
      role="img"
      aria-label={`${value} de 5 estrelas`}
    >
      {STAR_VALUES.map((star) => (
        <svg
          key={star}
          className={`h-3.5 w-3.5 ${
            star <= value
              ? "fill-orange-500 text-orange-500"
              : "fill-none text-slate-700"
          }`}
          viewBox="0 0 24 24"
          stroke="currentColor"
          strokeWidth="1.5"
          aria-hidden="true"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            d="M11.48 3.499a.562.562 0 011.04 0l2.125 5.111a.563.563 0 00.475.345l5.518.442c.499.04.701.663.321.988l-4.204 3.602a.563.563 0 00-.182.557l1.285 5.385a.562.562 0 01-.84.61l-4.725-2.885a.563.563 0 00-.586 0L6.982 20.54a.562.562 0 01-.84-.61l1.285-5.386a.562.562 0 00-.182-.557l-4.204-3.602a.563.563 0 01.321-.988l5.518-.442a.563.563 0 00.475-.345L11.48 3.5z"
          />
        </svg>
      ))}
    </div>
  );
}

// ==========================================
// ADMIN TESTIMONIALS
// ==========================================

export default function AdminTestimonials() {
  const { token } = useAuth();

  // ========================================
  // ESTADOS
  // ========================================

  const [tab, setTab] =
    useState<TestimonialTab>("pending");

  const [pending, setPending] =
    useState<Testimonial[]>([]);

  const [published, setPublished] =
    useState<Testimonial[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [actioningId, setActioningId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR TESTEMUNHOS
  // ========================================

  /**
   * Obtém os testemunhos pendentes
   * e publicados em paralelo.
   */
  const fetchAll = useCallback(
    async (signal?: AbortSignal): Promise<void> => {
      if (!token) {
        setLoading(false);
        return;
      }

      setLoading(true);
      setError("");

      try {
        const headers = {
          Authorization: `Bearer ${token}`,
        };

        const [pendingResponse, publishedResponse] =
          await Promise.all([
            fetch(
              `${API_BASE}/testimonials/consultant/${CONSULTANT_ID}/moderation`,
              {
                headers,
                signal,
              }
            ),

            fetch(
              `${API_BASE}/testimonials/consultant/${CONSULTANT_ID}`,
              {
                headers,
                signal,
              }
            ),
          ]);

        if (
          !pendingResponse.ok ||
          !publishedResponse.ok
        ) {
          throw new Error(
            "Não foi possível carregar os testemunhos."
          );
        }

        const [pendingData, publishedData]: [
          unknown,
          unknown
        ] = await Promise.all([
          pendingResponse.json(),
          publishedResponse.json(),
        ]);

        if (signal?.aborted) {
          return;
        }

        setPending(
          parseTestimonials(pendingData)
        );

        setPublished(
          parseTestimonials(publishedData)
        );
      } catch (error: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar testemunhos:",
          error
        );

        setError(
          error instanceof Error
            ? error.message
            : "Não foi possível carregar os testemunhos."
        );
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [token]
  );

  // ========================================
  // CARREGAMENTO INICIAL
  // ========================================

  useEffect(() => {
    const controller = new AbortController();

    void fetchAll(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchAll]);

  // ========================================
  // ALTERAR VISIBILIDADE
  // ========================================

  /**
   * Aprova ou oculta um testemunho.
   *
   * Após o sucesso do pedido HTTP,
   * move o testemunho entre as listas.
   */
  const handleSetVisibility = async (
    testimonialId: number,
    isVisible: boolean
  ): Promise<void> => {
    if (!token || actioningId !== null) {
      return;
    }

    setActioningId(testimonialId);
    setError("");

    try {
      const response = await fetch(
        `${API_BASE}/testimonials/${testimonialId}/visibility`,
        {
          method: "PATCH",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify({
            isVisible,
          }),
        }
      );

      if (!response.ok) {
        throw new Error(
          "Não foi possível atualizar a visibilidade deste testemunho."
        );
      }

      if (isVisible) {
        // Aprovar: pendentes -> publicados.
        const moved = pending.find(
          (item) =>
            item.testimonialId === testimonialId
        );

        setPending((current) =>
          current.filter(
            (item) =>
              item.testimonialId !== testimonialId
          )
        );

        if (moved) {
          setPublished((current) => [
            {
              ...moved,
              isVisible: true,
            },
            ...current.filter(
              (item) =>
                item.testimonialId !== testimonialId
            ),
          ]);
        }
      } else {
        // Ocultar: publicados -> pendentes.
        const moved = published.find(
          (item) =>
            item.testimonialId === testimonialId
        );

        setPublished((current) =>
          current.filter(
            (item) =>
              item.testimonialId !== testimonialId
          )
        );

        if (moved) {
          setPending((current) => [
            {
              ...moved,
              isVisible: false,
            },
            ...current.filter(
              (item) =>
                item.testimonialId !== testimonialId
            ),
          ]);
        }
      }
    } catch (error: unknown) {
      console.error(
        "Erro ao alterar visibilidade:",
        error
      );

      setError(
        "Não foi possível atualizar a visibilidade deste testemunho."
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // ELIMINAR TESTEMUNHO
  // ========================================

  /**
   * Elimina permanentemente um testemunho
   * após confirmação do administrador.
   */
  const handleDelete = async (
    testimonialId: number
  ): Promise<void> => {
    if (!token || actioningId !== null) {
      return;
    }

    const confirmed = window.confirm(
      "Eliminar este testemunho permanentemente?"
    );

    if (!confirmed) {
      return;
    }

    setActioningId(testimonialId);
    setError("");

    try {
      const response = await fetch(
        `${API_BASE}/testimonials/${testimonialId}`,
        {
          method: "DELETE",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          "Não foi possível eliminar este testemunho."
        );
      }

      setPending((current) =>
        current.filter(
          (item) =>
            item.testimonialId !== testimonialId
        )
      );

      setPublished((current) =>
        current.filter(
          (item) =>
            item.testimonialId !== testimonialId
        )
      );
    } catch (error: unknown) {
      console.error(
        "Erro ao eliminar testemunho:",
        error
      );

      setError(
        "Não foi possível eliminar este testemunho."
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // LISTA ATIVA
  // ========================================

  const list =
    tab === "pending"
      ? pending
      : published;

  // ========================================
  // SESSÃO INDISPONÍVEL
  // ========================================

  if (!token) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-white/10 bg-slate-900 p-6 text-sm text-slate-300"
      >
        É necessário iniciar sessão para
        gerir os testemunhos.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-6">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div>
        <h1 className="text-2xl font-bold text-white">
          Testemunhos
        </h1>

        <p className="mt-1 text-sm text-slate-500">
          Modera os testemunhos submetidos
          pelos clientes.
        </p>
      </div>

      {/* =====================================
          SEPARADORES
         ===================================== */}

      <div className="flex items-center gap-2">
        <button
          type="button"
          onClick={() =>
            setTab("pending")
          }
          aria-pressed={tab === "pending"}
          className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all ${
            tab === "pending"
              ? "border-orange-500 bg-orange-500 text-white"
              : "border-white/10 bg-white/5 text-slate-400 hover:border-white/30"
          }`}
        >
          Pendentes
          <span className="ml-1.5 opacity-70">
            ({pending.length})
          </span>
        </button>

        <button
          type="button"
          onClick={() =>
            setTab("published")
          }
          aria-pressed={tab === "published"}
          className={`rounded-xl border px-4 py-2 text-xs font-medium transition-all ${
            tab === "published"
              ? "border-orange-500 bg-orange-500 text-white"
              : "border-white/10 bg-white/5 text-slate-400 hover:border-white/30"
          }`}
        >
          Publicados
          <span className="ml-1.5 opacity-70">
            ({published.length})
          </span>
        </button>
      </div>

      {/* =====================================
          ERROS
         ===================================== */}

      {error && (
        <div
          role="alert"
          className="rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-400"
        >
          {error}
        </div>
      )}

      {/* =====================================
          LISTAGEM
         ===================================== */}

      <div className="overflow-hidden rounded-2xl border border-white/10 bg-slate-900">

        {loading ? (
          <div
            role="status"
            aria-label="A carregar testemunhos"
            className="space-y-2 p-6"
          >
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-20 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : list.length === 0 ? (
          <p className="p-6 text-sm text-slate-500">
            {tab === "pending"
              ? "Não há testemunhos por moderar."
              : "Ainda não há testemunhos publicados."}
          </p>
        ) : (
          <div className="divide-y divide-white/5">

            {list.map((testimonial) => (
              <article
                key={testimonial.testimonialId}
                className="flex flex-col gap-3 px-6 py-4 md:flex-row md:items-start md:gap-6"
              >
                {/* CONTEÚDO */}
                <div className="min-w-0 flex-1">
                  <div className="mb-1 flex items-center gap-2">
                    <p className="text-sm font-medium text-white">
                      {testimonial.clientName}
                    </p>

                    <Stars
                      value={testimonial.rating}
                    />
                  </div>

                  <p className="text-sm text-slate-400">
                    {testimonial.testimonialText}
                  </p>

                  {testimonial.createdAt && (
                    <p className="mt-1 text-[11px] text-slate-500">
                      {formatDate(
                        testimonial.createdAt
                      )}
                    </p>
                  )}
                </div>

                {/* AÇÕES */}
                <div className="flex shrink-0 items-center gap-2">

                  {tab === "pending" ? (
                    <button
                      type="button"
                      onClick={() =>
                        void handleSetVisibility(
                          testimonial.testimonialId,
                          true
                        )
                      }
                      disabled={actioningId !== null}
                      className="rounded-lg border border-emerald-500/20 bg-emerald-500/10 px-3 py-1.5 text-xs text-emerald-400 transition-all hover:bg-emerald-500/20 disabled:opacity-50"
                    >
                      {actioningId ===
                      testimonial.testimonialId
                        ? "A guardar..."
                        : "Aprovar"}
                    </button>
                  ) : (
                    <button
                      type="button"
                      onClick={() =>
                        void handleSetVisibility(
                          testimonial.testimonialId,
                          false
                        )
                      }
                      disabled={actioningId !== null}
                      className="rounded-lg border border-white/10 bg-white/5 px-3 py-1.5 text-xs text-slate-300 transition-all hover:bg-white/10 disabled:opacity-50"
                    >
                      {actioningId ===
                      testimonial.testimonialId
                        ? "A guardar..."
                        : "Ocultar"}
                    </button>
                  )}

                  <button
                    type="button"
                    onClick={() =>
                      void handleDelete(
                        testimonial.testimonialId
                      )
                    }
                    disabled={actioningId !== null}
                    className="rounded-lg border border-red-500/20 bg-red-500/10 px-3 py-1.5 text-xs text-red-400 transition-all hover:bg-red-500/20 disabled:opacity-50"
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