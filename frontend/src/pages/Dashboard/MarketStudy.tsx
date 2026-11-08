
import { useState } from "react";
import type { FormEvent } from "react";

import { API_BASE_URL as API_BASE } from "../../config/api";

const PROPERTY_TYPES = [
  "Apartamento",
  "Moradia",
  "Terreno",
  "Escritório / Comercial",
  "Outro",
] as const;

const TYPOLOGIES = [
  "T0",
  "T1",
  "T2",
  "T3",
  "T4",
  "T5+",
] as const;

const CONDITIONS = [
  "Novo / Em planta",
  "Excelente estado",
  "Bom estado",
  "Para recuperar",
] as const;

const TIME_SLOTS = [
  "09:00",
  "10:00",
  "11:00",
  "14:00",
  "15:00",
  "16:00",
  "17:00",
] as const;

type PropertyType = (typeof PROPERTY_TYPES)[number];
type Typology = (typeof TYPOLOGIES)[number];
type PropertyCondition = (typeof CONDITIONS)[number];
type TimeSlot = (typeof TIME_SLOTS)[number];

type StudyStep = 1 | 2;
type PriceRange = readonly [number, number];

interface MarketStudyForm {
  type: PropertyType | "";
  typology: Typology | "";
  area: string;
  condition: PropertyCondition | "";
  zone: string;
  notes: string;
  name: string;
  email: string;
  phone: string;
  selectedDay: Date | null;
  selectedTime: TimeSlot | null;
}

interface MarketEstimate {
  low: number;
  mid: number;
  high: number;
}

interface PropertyEvaluationRequest {
  consultantId: number;
  userId: number | null;
  clientName: string;
  clientContact: string;
  propertyType: string;
  address: string;
  typology: string;
  area: number;
  condition: string;
}

/**
 * Estes valores são exemplos internos.
 * Não resultam de transações verificadas
 * nem de um serviço de avaliação imobiliária.
 */
const PRICE_RANGES: Record<
  PropertyType,
  Record<Typology, PriceRange>
> = {
  Apartamento: {
    T0: [80000, 140000],
    T1: [130000, 220000],
    T2: [180000, 320000],
    T3: [250000, 450000],
    T4: [350000, 600000],
    "T5+": [500000, 900000],
  },

  Moradia: {
    T0: [100000, 180000],
    T1: [160000, 280000],
    T2: [220000, 380000],
    T3: [300000, 550000],
    T4: [420000, 750000],
    "T5+": [600000, 1200000],
  },

  Terreno: {
    T0: [30000, 60000],
    T1: [40000, 80000],
    T2: [50000, 100000],
    T3: [60000, 120000],
    T4: [80000, 160000],
    "T5+": [100000, 250000],
  },

  "Escritório / Comercial": {
    T0: [50000, 100000],
    T1: [80000, 150000],
    T2: [120000, 220000],
    T3: [180000, 320000],
    T4: [250000, 450000],
    "T5+": [350000, 700000],
  },

  Outro: {
    T0: [60000, 120000],
    T1: [90000, 160000],
    T2: [140000, 260000],
    T3: [200000, 380000],
    T4: [280000, 500000],
    "T5+": [400000, 800000],
  },
};

const CONDITION_MULTIPLIER: Record<
  PropertyCondition,
  number
> = {
  "Novo / Em planta": 1.15,
  "Excelente estado": 1.05,
  "Bom estado": 1,
  "Para recuperar": 0.82,
};

const CONSULTANT_ID = 1;

const INITIAL_FORM: MarketStudyForm = {
  type: "",
  typology: "",
  area: "",
  condition: "",
  zone: "",
  notes: "",
  name: "",
  email: "",
  phone: "",
  selectedDay: null,
  selectedTime: null,
};

function formatPrice(value: number): string {
  return new Intl.NumberFormat("pt-PT", {
    style: "currency",
    currency: "EUR",
    maximumFractionDigits: 0,
  }).format(Math.round(value));
}

function getDayName(date: Date): string {
  const days = [
    "Dom",
    "Seg",
    "Ter",
    "Qua",
    "Qui",
    "Sex",
    "Sáb",
  ];

  return days[date.getDay()];
}

/**
 * Obtém os próximos dias úteis.
 * Exclui sábados e domingos.
 *
 * Nota: ainda não considera feriados.
 */
