import { useEffect, useState } from "react";
import type { FormEvent } from "react";

import { API_BASE_URL as API_BASE } from "../../../config/api";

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
 * Apresenta a classificação do testemunho
 * utilizando a cor accent da marca.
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
              ? "fill-accent text-accent"
              : "fill-none text-primary/25"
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
 * Permite ao visitante selecionar
 * uma classificação entre 1 e 5 estrelas.
 *
 * Mantém os efeitos hover e focus.
 */
function StarInput({
  value,
  onChange,
}: StarInputProps) {
  const [hover, setHover] =
    useState<number>(0);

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
          className="rounded-md p-1 transition-transform hover:scale-110 focus-visible:outline-2 focus-visible:outline-accent"
        >
          <svg
            className={`h-6 w-6 ${
              star <= displayedRating
                ? "fill-accent text-accent"
                : "fill-none text-primary/30"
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
  // Lista dos testemunhos aprovados.
  const [testimonials, setTestimonials] =
    useState<Testimonial[]>([]);

  // Estado do carregamento.
  const [loading, setLoading] =
    useState<boolean>(true);

  // Visibilidade do formulário.
  const [showForm, setShowForm] =
    useState<boolean>(false);

  // Dados introduzidos pelo visitante.
  const [form, setForm] =
    useState<TestimonialForm>({
      ...EMPTY_FORM,
    });

  // Estado do envio.
  const [submitting, setSubmitting] =
    useState<boolean>(false);

  // Erro do formulário.
  const [submitError, setSubmitError] =
    useState<string>("");

  // Confirmação de envio.
  const [submitted, setSubmitted] =
    useState<boolean>(false);

  // Erro de carregamento.
  const [loadError, setLoadError] =
    useState<string>("");

  // ========================================
  // CARREGAR TESTEMUNHOS
  // ========================================

  /**
   * Consulta os testemunhos públicos
   * associados ao consultor.
   *
   * O Backend devolve apenas
   * testemunhos aprovados.
   */
  useEffect(() => {
    const controller = new AbortController();

    const fetchTestimonials =
      async (): Promise<void> => {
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

          const data: unknown =
            await response.json();

          if (!controller.signal.aborted) {
            setTestimonials(
              Array.isArray(data)
                ? (data as Testimonial[])
                : []
            );

            setLoadError("");
          }
        } catch (error: unknown) {
          if (controller.signal.aborted) {
            return;
          }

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

  /**
   * Atualiza o nome ou o texto
   * introduzido pelo visitante.
   */
  const updateForm = (
    field: "clientName" | "testimonialText",
    value: string
  ): void => {
    setForm((current) => ({
      ...current,
      [field]: value,
    }));
  };

  /**
   * Atualiza a classificação selecionada.
   */
  const updateRating = (
    rating: number
  ): void => {
    setForm((current) => ({
      ...current,
      rating,
    }));

    setSubmitError("");
  };

  // ========================================
  // ENVIAR TESTEMUNHO
  // ========================================

  /**
   * Submete um testemunho através da API.
   *
   * O testemunho aguarda aprovação
   * antes de aparecer publicamente.
   */
  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (submitting) return;

    // Validar classificação.
    if (
      form.rating < 1 ||
      form.rating > 5
    ) {
      setSubmitError(
        "Escolha uma classificação de 1 a 5 estrelas."
      );
      return;
    }

    // Validar nome.
    if (!form.clientName.trim()) {
      setSubmitError(
        "Introduza o seu nome."
      );
      return;
    }

    // Validar testemunho.
    if (
      form.testimonialText.trim().length < 10
    ) {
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
            clientName:
              form.clientName.trim(),
            testimonialText:
              form.testimonialText.trim(),
            rating: form.rating,
          }),
        }
      );

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível enviar o testemunho."
        );
      }

      // Confirmação.
      setSubmitted(true);

      // Fecha o formulário.
      setShowForm(false);

      // Limpa os campos.
      setForm({
        ...EMPTY_FORM,
      });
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
      className="bg-background px-6 py-20 text-primary md:px-12"
      aria-labelledby="testimonials-title"
    >
      <div className="mx-auto max-w-5xl">

        {/* =====================================
            CABEÇALHO
           ===================================== */}

        <div className="mb-12 text-center">

          {/* SUBTÍTULO */}
          <span className="mb-3 block text-xs font-bold tracking-widest text-accent uppercase">
            O que dizem os clientes
          </span>

          {/* TÍTULO */}
          <h2
            id="testimonials-title"
            className="text-3xl font-black text-primary md:text-4xl"
          >
            Testemunhos
          </h2>

          {/* ELEMENTO DECORATIVO */}
          <div className="mx-auto mt-5 h-0.5 w-14 rounded-full bg-accent" />
        </div>

        {/* =====================================
            LISTA DE TESTEMUNHOS
           ===================================== */}

        {loading ? (
          <div
            className="grid grid-cols-1 gap-6 md:grid-cols-3"
            aria-label="A carregar testemunhos"
          >
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-40 animate-pulse rounded-2xl border border-primary/10 bg-surface/50"
              />
            ))}
          </div>
        ) : loadError ? (
          <p
            role="alert"
            className="text-center text-sm text-red-600"
          >
            {loadError}
          </p>
        ) : testimonials.length === 0 ? (
          <p className="text-center text-sm text-primary/55">
            Ainda não há testemunhos publicados.
          </p>
        ) : (
          <div className="mb-12 grid grid-cols-1 gap-6 md:grid-cols-3">

            {testimonials.map(
              (testimonial) => (
                <article
                  key={testimonial.testimonialId}
                  className="flex flex-col rounded-2xl border border-primary/10 bg-background p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/40 hover:shadow-lg hover:shadow-primary/10"
                >
                  {/* ESTRELAS */}
                  <Stars
                    value={testimonial.rating}
                  />

                  {/* TESTEMUNHO */}
                  <p className="mt-4 flex-1 text-sm leading-relaxed text-primary/75">
                    &ldquo;
                    {testimonial.testimonialText}
                    &rdquo;
                  </p>

                  {/* SEPARADOR */}
                  <div className="mt-5 mb-3 h-px w-10 bg-accent/40" />

                  {/* NOME DO CLIENTE */}
                  <p className="text-sm font-semibold text-primary">
                    {testimonial.clientName}
                  </p>
                </article>
              )
            )}
          </div>
        )}

        {/* =====================================
            DEIXAR TESTEMUNHO
           ===================================== */}

        <div className="mx-auto max-w-lg">

          {/* ABRIR FORMULÁRIO */}
          {!showForm && !submitted && (
            <button
              type="button"
              onClick={() =>
                setShowForm(true)
              }
              className="w-full rounded-xl border border-accent/40 bg-accent/5 px-5 py-3 text-center text-sm font-semibold text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white"
            >
              Já trabalhou comigo?
              Deixe o seu testemunho →
            </button>
          )}

          {/* =================================
              FORMULÁRIO
             ================================= */}

          {showForm && !submitted && (
            <form
              onSubmit={(event) =>
                void handleSubmit(event)
              }
              className="space-y-5 rounded-2xl border border-primary/10 bg-surface/35 p-6 shadow-sm"
            >
              {/* CABEÇALHO */}
              <h3 className="mb-1 text-lg font-semibold text-primary">
                Deixe o seu testemunho
              </h3>

              <p className="text-xs leading-relaxed text-primary/60">
                Partilhe a sua experiência
                e ajude outros clientes
                a conhecer o nosso trabalho.
              </p>

              {/* CLASSIFICAÇÃO */}
              <div>
                <p className="mb-1.5 text-xs font-medium text-primary/70">
                  A sua classificação
                </p>

                <StarInput
                  value={form.rating}
                  onChange={updateRating}
                />
              </div>

              {/* NOME */}
              <div>
                <label
                  htmlFor="testimonial-client-name"
                  className="mb-1.5 block text-xs font-medium text-primary/70"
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
                  className="w-full rounded-xl border border-primary/15 bg-background px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20"
                />
              </div>

              {/* EXPERIÊNCIA */}
              <div>
                <label
                  htmlFor="testimonial-text"
                  className="mb-1.5 block text-xs font-medium text-primary/70"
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
                  className="w-full resize-none rounded-xl border border-primary/15 bg-background px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20"
                />
              </div>

              {/* MENSAGEM DE ERRO */}
              {submitError && (
                <p
                  role="alert"
                  className="text-xs text-red-600"
                >
                  {submitError}
                </p>
              )}

              {/* =================================
                  AÇÕES
                 ================================= */}

              <div className="flex items-center gap-3">

                {/* ENVIAR */}
                <button
                  type="submit"
                  disabled={submitting}
                  className="flex-1 rounded-xl bg-accent py-3 font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
                >
                  {submitting
                    ? "A enviar..."
                    : "Enviar testemunho"}
                </button>

                {/* CANCELAR */}
                <button
                  type="button"
                  disabled={submitting}
                  onClick={() => {
                    setShowForm(false);
                    setSubmitError("");
                  }}
                  className="px-4 text-sm font-medium text-primary/60 transition-colors hover:text-accent disabled:opacity-50"
                >
                  Cancelar
                </button>
              </div>
            </form>
          )}

          {/* =================================
              CONFIRMAÇÃO DE ENVIO
             ================================= */}

          {submitted && (
            <div
              role="status"
              className="rounded-2xl border border-emerald-500/25 bg-emerald-50 p-6 text-center shadow-sm"
            >
              {/* ÍCONE */}
              <div className="mx-auto mb-3 flex h-10 w-10 items-center justify-center rounded-full bg-emerald-100 text-lg text-emerald-700">
                ✓
              </div>

              {/* MENSAGEM */}
              <p className="mb-1 font-semibold text-emerald-800">
                Obrigado pelo seu testemunho!
              </p>

              <p className="text-xs text-emerald-800/75">
                Vai ficar visível assim que
                for revisto.
              </p>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}