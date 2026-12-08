import type {
  MarketEstimate,
  MarketStudyForm,
} from "../../types/evaluation";

import { formatPrice } from "../../utils/formatPrice";

// ==========================================
// PROPS
// ==========================================

interface EstimateResultProps {
  estimate: MarketEstimate;
  property: Pick<
    MarketStudyForm,
    "type" | "typology" | "zone"
  >;
}

// ==========================================
// COMPONENTE
// ==========================================

export default function EstimateResult({
  estimate,
  property,
}: EstimateResultProps) {
  const simulatedComparisons = [
    {
      desc: `${property.type} ${property.typology} em bom estado`,
      price: estimate.mid * 0.94,
    },
    {
      desc: `${property.type} ${property.typology} renovado`,
      price: estimate.mid * 1.08,
    },
    {
      desc: `${property.type} ${property.typology} para recuperar`,
      price: estimate.mid * 0.79,
    },
  ];

  return (
    <>
      {/* =====================================
          RESULTADO DA ESTIMATIVA
         ===================================== */}

      <div className="rounded-2xl border border-accent/30 bg-background p-6 shadow-sm">

        {/* CABEÇALHO */}
        <div className="mb-6 flex items-start justify-between gap-3">
          <div>
            <p className="mb-1 text-xs font-semibold tracking-wider text-accent uppercase">
              Simulação de valor
            </p>

            <p className="text-sm text-primary/65">
              {property.type} ·{" "}
              {property.typology} ·{" "}
              {property.zone}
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

      {/* =====================================
          EXEMPLOS COMPARATIVOS
         ===================================== */}

      <div className="rounded-2xl border border-primary/10 bg-surface/35 p-5">

        <p className="mb-3 text-xs font-semibold tracking-wider text-primary/55 uppercase">
          Exemplos comparativos simulados
        </p>

        <div className="space-y-3">
          {simulatedComparisons.map((item, index) => (
            <div
              key={index}
              className="flex items-center justify-between gap-3 text-sm"
            >
              <p className="text-xs text-primary/75">
                {item.desc} · {property.zone}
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
    </>
  );
}
