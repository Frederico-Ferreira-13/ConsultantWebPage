import { useState } from "react";

import type {
  FormEvent,
  KeyboardEvent,
} from "react";

/**
 * Dados apresentados no Observatório
 * de Mercado.
 */
interface MarketData {
  avgPrice: number;
  variation: number;
  volume: number;
  history: number[];
}

// ==========================================
// CONSTANTES
// ==========================================

const DEFAULT_ZONE = "Selecione uma zona";

/**
 * Dados demonstrativos.
 *
 * Futuramente serão substituídos
 * pelos dados provenientes do Backend
 * ou de uma fonte de mercado imobiliário.
 */
const MARKET_DATA: MarketData = {
  avgPrice: 2450,
  variation: 3.2,
  volume: 142,
  history: [
    2200,
    2250,
    2300,
    2380,
    2450,
  ],
};

const PRICE_FORMATTER =
  new Intl.NumberFormat("pt-PT", {
    maximumFractionDigits: 0,
  });

const PERCENTAGE_FORMATTER =
  new Intl.NumberFormat("pt-PT", {
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
  });

// ==========================================
// MARKET DASHBOARD
// ==========================================

/**
 * Página do Observatório de Mercado.
 *
 * Apresenta:
 * - Zona monitorizada.
 * - Preço médio por m².
 * - Valorização semestral.
 * - Volume de transações.
 * - Evolução histórica dos preços.
 *
 * Os dados de mercado são demonstrativos
 * e a zona selecionada é mantida apenas
 * no estado local do componente.
 */
