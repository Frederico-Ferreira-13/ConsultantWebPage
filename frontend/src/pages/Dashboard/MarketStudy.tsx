import { useState } from "react";
import type { FormEvent } from "react";

import { API_BASE_URL as API_BASE } from "../../config/api";

// ==========================================
// CONSTANTES
// ==========================================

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

// ==========================================
// TIPOS
// ==========================================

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

// ==========================================
// VALORES DEMONSTRATIVOS
// ==========================================

/**
 * Estes valores são exemplos internos.
 *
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

/**
 * Multiplicador aplicado de acordo
 * com o estado de conservação.
 */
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

// ==========================================
// FORMULÁRIO INICIAL
// ==========================================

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

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Formata o valor recebido
 * em euros e português de Portugal.
 */
function formatPrice(value: number): string {
  return new Intl.NumberFormat("pt-PT", {
    style: "currency",
    currency: "EUR",
    maximumFractionDigits: 0,
  }).format(Math.round(value));
}

/**
 * Obtém a abreviatura portuguesa
 * do dia da semana.
 */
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
 *
 * Exclui sábados e domingos.
 * Ainda não considera feriados.
 */
function getNextDays(count: number): Date[] {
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

/**
 * Formata a data e a hora escolhidas
 * para a reunião com o consultor.
 */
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

/**
 * Calcula uma estimativa demonstrativa.
 *
 * O cálculo considera:
 * - Tipo de imóvel.
 * - Tipologia.
 * - Área.
 * - Estado de conservação.
 *
 * Os preços são apenas ilustrativos.
 */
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

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

export default function MarketStudy() {

  // ========================================
  // ESTADOS
  // ========================================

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

  /**
   * Guarda os próximos seis dias úteis.
   *
   * Evita regenerar os dias
   * a cada renderização.
   */
  const [days] = useState<Date[]>(() =>
    getNextDays(6)
  );

  // ========================================
  // VALIDAÇÃO DO IMÓVEL
  // ========================================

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

  // ========================================
  // VALIDAÇÃO DA DATA
  // ========================================

  const selectedDayValid =
    form.selectedDay !== null &&
    days.some(
      (day) =>
        day.toDateString() ===
        form.selectedDay?.toDateString()
    );

  // ========================================
  // VALIDAÇÃO DO ENVIO
  // ========================================

  const canSubmit =
    Boolean(
      form.name.trim() &&
      form.email.trim() &&
      form.selectedTime
    ) &&
    selectedDayValid &&
    !submitting;

  // ========================================
  // ATUALIZAR FORMULÁRIO
  // ========================================

  function updateForm(
    changes: Partial<MarketStudyForm>
  ): void {
    setForm((current) => ({
      ...current,
      ...changes,
    }));
  }

  // ========================================
  // PRIMEIRA ETAPA
  // ========================================

  /**
   * Valida as características
   * e calcula a estimativa.
   */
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

  // ========================================
  // ENVIAR PEDIDO À API
  // ========================================

  /**
   * Envia o pedido de avaliação
   * imobiliária para o Backend.
   *
   * A data e a hora preferidas
   * são incluídas no contacto
   * para preservar o contrato atual.
   */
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
       * Posteriormente deverá existir
       * um campo próprio para a data
       * preferida no DTO.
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

  // ==========================================
  // RENDERIZAÇÃO
  // ==========================================

  return (
    <div className="min-h-screen bg-background px-6 pt-16 pb-24 text-primary">
      <div className="mx-auto max-w-3xl">

        {/* =====================================
            CABEÇALHO
           ===================================== */}

        <div className="mb-10 space-y-3 text-center">

          {/* IDENTIFICAÇÃO */}
          <div className="inline-flex items-center gap-2 rounded-full border border-accent/30 bg-accent/10 px-4 py-2 text-xs font-semibold tracking-widest text-accent uppercase">
            📊 Estudo de Mercado
          </div>

          {/* TÍTULO */}
          <h1 className="text-3xl font-black text-primary md:text-4xl">
            Quanto vale o seu imóvel?
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mx-auto max-w-xl text-sm leading-relaxed text-primary/65">
            Explore uma simulação de valor
            e solicite uma reunião com o
            consultor para uma avaliação
            imobiliária personalizada.
          </p>

          {/* =================================
              INDICADOR DE ETAPAS
             ================================= */}

          <div className="flex items-center justify-center gap-4 pt-2">
            {([1, 2] as const).map(
              (currentStep) => (
                <div
                  key={currentStep}
                  className="flex items-center gap-2"
                >
                  {/* NÚMERO DA ETAPA */}
                  <div
                    className={`flex h-7 w-7 items-center justify-center rounded-full text-xs font-bold transition-all ${
                      step >= currentStep
                        ? "bg-accent text-white"
                        : "bg-surface/60 text-primary/55"
                    }`}
                  >
                    {step > currentStep
                      ? "✓"
                      : currentStep}
                  </div>

                  {/* DESCRIÇÃO DA ETAPA */}
                  <span
                    className={`text-xs ${
                      step >= currentStep
                        ? "text-primary"
                        : "text-primary/40"
                    }`}
                  >
                    {currentStep === 1
                      ? "Dados do imóvel"
                      : "Estimativa + Reunião"}
                  </span>

                  {/* SEPARADOR */}
                  {currentStep < 2 && (
                    <div className="h-px w-8 bg-surface/60" />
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
            <div className="space-y-5 rounded-2xl border border-primary/10 bg-background p-6 shadow-sm">

              {/* TÍTULO */}
              <p className="text-sm font-semibold text-primary">
                Características do imóvel
              </p>

              {/* =================================
                  TIPO DE IMÓVEL
                 ================================= */}

              <div>
                <p className="mb-2 text-xs text-primary/65">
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
                          ? "border-accent bg-accent text-white"
                          : "border-primary/10 bg-surface/30 text-primary/75 hover:border-accent/45"
                      }`}
                    >
                      {type}
                    </button>
                  ))}
                </div>
              </div>

              {/* =================================
                  TIPOLOGIA E ESTADO
                 ================================= */}

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">

                {/* TIPOLOGIA */}
                <div>
                  <p className="mb-2 text-xs text-primary/65">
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
                          form.typology === typology
                        }
                        className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                          form.typology === typology
                            ? "border-accent bg-accent text-white"
                            : "border-primary/10 bg-surface/30 text-primary/75 hover:border-accent/45"
                        }`}
                      >
                        {typology}
                      </button>
                    ))}
                  </div>
                </div>

                {/* ESTADO DE CONSERVAÇÃO */}
                <div>
                  <p className="mb-2 text-xs text-primary/65">
                    Estado de conservação *
                  </p>

                  <div className="flex flex-wrap gap-2">
                    {CONDITIONS.map((condition) => (
                      <button
                        key={condition}
                        type="button"
                        onClick={() =>
                          updateForm({
                            condition,
                          })
                        }
                        aria-pressed={
                          form.condition === condition
                        }
                        className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                          form.condition === condition
                            ? "border-accent bg-accent text-white"
                            : "border-primary/10 bg-surface/30 text-primary/75 hover:border-accent/45"
                        }`}
                      >
                        {condition}
                      </button>
                    ))}
                  </div>
                </div>
              </div>

              {/* =================================
                  ÁREA E LOCALIZAÇÃO
                 ================================= */}

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">

                {/* ÁREA */}
                <div>
                  <label
                    htmlFor="study-area"
                    className="mb-2 block text-xs text-primary/65"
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
                    className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
                  />
                </div>

                {/* LOCALIZAÇÃO */}
                <div>
                  <label
                    htmlFor="study-zone"
                    className="mb-2 block text-xs text-primary/65"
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
                    className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
                  />
                </div>
              </div>

              {/* =================================
                  INFORMAÇÃO ADICIONAL
                 ================================= */}

              <div>
                <label
                  htmlFor="study-notes"
                  className="mb-2 block text-xs text-primary/65"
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
                  className="w-full resize-none rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
                />
              </div>
            </div>

            {/* =================================
                CALCULAR ESTIMATIVA
               ================================= */}

            <button
              type="submit"
              disabled={!propertyDataValid}
              className="w-full rounded-2xl bg-accent py-4 text-lg font-bold text-white shadow-sm transition-all duration-300 hover:bg-primary disabled:cursor-not-allowed disabled:opacity-40"
            >
              Ver simulação de valor →
            </button>

            {/* AVISO */}
            <p className="text-center text-xs text-primary/55">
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

              {/* =================================
                  RESULTADO DA ESTIMATIVA
                 ================================= */}

              <div className="rounded-2xl border border-accent/30 bg-background p-6 shadow-sm">

                {/* CABEÇALHO */}
                <div className="mb-6 flex items-start justify-between gap-3">
                  <div>
                    <p className="mb-1 text-xs font-semibold tracking-wider text-accent uppercase">
                      Simulação de valor
                    </p>

                    <p className="text-sm text-primary/65">
                      {form.type} ·{" "}
                      {form.typology} ·{" "}
                      {form.zone}
                    </p>
                  </div>

                  <span className="rounded-full border border-accent/20 bg-accent/10 px-3 py-1 text-xs font-semibold text-accent">
                    Ilustrativo
                  </span>
                </div>

                {/* =================================
                    INTERVALO DE PREÇOS
                   ================================= */}

                <div className="mb-6 grid grid-cols-3 gap-2 sm:gap-4">

                  {/* VALOR MÍNIMO */}
                  <div className="text-center">
                    <p className="mb-1 text-xs text-primary/55">
                      Mínimo
                    </p>

                    <p className="text-sm font-bold text-primary/75 sm:text-lg">
                      {formatPrice(estimate.low)}
                    </p>
                  </div>

                  {/* VALOR CENTRAL */}
                  <div className="rounded-xl border border-accent/20 bg-accent/10 px-1 py-3 text-center">
                    <p className="mb-1 text-xs text-accent">
                      Valor central
                    </p>

                    <p className="text-lg font-black text-accent sm:text-2xl">
                      {formatPrice(estimate.mid)}
                    </p>
                  </div>

                  {/* VALOR MÁXIMO */}
                  <div className="text-center">
                    <p className="mb-1 text-xs text-primary/55">
                      Máximo
                    </p>

                    <p className="text-sm font-bold text-primary/75 sm:text-lg">
                      {formatPrice(estimate.high)}
                    </p>
                  </div>
                </div>

                {/* =================================
                    BARRA VISUAL DA ESTIMATIVA
                   ================================= */}

                <div className="relative mb-2 h-3 rounded-full bg-surface/60">
                  <div
                    className="absolute top-0 h-full rounded-full bg-linear-to-r from-accent/60 to-accent"
                    style={{
                      left: "10%",
                      right: "10%",
                    }}
                  />

                  <div
                    className="absolute top-1/2 h-4 w-4 -translate-y-1/2 rounded-full border-2 border-background bg-accent"
                    style={{
                      left: "48%",
                    }}
                  />
                </div>

                <p className="text-center text-xs text-primary/55">
                  Intervalo ilustrativo calculado
                  com base nos parâmetros selecionados.
                </p>

                {/* AVISO */}
                <div className="mt-4 flex items-start gap-2 border-t border-primary/10 pt-4 text-xs text-primary/55">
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

              {/* =================================
                  EXEMPLOS COMPARATIVOS
                 ================================= */}

              <div className="rounded-2xl border border-primary/10 bg-surface/35 p-5">

                <p className="mb-3 text-xs font-semibold tracking-wider text-primary/55 uppercase">
                  Exemplos comparativos simulados
                </p>

                <div className="space-y-3">
                  {[
                    {
                      desc:
                        `${form.type} ${form.typology} em bom estado`,
                      price: estimate.mid * 0.94,
                    },
                    {
                      desc:
                        `${form.type} ${form.typology} renovado`,
                      price: estimate.mid * 1.08,
                    },
                    {
                      desc:
                        `${form.type} ${form.typology} para recuperar`,
                      price: estimate.mid * 0.79,
                    },
                  ].map((item, index) => (
                    <div
                      key={index}
                      className="flex items-center justify-between gap-3 text-sm"
                    >
                      <p className="text-xs text-primary/75">
                        {item.desc} · {form.zone}
                      </p>

                      <p className="shrink-0 font-bold text-primary">
                        {formatPrice(item.price)}
                      </p>
                    </div>
                  ))}
                </div>

                <p className="mt-3 text-xs text-primary/55">
                  * São exemplos matemáticos, não
                  imóveis vendidos ou transações
                  comprovadas.
                </p>
              </div>

              {/* =================================
                  PEDIDO DE REUNIÃO
                 ================================= */}

              <div className="space-y-5 rounded-2xl border border-primary/10 bg-background p-6 shadow-sm">

                {/* TÍTULO */}
                <div>
                  <p className="mb-1 text-sm font-semibold text-primary">
                    Solicitar avaliação presencial
                    gratuita
                  </p>

                  <p className="text-xs text-primary/55">
                    Indique a data e hora preferidas.
                    O consultor confirmará a
                    disponibilidade posteriormente.
                  </p>
                </div>

                {/* =================================
                    SELEÇÃO DO DIA
                   ================================= */}

                <div>
                  <p className="mb-2 text-xs text-primary/65">
                    Escolha um dia
                  </p>

                  <div className="flex flex-wrap gap-2">
                    {days.map((day) => {
                      const selected =
                        form.selectedDay?.toDateString() ===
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
                          aria-pressed={selected}
                          className={`flex flex-col items-center rounded-xl border px-3 py-2 text-xs transition-all ${
                            selected
                              ? "border-accent bg-accent text-white"
                              : "border-primary/10 bg-surface/30 text-primary/75 hover:border-accent/45"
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

                {/* =================================
                    SELEÇÃO DO HORÁRIO
                   ================================= */}

                {form.selectedDay && (
                  <div>
                    <p className="mb-2 text-xs text-primary/65">
                      Horário preferido
                    </p>

                    <div className="flex flex-wrap gap-2">
                      {TIME_SLOTS.map((time) => (
                        <button
                          key={time}
                          type="button"
                          onClick={() =>
                            updateForm({
                              selectedTime: time,
                            })
                          }
                          aria-pressed={
                            form.selectedTime === time
                          }
                          className={`rounded-xl border px-3 py-1.5 text-xs font-medium transition-all ${
                            form.selectedTime === time
                              ? "border-accent bg-accent text-white"
                              : "border-primary/10 bg-surface/30 text-primary/75 hover:border-accent/45"
                          }`}
                        >
                          {time}
                        </button>
                      ))}
                    </div>
                  </div>
                )}

                {/* =================================
                    DADOS DO CLIENTE
                   ================================= */}

                <div className="space-y-3 border-t border-primary/10 pt-4">

                  <p className="text-xs font-semibold text-primary/65">
                    Os seus dados de contacto
                  </p>

                  {/* NOME E EMAIL */}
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
                          name: event.target.value,
                        })
                      }
                      className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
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
                          email: event.target.value,
                        })
                      }
                      className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
                    />
                  </div>

                  {/* TELEFONE */}
                  <input
                    type="tel"
                    autoComplete="tel"
                    aria-label="Telefone ou WhatsApp"
                    placeholder="Telefone / WhatsApp"
                    value={form.phone}
                    onChange={(event) =>
                      updateForm({
                        phone: event.target.value,
                      })
                    }
                    className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
                  />
                </div>

                {/* =================================
                    ERRO DE ENVIO
                   ================================= */}

                {submitError && (
                  <p
                    role="alert"
                    className="text-xs text-red-600"
                  >
                    {submitError}
                  </p>
                )}

                {/* =================================
                    ENVIAR PEDIDO
                   ================================= */}

                <button
                  type="button"
                  onClick={() =>
                    void handleSubmit()
                  }
                  disabled={!canSubmit}
                  className="w-full rounded-2xl bg-accent py-4 font-bold text-white shadow-sm transition-all duration-300 hover:bg-primary disabled:cursor-not-allowed disabled:opacity-40"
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

                {/* AVISO */}
                <p className="text-center text-xs text-primary/55">
                  O envio do pedido não
                  garante a disponibilidade
                  da data selecionada.
                </p>
              </div>

              {/* =================================
                  REGRESSAR AO PASSO 1
                 ================================= */}

              <button
                type="button"
                onClick={() => setStep(1)}
                className="text-sm text-primary/55 transition-colors hover:text-accent"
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

            {/* ÍCONE DE SUCESSO */}
            <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-100 text-3xl text-emerald-700">
              ✓
            </div>

            {/* MENSAGEM */}
            <div>
              <h2 className="mb-2 text-2xl font-black text-emerald-700">
                Pedido enviado com sucesso!
              </h2>

              <p className="text-sm text-primary/65">
                Recebemos a sua preferência
                para{" "}

                <strong className="text-primary">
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

            {/* =================================
                INFORMAÇÃO SOBRE A REUNIÃO
               ================================= */}

            <div className="mx-auto max-w-sm rounded-2xl border border-primary/10 bg-background p-5 text-left shadow-sm">

              <p className="mb-3 text-xs tracking-wider text-primary/55 uppercase">
                O que esperar da reunião
              </p>

              <ul className="space-y-2 text-sm text-primary/75">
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
                    <span className="text-accent">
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