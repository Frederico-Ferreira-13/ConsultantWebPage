import { useState } from "react";
import type { FormEvent } from "react";

import PropertyDetailsStep from "../components/market-study/PropertyDetailsStep";
import EstimateResult from "../components/market-study/EstimateResult";
import VisitSchedule from "../components/market-study/VisitSchedule";
import EvaluationSuccess from "../components/market-study/EvaluationSuccess";

import {
  requestPropertyEvaluation,
} from "../services/evaluationService";

import type {
  MarketStudyForm,
  MarketEstimate,
  PropertyEvaluationRequest,
  StudyStep,
} from "../types/evaluation";

import { calculateEstimate } from "../utils/calculateEstimate";

import {
  getNextDays,
  formatVisitDate,
} from "../utils/dateUtils";

// ==========================================
// CONFIGURAÇÃO
// ==========================================

// Mantemos o identificador atual do consultor.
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
   * Próximos seis dias úteis.
   * Calculados uma vez por montagem
   * do componente.
   */
  const [days] = useState<Date[]>(() =>
    getNextDays(6)
  );

  // ========================================
  // VALIDAÇÃO DOS DADOS DO IMÓVEL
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
  // ATUALIZAÇÃO DO FORMULÁRIO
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
   * Valida as características do imóvel,
   * calcula a estimativa demonstrativa
   * e avança para a segunda etapa.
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
  // ENVIO DO PEDIDO DE AVALIAÇÃO
  // ========================================

  /**
   * Prepara o contrato de avaliação
   * e chama o serviço responsável
   * pela comunicação com a API.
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
      // CONTACTO DO CLIENTE

      const clientContact = form.phone.trim()
        ? `${form.email.trim()} | ${form.phone.trim()}`
        : form.email.trim();

      // PREFERÊNCIA DE VISITA

      const visitInfo = formatVisitDate(
        form.selectedDay,
        form.selectedTime
      );

      // CONTRATO DA API

      const request: PropertyEvaluationRequest = {
        consultantId: CONSULTANT_ID,
        clientName: form.name.trim(),
        clientContact,
        propertyType: form.type,
        address: form.zone.trim(),
        typology: form.typology,
        area: Number(form.area),
        condition: form.condition,
        visitPreference: visitInfo,
      };

      // COMUNICAÇÃO COM O BACKEND

      await requestPropertyEvaluation(request);

      // CONFIRMAÇÃO DE SUCESSO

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

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen bg-background px-6 pt-16 pb-24 text-primary">
      <div className="mx-auto max-w-3xl">

        {/* =====================================
            CABEÇALHO
           ===================================== */}

        <div className="mb-10 space-y-3 text-center">

          <div className="inline-flex items-center gap-2 rounded-full border border-accent/30 bg-accent/10 px-4 py-2 text-xs font-semibold tracking-widest text-accent uppercase">
            📊 Estudo de Mercado
          </div>

          <h1 className="text-3xl font-black text-primary md:text-4xl">
            Quanto vale o seu imóvel?
          </h1>

          <p className="mx-auto max-w-xl text-sm leading-relaxed text-primary/65">
            Explore uma simulação de valor
            e solicite uma reunião com o
            consultor para uma avaliação
            imobiliária personalizada.
          </p>

          {/* INDICADOR DE ETAPAS */}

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
                        ? "bg-accent text-white"
                        : "bg-surface/60 text-primary/55"
                    }`}
                  >
                    {step > currentStep
                      ? "✓"
                      : currentStep}
                  </div>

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

                  {currentStep < 2 && (
                    <div className="h-px w-8 bg-surface/60" />
                  )}
                </div>
              )
            )}
          </div>
        </div>

        {/* =====================================
            ETAPA 1 - DADOS DO IMÓVEL
           ===================================== */}

        {step === 1 && (
          <PropertyDetailsStep
            form={form}
            propertyDataValid={propertyDataValid}
            onUpdateForm={updateForm}
            onSubmit={handleStep1}
          />
        )}

        {/* =====================================
            ETAPA 2 - ESTIMATIVA E REUNIÃO
           ===================================== */}

        {step === 2 &&
          !submitted &&
          estimate !== null && (
            <div className="space-y-6">

              {/* RESULTADO DA ESTIMATIVA */}

              <EstimateResult
                estimate={estimate}
                property={form}
              />

              {/* AGENDAMENTO E CONTACTOS */}

              <VisitSchedule
                form={form}
                days={days}
                canSubmit={canSubmit}
                submitting={submitting}
                submitError={submitError}
                onUpdateForm={updateForm}
                onSubmit={() =>
                  void handleSubmit()
                }
              />

              {/* REGRESSAR À PRIMEIRA ETAPA */}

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
          <EvaluationSuccess
            selectedDay={form.selectedDay}
            selectedTime={form.selectedTime}
          />
        )}
      </div>
    </div>
  );
}