export default function MarketDashboard() {

  // ========================================
  // ESTADOS
  // ========================================

  const [zone, setZone] =
    useState<string>(DEFAULT_ZONE);

  const [draftZone, setDraftZone] =
    useState<string>("");

  const [isEditing, setIsEditing] =
    useState<boolean>(false);

  const marketData = MARKET_DATA;

  /**
   * Identifica o maior valor histórico
   * para normalizar a altura das barras.
   */
  const maxHistoryValue = Math.max(
    ...marketData.history,
    1
  );

  // ========================================
  // EDITAR ZONA
  // ========================================

  const handleStartEditing = (): void => {
    setDraftZone(
      zone === DEFAULT_ZONE ? "" : zone
    );

    setIsEditing(true);
  };

  /**
   * Guarda a zona selecionada
   * apenas no estado local.
   *
   * A persistência na base de dados
   * será implementada posteriormente.
   */
  const handleZoneChange = (
    newZone: string
  ): void => {
    const normalizedZone = newZone.trim();

    if (normalizedZone.length === 0) {
      setIsEditing(false);
      return;
    }

    setZone(normalizedZone);
    setIsEditing(false);
  };

  const handleCancelEditing = (): void => {
    setDraftZone("");
    setIsEditing(false);
  };

  const handleZoneSubmit = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    handleZoneChange(draftZone);
  };

  const handleZoneKeyDown = (
    event: KeyboardEvent<HTMLInputElement>
  ): void => {
    if (event.key === "Escape") {
      handleCancelEditing();
    }
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="rounded-2xl bg-background p-6 text-primary md:p-12">

      <div className="mx-auto max-w-5xl">

        {/* =====================================
            CABEÇALHO
           ===================================== */}

        <header className="mb-10">

          {/* IDENTIFICAÇÃO */}
          <span className="mb-3 inline-block text-xs font-bold tracking-widest text-accent uppercase">
            Inteligência Imobiliária
          </span>

          {/* TÍTULO */}
          <h1 className="mb-3 text-3xl font-black tracking-tight text-primary md:text-4xl">
            Observatório de Mercado
          </h1>

          {/* DESCRIÇÃO */}
          <p className="text-sm leading-relaxed text-primary/65 md:text-base">
            Acompanhe a evolução do mercado
            imobiliário na sua zona.
          </p>

          {/* AVISO DE DADOS DEMONSTRATIVOS */}
          <div className="mt-5 inline-flex items-start gap-2 rounded-xl border border-accent/25 bg-accent/5 px-4 py-3">

            <svg
              className="mt-0.5 h-4 w-4 shrink-0 text-accent"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth="1.5"
                d="M12 9v4m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"
              />
            </svg>

            <p className="text-xs leading-relaxed text-primary/70">
              Dados demonstrativos — ainda não
              representam valores reais de mercado.
            </p>
          </div>
        </header>

        {/* =====================================
            SELETOR DE ZONA
           ===================================== */}

        <section className="mb-8 rounded-2xl border border-primary/10 bg-surface/35 p-6 shadow-sm">

          {isEditing ? (
            // ===================================
            // FORMULÁRIO DE EDIÇÃO
            // ===================================

            <form
              onSubmit={handleZoneSubmit}
              className="flex w-full flex-wrap items-center gap-3"
            >
              {/* INPUT */}
              <input
                type="text"
                value={draftZone}
                onChange={(event) =>
                  setDraftZone(
                    event.target.value
                  )
                }
                onKeyDown={handleZoneKeyDown}
                placeholder="Escreva a zona..."
                aria-label="Zona a monitorizar"
                autoFocus
                className="min-w-0 flex-1 rounded-xl border border-primary/15 bg-background px-4 py-2.5 text-sm text-primary placeholder:text-primary/35 transition-colors duration-300 focus:border-accent focus:ring-1 focus:ring-accent/20 focus:outline-none"
              />

              {/* GUARDAR */}
              <button
                type="submit"
                disabled={!draftZone.trim()}
                className="rounded-xl bg-accent px-5 py-2.5 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
              >
                Guardar
              </button>

              {/* CANCELAR */}
              <button
                type="button"
                onClick={handleCancelEditing}
                className="rounded-xl border border-primary/15 bg-background px-5 py-2.5 text-sm font-medium text-primary/70 transition-colors duration-300 hover:border-accent/40 hover:text-accent"
              >
                Cancelar
              </button>
            </form>
          ) : (

            // ===================================
            // ZONA SELECIONADA
            // ===================================

            <div className="flex flex-wrap items-center justify-between gap-4">

              <div>
                <p className="mb-2 text-xs font-semibold tracking-wider text-primary/50 uppercase">
                  Zona monitorizada
                </p>

                <p className="text-lg font-bold text-primary">
                  {zone === DEFAULT_ZONE ? (
                    <span className="text-primary/45">
                      {zone}
                    </span>
                  ) : (
                    <span className="text-accent">
                      {zone}
                    </span>
                  )}
                </p>
              </div>

              {/* ALTERAR ZONA */}
              <button
                type="button"
                onClick={handleStartEditing}
                className="rounded-xl border border-accent/30 bg-accent/10 px-5 py-2.5 text-sm font-semibold text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white"
              >
                Alterar zona
              </button>
            </div>
          )}
        </section>

        {/* =====================================
            INDICADORES PRINCIPAIS
           ===================================== */}

        <div className="mb-8 grid grid-cols-1 gap-6 md:grid-cols-3">

          {/* =================================
              PREÇO MÉDIO
             ================================= */}

          <div className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/30 hover:shadow-md">

            <p className="mb-3 text-xs font-semibold tracking-wider text-primary/55 uppercase">
              Preço médio / m²
            </p>

            <p className="text-3xl font-black text-primary">
              {PRICE_FORMATTER.format(
                marketData.avgPrice
              )}{" "}
              €
            </p>

            <div className="mt-5 h-1 w-12 rounded-full bg-accent" />
          </div>

          {/* =================================
              VALORIZAÇÃO
             ================================= */}

          <div className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/30 hover:shadow-md">

            <p className="mb-3 text-xs font-semibold tracking-wider text-primary/55 uppercase">
              Valorização (semestral)
            </p>

            <p
              className={`text-3xl font-black ${
                marketData.variation >= 0
                  ? "text-emerald-600"
                  : "text-red-600"
              }`}
            >
              {marketData.variation > 0
                ? "+"
                : ""}

              {PERCENTAGE_FORMATTER.format(
                marketData.variation
              )}
              %
            </p>

            <div className="mt-5 h-1 w-12 rounded-full bg-accent" />
          </div>

          {/* =================================
              TRANSAÇÕES
             ================================= */}

          <div className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/30 hover:shadow-md">

            <p className="mb-3 text-xs font-semibold tracking-wider text-primary/55 uppercase">
              Transações na zona
            </p>

            <p className="text-3xl font-black text-accent">
              {marketData.volume}
            </p>

            <div className="mt-5 h-1 w-12 rounded-full bg-accent" />
          </div>
        </div>

        {/* =====================================
            GRÁFICO DE EVOLUÇÃO
           ===================================== */}

        <section className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm md:p-8">

          {/* CABEÇALHO */}
          <div className="mb-8">

            <span className="mb-2 block text-xs font-bold tracking-widest text-accent uppercase">
              Evolução dos preços
            </span>

            <h2 className="text-lg font-bold text-primary">
              Evolução do valor por m² nos últimos
              5 meses
            </h2>

            <p className="mt-2 text-xs text-primary/50">
              Valores ilustrativos em euros por
              metro quadrado.
            </p>
          </div>

          {/* =================================
              BARRAS DO GRÁFICO
             ================================= */}

          <div
            className="flex h-48 items-end gap-3 md:gap-6"
            role="img"
            aria-label="Gráfico demonstrativo da evolução do preço médio por metro quadrado"
          >
            {marketData.history.map(
              (value, index) => {
                const heightPercentage =
                  (value / maxHistoryValue) * 100;

                return (
                  <div
                    key={index}
                    className="group flex h-full flex-1 flex-col items-center gap-3"
                  >
                    {/* BARRA */}
                    <div className="flex min-h-0 w-full flex-1 items-end">
                      <div
                        className="relative w-full rounded-t-xl bg-accent/75 transition-all duration-300 group-hover:bg-accent"
                        style={{
                          height:
                            `${heightPercentage}%`,
                        }}
                        title={`${PRICE_FORMATTER.format(
                          value
                        )} €/m²`}
                      />
                    </div>

                    {/* MÊS */}
                    <span className="shrink-0 text-[11px] font-medium text-primary/55">
                      Mês {index + 1}
                    </span>
                  </div>
                );
              }
            )}
          </div>

          {/* SEPARADOR INFERIOR */}
          <div className="mt-5 border-t border-primary/10 pt-4">

            <p className="text-center text-xs text-primary/50">
              Evolução ilustrativa dos preços
              médios por m².
            </p>
          </div>
        </section>
      </div>
    </div>
  );
}