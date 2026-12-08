import type { FormEvent } from "react";

import {
  PROPERTY_TYPES,
  TYPOLOGIES,
  CONDITIONS,
} from "../../constants/marketStudyConstants";

import type {
  MarketStudyForm,
} from "../../types/evaluation";

// ==========================================
// PROPS
// ==========================================

interface PropertyDetailsStepProps {
  form: MarketStudyForm;
  propertyDataValid: boolean;
  onUpdateForm: (changes: Partial<MarketStudyForm>) => void;
  onSubmit: (event: FormEvent<HTMLFormElement>) => void;
}

// ==========================================
// COMPONENTE
// ==========================================

export default function PropertyDetailsStep({
  form,
  propertyDataValid,
  onUpdateForm,
  onSubmit,
}: PropertyDetailsStepProps) {
  return (
    <form
      onSubmit={onSubmit}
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
                  onUpdateForm({ type })
                }
                aria-pressed={form.type === type}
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
                    onUpdateForm({ typology })
                  }
                  aria-pressed={form.typology === typology}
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
                    onUpdateForm({ condition })
                  }
                  aria-pressed={form.condition === condition}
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
                onUpdateForm({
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
                onUpdateForm({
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
              onUpdateForm({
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
  );
}