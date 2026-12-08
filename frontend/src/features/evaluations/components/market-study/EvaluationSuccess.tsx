import type {
  MarketStudyForm,
} from "../../types/evaluation";

import {
  formatVisitDate,
} from "../../utils/dateUtils";

// ==========================================
// PROPS
// ==========================================

interface EvaluationSuccessProps {
  selectedDay: MarketStudyForm["selectedDay"];
  selectedTime: MarketStudyForm["selectedTime"];
}

// ==========================================
// COMPONENTE
// ==========================================

export default function EvaluationSuccess({
  selectedDay,
  selectedTime,
}: EvaluationSuccessProps) {
  const visitPreference =
    selectedDay && selectedTime
      ? formatVisitDate(selectedDay, selectedTime)
      : null;

  return (
    <div className="space-y-6 py-12 text-center">

      {/* =====================================
          ÍCONE DE SUCESSO
         ===================================== */}

      <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-100 text-3xl text-emerald-700">
        ✓
      </div>

      {/* =====================================
          MENSAGEM DE CONFIRMAÇÃO
         ===================================== */}

      <div>
        <h2 className="mb-2 text-2xl font-black text-emerald-700">
          Pedido enviado com sucesso!
        </h2>

        <p className="text-sm text-primary/65">
          Recebemos a sua preferência
          para{" "}

          <strong className="text-primary">
            {visitPreference}
          </strong>

          . A reunião fica sujeita
          a confirmação pelo consultor.
        </p>
      </div>

      {/* =====================================
          INFORMAÇÃO SOBRE A REUNIÃO
         ===================================== */}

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
  );
}