function getNextDays(
  count: number
): Date[] {
  const result: Date[] = [];

  const today = new Date();
  today.setHours(0, 0, 0, 0);

  let offset = 1;

  while (result.length < count) {
    const date = new Date(today);

    date.setDate(
      today.getDate() + offset
    );

    offset++;

    const dayOfWeek = date.getDay();

    if (
      dayOfWeek !== 0 &&
      dayOfWeek !== 6
    ) {
      result.push(date);
    }
  }

  return result;
}

function formatVisitDate(
  date: Date,
  time: string
): string {
  return (
    `${getDayName(date)} ` +
    `${date.getDate()}/` +
    `${date.getMonth() + 1}/` +
    `${date.getFullYear()} às ${time}`
  );
}

function calculateEstimate(
  form: MarketStudyForm
): MarketEstimate | null {
  if (
    !form.type ||
    !form.typology ||
    !form.condition
  ) {
    return null;
  }

  const area = Number(form.area);

  if (
    !Number.isFinite(area) ||
    area < 10 ||
    area > 2000
  ) {
    return null;
  }

  const range =
    PRICE_RANGES[form.type][form.typology];

  const multiplier =
    CONDITION_MULTIPLIER[form.condition];

  const areaFactor = Math.max(
    0.7,
    Math.min(1.3, area / 100)
  );

  const low =
    range[0] * multiplier * areaFactor;

  const high =
    range[1] * multiplier * areaFactor;

  return {
    low,
    mid: (low + high) / 2,
    high,
  };
}

