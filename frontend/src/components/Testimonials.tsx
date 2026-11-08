import { useEffect, useState } from "react";
import type { FormEvent } from "react";

import { API_BASE_URL as API_BASE } from "../config/api";

// ==========================================
// CONFIGURAÇÃO
// ==========================================

// Temporário: identificar o consultor
// através dos dados da API no futuro.
const CONSULTANT_ID = 1;

// ==========================================
// TIPOS
// ==========================================

interface Testimonial {
  testimonialId: number;
  consultantId: number;
  clientName: string;
  testimonialText: string;
  rating: number;
}

interface TestimonialForm {
  clientName: string;
  testimonialText: string;
  rating: number;
}

interface StarsProps {
  value: number;
  size?: string;
}

interface StarInputProps {
  value: number;
  onChange: (rating: number) => void;
}

// ==========================================
// CONSTANTES
// ==========================================

const STAR_VALUES = [1, 2, 3, 4, 5];

const EMPTY_FORM: TestimonialForm = {
  clientName: "",
  testimonialText: "",
  rating: 0,
};

const STAR_PATH =
  "M11.48 3.499a.562.562 0 011.04 0l2.125 5.111a.563.563 0 00.475.345l5.518.442c.499.04.701.663.321.988l-4.204 3.602a.563.563 0 00-.182.557l1.285 5.385a.562.562 0 01-.84.61l-4.725-2.885a.563.563 0 00-.586 0L6.982 20.54a.562.562 0 01-.84-.61l1.285-5.386a.562.562 0 00-.182-.557l-4.204-3.602a.563.563 0 01.321-.988l5.518-.442a.563.563 0 00.475-.345L11.48 3.5z";

// ==========================================
// COMPONENTE DE ESTRELAS
// ==========================================

/**
 * Apresenta uma classificação entre 1 e 5.
 *
 * Utilizado nos cartões dos testemunhos.
 */
