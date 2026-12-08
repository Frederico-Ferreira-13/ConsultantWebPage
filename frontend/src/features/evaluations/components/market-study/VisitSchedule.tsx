import {
  TIME_SLOTS,
} from "../../constants/marketStudyConstants";

import type {
  MarketStudyForm,
} from "../../types/evaluation";

import {
  getDayName,
  formatVisitDate,
} from "../../utils/dateUtils";

// ==========================================
// PROPS
// ==========================================

interface VisitScheduleProps {
  form: MarketStudyForm;
  days: Date[];
  canSubmit: boolean;
  submitting: boolean;
  submitError: string;

  onUpdateForm: (
    changes: Partial<MarketStudyForm>
  ) => void;

  onSubmit: () => void;
}

// ==========================================
// COMPONENTE
// ==========================================

export default function VisitSchedule({
  form,
  days,
  canSubmit,
  submitting,
  submitError,
  onUpdateForm,
  onSubmit,
}: VisitScheduleProps) {
  return (
    <div className="space-y-5 rounded-2xl border border-primary/10 bg-background p-6 shadow-sm">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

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

      {/* =====================================
          SELEÇÃO DO DIA
         ===================================== */}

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
                  onUpdateForm({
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

      {/* =====================================
          SELEÇÃO DO HORÁRIO
         ===================================== */}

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
                  onUpdateForm({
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

      {/* =====================================
          DADOS DO CLIENTE
         ===================================== */}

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
              onUpdateForm({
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
              onUpdateForm({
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
            onUpdateForm({
              phone: event.target.value,
            })
          }
          className="w-full rounded-xl border border-primary/10 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-colors focus:border-accent focus:outline-none"
        />
      </div>

      {/* =====================================
          ERRO DE ENVIO
         ===================================== */}

      {submitError && (
        <p
          role="alert"
          className="text-xs text-red-600"
        >
          {submitError}
        </p>
      )}

      {/* =====================================
          ENVIAR PEDIDO
         ===================================== */}

      <button
        type="button"
        onClick={onSubmit}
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

      {/* =====================================
          AVISO
         ===================================== */}

      <p className="text-center text-xs text-primary/55">
        O envio do pedido não
        garante a disponibilidade
        da data selecionada.
      </p>
    </div>
  );
}