export default function MarketStudy() {
  const [step, setStep] =
    useState<StudyStep>(1);

  const [form, setForm] =
    useState<MarketStudyForm>({
      ...INITIAL_FORM,
    });

  const [submitted, setSubmitted] =
    useState<boolean>(false);

  const [submitting, setSubmitting] =
    useState<boolean>(false);

  const [submitError, setSubmitError] =
    useState<string>("");

  const [estimate, setEstimate] =
    useState<MarketEstimate | null>(null);

  // Evita regenerar os dias a cada render.
  const [days] = useState<Date[]>(() =>
    getNextDays(6)
  );

  const propertyDataValid =
    Boolean(
      form.type &&
      form.typology &&
      form.condition &&
      form.zone.trim()
    ) &&
    form.area.trim() !== "" &&
    Number.isFinite(Number(form.area)) &&
    Number(form.area) >= 10 &&
    Number(form.area) <= 2000;

  const selectedDayValid =
    form.selectedDay !== null &&
    days.some(
      (day) =>
        day.toDateString() ===
        form.selectedDay?.toDateString()
    );

  const canSubmit =
    Boolean(
      form.name.trim() &&
      form.email.trim() &&
      form.selectedTime
    ) &&
    selectedDayValid &&
    !submitting;

  function updateForm(
    changes: Partial<MarketStudyForm>
  ): void {
    setForm((current) => ({
      ...current,
      ...changes,
    }));
  }

  function handleStep1(
    event: FormEvent<HTMLFormElement>
  ): void {
    event.preventDefault();

    if (!propertyDataValid) {
      return;
    }

    const calculated =
      calculateEstimate(form);

    if (!calculated) {
      return;
    }

    setEstimate(calculated);
    setSubmitError("");
    setStep(2);
  }

  async function handleSubmit(): Promise<void> {
    if (
      !canSubmit ||
      !estimate ||
      !form.selectedDay ||
      !form.selectedTime
    ) {
      return;
    }

    setSubmitting(true);
    setSubmitError("");

    try {
      const clientContact = form.phone.trim()
        ? `${form.email.trim()} | ${form.phone.trim()}`
        : form.email.trim();

      const visitInfo = formatVisitDate(
        form.selectedDay,
        form.selectedTime
      );

      /**
       * Mantemos o contrato atual da API.
       *
       * A data preferida é enviada juntamente
       * com o contacto, como no código anterior.
       *
       * Posteriormente deverá existir
       * um campo próprio no DTO.
       */
      const request: PropertyEvaluationRequest = {
        consultantId: CONSULTANT_ID,
        userId: null,
        clientName: form.name.trim(),
        clientContact:
          `${clientContact} — Visita preferida: ${visitInfo}`,
        propertyType: form.type,
        address: form.zone.trim(),
        typology: form.typology,
        area: Number(form.area),
        condition: form.condition,
      };

      const response = await fetch(
        `${API_BASE}/PropertyEvaluation`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify(request),
        }
      );

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível enviar o pedido. Tente novamente."
        );
      }

      setSubmitted(true);
    } catch (error: unknown) {
      console.error(
        "Erro ao enviar avaliação:",
        error
      );

      setSubmitError(
        error instanceof Error
          ? error.message
          : "Não foi possível enviar o pedido."
      );
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="min-h-screen bg-slate-950 px-6 pt-24 pb-24 text-white">
      <div className="mx-auto max-w-3xl">

        {/* CABEÇALHO */}
        <div className="mb-10 space-y-3 text-center">
          <div className="inline-flex items-center gap-2 rounded-full border border-white/10 bg-white/5 px-4 py-2 text-xs font-semibold tracking-widest text-orange-400 uppercase">
            📊 Estudo de Mercado
          </div>

          <h1 className="text-3xl font-black md:text-4xl">
            Quanto vale o seu imóvel?
          </h1>

          <p className="mx-auto max-w-xl text-sm leading-relaxed text-slate-400">
            Explore uma simulação de valor
            e solicite uma reunião com o
            consultor para uma avaliação
            imobiliária personalizada.
          </p>

          <div className="flex items-center justify-center gap-4 pt-2">
            {([1, 2] as const).map(
              (currentStep) => (
                <div
                  key={currentStep}
                  className="flex items-center gap-2"
                >
                  <div
                    className={`flex h-7 w-7 items-center justify-center rounded-full text-xs font-bold transition-all ${
                      step >= currentStep
                        ? "bg-orange-500 text-white"
                        : "bg-white/10 text-slate-500"
                    }`}
                  >
                    {step > currentStep
                      ? "✓"
                      : currentStep}
                  </div>

                  <span
                    className={`text-xs ${
                      step >= currentStep
                        ? "text-white"
                        : "text-slate-600"
                    }`}
                  >
                    {currentStep === 1
                      ? "Dados do imóvel"
                      : "Estimativa + Reunião"}
                  </span>

                  {currentStep < 2 && (
                    <div className="h-px w-8 bg-white/10" />
                  )}
                </div>
              )
            )}
          </div>
        </div>

        {/* =====================================
            PASSO 1 - DADOS DO IMÓVEL
           ===================================== */}

        {step === 1 && (
          <form
            onSubmit={handleStep1}
            className="space-y-6"
          >
            <div className="space-y-5 rounded-2xl border border-white/10 bg-slate-900 p-6">
              <p className="text-sm font-semibold text-white">
                Características do imóvel
              </p>

              {/* TIPO */}
              <div>
                <p className="mb-2 text-xs text-slate-400">
                  Tipo de imóvel *
                </p>

                <div className="flex flex-wrap gap-2">
                  {PROPERTY_TYPES.map((type) => (
                    <button
                      key={type}
                      type="button"
                      onClick={() =>
                        updateForm({ type })
                      }
                      aria-pressed={
                        form.type === type
                      }
                      className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                        form.type === type
                          ? "border-orange-500 bg-orange-500 text-white"
                          : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
                      }`}
                    >
                      {type}
                    </button>
                  ))}
                </div>
              </div>

              {/* TIPOLOGIA E ESTADO */}
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <div>
                  <p className="mb-2 text-xs text-slate-400">
                    Tipologia *
                  </p>

                  <div className="flex flex-wrap gap-2">
                    {TYPOLOGIES.map((typology) => (
                      <button
                        key={typology}
                        type="button"
                        onClick={() =>
                          updateForm({
                            typology,
                          })
                        }
                        aria-pressed={
                          form.typology ===
                          typology
                        }
                        className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                          form.typology === typology
                            ? "border-orange-500 bg-orange-500 text-white"
                            : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
                        }`}
                      >
                        {typology}
                      </button>
                    ))}
                  </div>
                </div>

                <div>
                  <p className="mb-2 text-xs text-slate-400">
                    Estado de conservação *
                  </p>

                  <div className="flex flex-wrap gap-2">
                    {CONDITIONS.map(
                      (condition) => (
                        <button
                          key={condition}
                          type="button"
                          onClick={() =>
                            updateForm({
                              condition,
                            })
                          }
                          aria-pressed={
                            form.condition ===
                            condition
                          }
                          className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                            form.condition === condition
                              ? "border-orange-500 bg-orange-500 text-white"
                              : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
                          }`}
                        >
                          {condition}
                        </button>
                      )
                    )}
                  </div>
                </div>
              </div>

              {/* ÁREA E LOCALIZAÇÃO */}
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <div>
                  <label
                    htmlFor="study-area"
                    className="mb-2 block text-xs text-slate-400"
                  >
                    Área útil aproximada (m²) *
                  </label>

                  <input
                    id="study-area"
                    required
                    type="number"
                    min="10"
                    max="2000"
                    step="any"
                    placeholder="Ex: 95"
                    value={form.area}
                    onChange={(event) =>
                      updateForm({
                        area: event.target.value,
                      })
                    }
                    className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                  />
                </div>

                <div>
                  <label
                    htmlFor="study-zone"
                    className="mb-2 block text-xs text-slate-400"
                  >
                    Zona / Localização *
                  </label>

                  <input
                    id="study-zone"
                    required
                    type="text"
                    placeholder="Ex: Lisboa, Cascais, Porto..."
                    value={form.zone}
                    onChange={(event) =>
                      updateForm({
                        zone: event.target.value,
                      })
                    }
                    className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                  />
                </div>
              </div>

              {/* NOTAS */}
              <div>
                <label
                  htmlFor="study-notes"
                  className="mb-2 block text-xs text-slate-400"
                >
                  Informação adicional (opcional)
                </label>

                <textarea
                  id="study-notes"
                  rows={3}
                  placeholder="Ex: Vista mar, garagem, piscina, certificado energético..."
                  value={form.notes}
                  onChange={(event) =>
                    updateForm({
                      notes: event.target.value,
                    })
                  }
                  className="w-full resize-none rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                />
              </div>
            </div>

            <button
              type="submit"
              disabled={!propertyDataValid}
              className="w-full rounded-2xl bg-orange-500 py-4 text-lg font-bold text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-40"
            >
              Ver simulação de valor →
            </button>

            <p className="text-center text-xs text-slate-500">
              Simulação demonstrativa com
              valores pré-definidos. Não constitui
              uma avaliação de mercado.
            </p>
          </form>
        )}

        {/* =====================================
            PASSO 2 - ESTIMATIVA E REUNIÃO
           ===================================== */}

        {step === 2 &&
          !submitted &&
          estimate !== null && (
            <div className="space-y-6">

              {/* ESTIMATIVA */}
              <div className="rounded-2xl border border-orange-500/30 bg-slate-900 p-6">
                <div className="mb-6 flex items-start justify-between gap-3">
                  <div>
                    <p className="mb-1 text-xs font-semibold tracking-wider text-orange-400 uppercase">
                      Simulação de valor
                    </p>

                    <p className="text-sm text-slate-400">
                      {form.type} ·{" "}
                      {form.typology} ·{" "}
                      {form.zone}
                    </p>
                  </div>

                  <span className="rounded-full border border-orange-500/20 bg-orange-500/10 px-3 py-1 text-xs font-semibold text-orange-400">
                    Ilustrativo
                  </span>
                </div>

                {/* INTERVALO DE PREÇOS */}
                <div className="mb-6 grid grid-cols-3 gap-2 sm:gap-4">
                  <div className="text-center">
                    <p className="mb-1 text-xs text-slate-500">
                      Mínimo
                    </p>

                    <p className="text-sm font-bold text-slate-300 sm:text-lg">
                      {formatPrice(
                        estimate.low
                      )}
                    </p>
                  </div>

                  <div className="rounded-xl border border-orange-500/20 bg-orange-500/10 px-1 py-3 text-center">
                    <p className="mb-1 text-xs text-orange-400">
                      Valor central
                    </p>

                    <p className="text-lg font-black text-orange-400 sm:text-2xl">
                      {formatPrice(
                        estimate.mid
                      )}
                    </p>
                  </div>

                  <div className="text-center">
                    <p className="mb-1 text-xs text-slate-500">
                      Máximo
                    </p>

                    <p className="text-sm font-bold text-slate-300 sm:text-lg">
                      {formatPrice(
                        estimate.high
                      )}
                    </p>
                  </div>
                </div>

                {/* BARRA VISUAL */}
                <div className="relative mb-2 h-3 rounded-full bg-white/10">
                  <div
                    className="absolute top-0 h-full rounded-full bg-linear-to-r from-orange-600 to-orange-400"
                    style={{
                      left: "10%",
                      right: "10%",
                    }}
                  />

                  <div
                    className="absolute top-1/2 h-4 w-4 -translate-y-1/2 rounded-full border-2 border-white bg-orange-400"
                    style={{
                      left: "48%",
                    }}
                  />
                </div>

                <p className="text-center text-xs text-slate-500">
                  Intervalo ilustrativo calculado
                  com base nos parâmetros selecionados.
                </p>

                <div className="mt-4 flex items-start gap-2 border-t border-white/5 pt-4 text-xs text-slate-500">
                  <span>⚠️</span>

                  <span>
                    Esta simulação utiliza valores
                    fixos e não considera preços
                    locais verificados. A localização,
                    documentação, conservação e outras
                    características podem alterar
                    significativamente o valor real.
                  </span>
                </div>
              </div>

              {/* EXEMPLOS ILUSTRATIVOS */}
              <div className="rounded-2xl border border-white/10 bg-slate-900/50 p-5">
                <p className="mb-3 text-xs font-semibold tracking-wider text-slate-500 uppercase">
                  Exemplos comparativos simulados
                </p>

                <div className="space-y-3">
                  {[
                    {
                      desc:
                        `${form.type} ${form.typology} em bom estado`,
                      price:
                        estimate.mid * 0.94,
                    },
                    {
                      desc:
                        `${form.type} ${form.typology} renovado`,
                      price:
                        estimate.mid * 1.08,
                    },
                    {
                      desc:
                        `${form.type} ${form.typology} para recuperar`,
                      price:
                        estimate.mid * 0.79,
                    },
                  ].map((item, index) => (
                    <div
                      key={index}
                      className="flex items-center justify-between gap-3 text-sm"
                    >
                      <p className="text-xs text-slate-300">
                        {item.desc} ·{" "}
                        {form.zone}
                      </p>

                      <p className="shrink-0 font-bold text-slate-200">
                        {formatPrice(
                          item.price
                        )}
                      </p>
                    </div>
                  ))}
                </div>

                <p className="mt-3 text-xs text-slate-500">
                  * São exemplos matemáticos, não
                  imóveis vendidos ou transações
                  comprovadas.
                </p>
              </div>

              {/* PEDIDO DE REUNIÃO */}
              <div className="space-y-5 rounded-2xl border border-white/10 bg-slate-900 p-6">

                <div>
                  <p className="mb-1 text-sm font-semibold text-white">
                    Solicitar avaliação presencial
                    gratuita
                  </p>

                  <p className="text-xs text-slate-500">
                    Indique a data e hora preferidas.
                    O consultor confirmará a
                    disponibilidade posteriormente.
                  </p>
                </div>

                {/* DIAS */}
                <div>
                  <p className="mb-2 text-xs text-slate-400">
                    Escolha um dia
                  </p>

                  <div className="flex flex-wrap gap-2">
                    {days.map((day) => {
                      const selected =
                        form.selectedDay
                          ?.toDateString() ===
                        day.toDateString();

                      return (
                        <button
                          key={day.toISOString()}
                          type="button"
                          onClick={() =>
                            updateForm({
                              selectedDay: day,
                              selectedTime: null,
                            })
                          }
                          aria-pressed={
                            selected
                          }
                          className={`flex flex-col items-center rounded-xl border px-3 py-2 text-xs transition-all ${
                            selected
                              ? "border-orange-500 bg-orange-500 text-white"
                              : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
                          }`}
                        >
                          <span className="font-semibold">
                            {getDayName(day)}
                          </span>

                          <span className="text-[11px] opacity-70">
                            {day.getDate()}/
                            {day.getMonth() + 1}
                          </span>
                        </button>
                      );
                    })}
                  </div>
                </div>

                {/* HORÁRIOS */}
                {form.selectedDay && (
                  <div>
                    <p className="mb-2 text-xs text-slate-400">
                      Horário preferido
                    </p>

                    <div className="flex flex-wrap gap-2">
                      {TIME_SLOTS.map(
                        (time) => (
                          <button
                            key={time}
                            type="button"
                            onClick={() =>
                              updateForm({
                                selectedTime:
                                  time,
                              })
                            }
                            aria-pressed={
                              form.selectedTime ===
                              time
                            }
                            className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                              form.selectedTime ===
                              time
                                ? "border-orange-500 bg-orange-500 text-white"
                                : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
                            }`}
                          >
                            {time}
                          </button>
                        )
                      )}
                    </div>
                  </div>
                )}

                {/* CONTACTOS */}
                <div className="space-y-3 border-t border-white/5 pt-4">
                  <p className="text-xs font-semibold text-slate-400">
                    Os seus dados de contacto
                  </p>

                  <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                    <input
                      required
                      type="text"
                      autoComplete="name"
                      aria-label="Nome completo"
                      placeholder="Nome completo *"
                      value={form.name}
                      onChange={(event) =>
                        updateForm({
                          name:
                            event.target.value,
                        })
                      }
                      className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                    />

                    <input
                      required
                      type="email"
                      autoComplete="email"
                      aria-label="Email"
                      placeholder="Email *"
                      value={form.email}
                      onChange={(event) =>
                        updateForm({
                          email:
                            event.target.value,
                        })
                      }
                      className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                    />
                  </div>

                  <input
                    type="tel"
                    autoComplete="tel"
                    aria-label="Telefone ou WhatsApp"
                    placeholder="Telefone / WhatsApp"
                    value={form.phone}
                    onChange={(event) =>
                      updateForm({
                        phone:
                          event.target.value,
                      })
                    }
                    className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                  />
                </div>

                {/* ERRO */}
                {submitError && (
                  <p
                    role="alert"
                    className="text-xs text-red-400"
                  >
                    {submitError}
                  </p>
                )}

                {/* ENVIAR */}
                <button
                  type="button"
                  onClick={() =>
                    void handleSubmit()
                  }
                  disabled={!canSubmit}
                  className="w-full rounded-2xl bg-orange-500 py-4 font-bold text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-40"
                >
                  {submitting
                    ? "A enviar..."
                    : form.selectedDay &&
                        form.selectedTime
                      ? `Solicitar reunião — ${formatVisitDate(
                          form.selectedDay,
                          form.selectedTime
                        )}`
                      : "Selecione dia e hora"}
                </button>

                <p className="text-center text-xs text-slate-500">
                  O envio do pedido não
                  garante a disponibilidade
                  da data selecionada.
                </p>
              </div>

              {/* VOLTAR */}
              <button
                type="button"
                onClick={() =>
                  setStep(1)
                }
                className="text-sm text-slate-500 transition-colors hover:text-white"
              >
                ← Alterar dados do imóvel
              </button>
            </div>
          )}

        {/* =====================================
            CONFIRMAÇÃO DO PEDIDO
           ===================================== */}

        {submitted && (
          <div className="space-y-6 py-12 text-center">
            <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-500/20 text-3xl text-emerald-400">
              ✓
            </div>

            <div>
              <h2 className="mb-2 text-2xl font-black text-emerald-400">
                Pedido enviado com sucesso!
              </h2>

              <p className="text-sm text-slate-400">
                Recebemos a sua preferência
                para{" "}
                <strong className="text-white">
                  {form.selectedDay &&
                    form.selectedTime &&
                    formatVisitDate(
                      form.selectedDay,
                      form.selectedTime
                    )}
                </strong>
                . A reunião fica sujeita
                a confirmação pelo consultor.
              </p>
            </div>

            <div className="mx-auto max-w-sm rounded-2xl border border-white/10 bg-slate-900 p-5 text-left">
              <p className="mb-3 text-xs tracking-wider text-slate-500 uppercase">
                O que esperar da reunião
              </p>

              <ul className="space-y-2 text-sm text-slate-300">
                {[
                  "Análise presencial do imóvel",
                  "Relatório de mercado com dados verificados",
                  "Estratégia personalizada de venda ou compra",
                  "Sem compromisso e sem custos",
                ].map((item) => (
                  <li
                    key={item}
                    className="flex items-center gap-2"
                  >
                    <span className="text-orange-500">
                      →
                    </span>

                    {item}
                  </li>
                ))}
              </ul>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}