function Stars({
  value,
  size = "h-4 w-4",
}: StarsProps) {
  return (
    <div
      className="flex items-center gap-0.5"
      role="img"
      aria-label={`${value} de 5 estrelas`}
    >
      {STAR_VALUES.map((star) => (
        <svg
          key={star}
          className={`${size} ${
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
            d={STAR_PATH}
          />
        </svg>
      ))}
    </div>
  );
}

// ==========================================
// SELETOR DE CLASSIFICAÇÃO
// ==========================================

/**
 * Permite ao visitante selecionar uma
 * classificação entre 1 e 5 estrelas.
 */
function StarInput({
  value,
  onChange,
}: StarInputProps) {
  const [hover, setHover] = useState<number>(0);

  const displayedRating = hover || value;

  return (
    <div
      className="flex items-center gap-1"
      role="group"
      aria-label="Classificação do testemunho"
    >
      {STAR_VALUES.map((star) => (
        <button
          key={star}
          type="button"
          onClick={() => onChange(star)}
          onMouseEnter={() => setHover(star)}
          onMouseLeave={() => setHover(0)}
          onFocus={() => setHover(star)}
          onBlur={() => setHover(0)}
          aria-label={`${star} ${
            star === 1 ? "estrela" : "estrelas"
          }`}
          aria-pressed={value === star}
          className="rounded-md p-1 transition-transform hover:scale-110 focus-visible:outline-2 focus-visible:outline-orange-500"
        >
          <svg
            className={`h-6 w-6 ${
              star <= displayedRating
                ? "fill-orange-500 text-orange-500"
                : "fill-none text-slate-600"
            }`}
            viewBox="0 0 24 24"
            stroke="currentColor"
            strokeWidth="1.5"
            aria-hidden="true"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d={STAR_PATH}
            />
          </svg>
        </button>
      ))}
    </div>
  );
}

// ==========================================
// TESTIMONIALS
// ==========================================

export default function Testimonials() {
  // Lista dos testemunhos.
  const [testimonials, setTestimonials] =
    useState<Testimonial[]>([]);

  // Estado do carregamento.
  const [loading, setLoading] =
    useState<boolean>(true);

  // Visibilidade do formulário.
  const [showForm, setShowForm] =
    useState<boolean>(false);

  // Dados introduzidos no formulário.
  const [form, setForm] =
    useState<TestimonialForm>({ ...EMPTY_FORM });

  // Estado do envio.
  const [submitting, setSubmitting] =
    useState<boolean>(false);

  // Mensagem de erro do formulário.
  const [submitError, setSubmitError] =
    useState<string>("");

  // Confirmação de envio.
  const [submitted, setSubmitted] =
    useState<boolean>(false);

  // Erro no carregamento dos testemunhos.
  const [loadError, setLoadError] =
    useState<string>("");

  // ========================================
  // CARREGAR TESTEMUNHOS
  // ========================================

  useEffect(() => {
    const controller = new AbortController();

    const fetchTestimonials = async (): Promise<void> => {
      try {
        const response = await fetch(
          `${API_BASE}/testimonials/consultant/${CONSULTANT_ID}`,
          {
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os testemunhos."
          );
        }

        const data: unknown = await response.json();

        if (!controller.signal.aborted) {
          setTestimonials(
            Array.isArray(data)
              ? (data as Testimonial[])
              : []
          );
          setLoadError("");
        }
      } catch (error: unknown) {
        if (controller.signal.aborted) return;

        console.error(
          "Erro ao carregar testemunhos:",
          error
        );

        setTestimonials([]);
        setLoadError(
          "Não foi possível carregar os testemunhos."
        );
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchTestimonials();

    return () => {
      controller.abort();
    };
  }, []);

  // ========================================
  // ATUALIZAR FORMULÁRIO
  // ========================================

  const updateForm = (
    field: "clientName" | "testimonialText",
    value: string
  ): void => {
    setForm((current) => ({
      ...current,
      [field]: value,
    }));
  };

  const updateRating = (rating: number): void => {
    setForm((current) => ({
      ...current,
      rating,
    }));

    setSubmitError("");
  };

  // ========================================
  // ENVIAR TESTEMUNHO
  // ========================================

  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (submitting) return;

    if (form.rating < 1 || form.rating > 5) {
      setSubmitError(
        "Escolha uma classificação de 1 a 5 estrelas."
      );
      return;
    }

    if (!form.clientName.trim()) {
      setSubmitError("Introduza o seu nome.");
      return;
    }

    if (form.testimonialText.trim().length < 10) {
      setSubmitError(
        "O testemunho deve ter pelo menos 10 caracteres."
      );
      return;
    }

    setSubmitting(true);
    setSubmitError("");

    try {
      const response = await fetch(
        `${API_BASE}/testimonials`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            consultantId: CONSULTANT_ID,
            clientName: form.clientName.trim(),
            testimonialText:
              form.testimonialText.trim(),
            rating: form.rating,
          }),
        }
      );

      if (!response.ok) {
        const errorText = await response.text();

        throw new Error(
          errorText ||
            "Não foi possível enviar o testemunho."
        );
      }

      // O testemunho só será apresentado
      // publicamente depois da aprovação.
      setSubmitted(true);
      setShowForm(false);
      setForm({ ...EMPTY_FORM });
    } catch (error: unknown) {
      setSubmitError(
        error instanceof Error
          ? error.message
          : "Não foi possível enviar o testemunho."
      );
    } finally {
      setSubmitting(false);
    }
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <section
      className="bg-slate-950 px-6 py-20 md:px-12"
      aria-labelledby="testimonials-title"
    >
      <div className="mx-auto max-w-5xl">

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <div className="mb-12 text-center">
          <span className="mb-3 block text-xs font-bold tracking-widest text-orange-500 uppercase">
            O que dizem os clientes
          </span>

          <h2
            id="testimonials-title"
            className="text-3xl font-black text-white md:text-4xl"
          >
            Testemunhos
          </h2>
        </div>

        {/* ===================================
            LISTA DE TESTEMUNHOS
           =================================== */}

        {loading ? (
          <div
            className="grid grid-cols-1 gap-6 md:grid-cols-3"
            aria-label="A carregar testemunhos"
          >
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-40 animate-pulse rounded-2xl bg-white/5"
              />
            ))}
          </div>
        ) : loadError ? (
          <p
            role="alert"
            className="text-center text-sm text-red-400"
          >
            {loadError}
          </p>
        ) : testimonials.length === 0 ? (
          <p className="text-center text-sm text-slate-500">
            Ainda não há testemunhos publicados.
          </p>
        ) : (
          <div className="mb-12 grid grid-cols-1 gap-6 md:grid-cols-3">
            {testimonials.map((testimonial) => (
              <article
                key={testimonial.testimonialId}
                className="flex flex-col rounded-2xl border border-white/10 bg-slate-900 p-6"
              >
                <Stars value={testimonial.rating} />

                <p className="mt-4 flex-1 text-sm leading-relaxed text-slate-300">
                  &ldquo;{testimonial.testimonialText}&rdquo;
                </p>

                <p className="mt-4 text-sm font-semibold text-white">
                  {testimonial.clientName}
                </p>
              </article>
            ))}
          </div>
        )}

        {/* ===================================
            DEIXAR TESTEMUNHO
           =================================== */}

        <div className="mx-auto max-w-lg">

          {!showForm && !submitted && (
            <button
              type="button"
              onClick={() => setShowForm(true)}
              className="w-full text-center text-sm font-medium text-orange-400 transition-colors hover:text-orange-300"
            >
              Já trabalhou comigo? Deixe o seu testemunho →
            </button>
          )}

          {/* Formulário */}
          {showForm && !submitted && (
            <form
              onSubmit={(event) =>
                void handleSubmit(event)
              }
              className="space-y-4 rounded-2xl border border-white/10 bg-slate-900 p-6"
            >
              <h3 className="mb-1 text-sm font-semibold text-white">
                Deixe o seu testemunho
              </h3>

              {/* Classificação */}
              <div>
                <p className="mb-1.5 text-xs text-slate-400">
                  A sua classificação
                </p>

                <StarInput
                  value={form.rating}
                  onChange={updateRating}
                />
              </div>

              {/* Nome */}
              <div>
                <label
                  htmlFor="testimonial-client-name"
                  className="mb-1.5 block text-xs text-slate-400"
                >
                  O seu nome
                </label>

                <input
                  id="testimonial-client-name"
                  required
                  type="text"
                  maxLength={100}
                  placeholder="O seu nome"
                  value={form.clientName}
                  onChange={(event) =>
                    updateForm(
                      "clientName",
                      event.target.value
                    )
                  }
                  className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                />
              </div>

              {/* Testemunho */}
              <div>
                <label
                  htmlFor="testimonial-text"
                  className="mb-1.5 block text-xs text-slate-400"
                >
                  A sua experiência
                </label>

                <textarea
                  id="testimonial-text"
                  required
                  rows={4}
                  minLength={10}
                  maxLength={2000}
                  placeholder="Conte a sua experiência (mín. 10 caracteres)..."
                  value={form.testimonialText}
                  onChange={(event) =>
                    updateForm(
                      "testimonialText",
                      event.target.value
                    )
                  }
                  className="w-full resize-none rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                />
              </div>

              {/* Mensagem de erro */}
              {submitError && (
                <p
                  role="alert"
                  className="text-xs text-red-400"
                >
                  {submitError}
                </p>
              )}

              {/* Ações */}
              <div className="flex items-center gap-3">
                <button
                  type="submit"
                  disabled={submitting}
                  className="flex-1 rounded-xl bg-orange-500 py-3 font-semibold text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-50"
                >
                  {submitting
                    ? "A enviar..."
                    : "Enviar testemunho"}
                </button>

                <button
                  type="button"
                  disabled={submitting}
                  onClick={() => {
                    setShowForm(false);
                    setSubmitError("");
                  }}
                  className="px-4 text-sm text-slate-500 hover:text-white disabled:opacity-50"
                >
                  Cancelar
                </button>
              </div>
            </form>
          )}

          {/* Confirmação */}
          {submitted && (
            <div
              role="status"
              className="rounded-2xl border border-emerald-500/20 bg-slate-900 p-6 text-center"
            >
              <div className="mx-auto mb-3 flex h-10 w-10 items-center justify-center rounded-full bg-emerald-500/20 text-lg text-emerald-400">
                ✓
              </div>

              <p className="mb-1 font-semibold text-emerald-400">
                Obrigado pelo seu testemunho!
              </p>

              <p className="text-xs text-slate-500">
                Vai ficar visível assim que for revisto.
              </p>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}
