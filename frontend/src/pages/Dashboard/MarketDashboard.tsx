import { useState } from "react";

import type {
  FormEvent,
  KeyboardEvent,
} from "react";

import { useAuth } from "../../context/useAuth";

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

  return (
    <div className="rounded-2xl bg-slate-950 p-6 text-white md:p-12">
      <div className="mx-auto max-w-5xl">

        {/* ===================================
            CABEÇALHO
           =================================== */}

        <header className="mb-10">
          <h1 className="mb-2 text-4xl font-black">
            Observatório de Mercado
          </h1>

          <p className="text-slate-400">
            Acompanhe a evolução do mercado
            imobiliário na sua zona.
          </p>

          <p className="mt-2 text-xs text-orange-400">
            Dados demonstrativos — ainda não
            representam valores reais de mercado.
          </p>
        </header>

        {/* ===================================
            SELETOR DE ZONA
           =================================== */}

        <section className="mb-8 flex items-center justify-between gap-4 rounded-2xl border border-white/10 bg-slate-900 p-6">

          {isEditing ? (
            <form
              onSubmit={handleZoneSubmit}
              className="flex w-full flex-wrap items-center gap-2"
            >
              <input
                type="text"
                value={draftZone}
                onChange={(event) =>
                  setDraftZone(event.target.value)
                }
                onKeyDown={handleZoneKeyDown}
                placeholder="Escreva a zona..."
                aria-label="Zona a monitorizar"
                autoFocus
                className="min-w-0 flex-1 rounded-lg border border-white/10 bg-slate-800 px-4 py-2 text-white outline-none focus:border-orange-500"
              />

              <button
                type="submit"
                disabled={
                  !draftZone.trim()
                }
                className="rounded-lg bg-orange-500 px-4 py-2 text-xs font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
              >
                Guardar
              </button>

              <button
                type="button"
                onClick={handleCancelEditing}
                className="rounded-lg bg-white/5 px-4 py-2 text-xs text-slate-300 transition-all hover:bg-white/10"
              >
                Cancelar
              </button>
            </form>
          ) : (
            <>
              <span className="font-bold">
                Zona monitorizada:{" "}
                <span className="text-orange-500">
                  {zone}
                </span>
              </span>

              <button
                type="button"
                onClick={handleStartEditing}
                className="shrink-0 rounded-lg bg-white/5 px-4 py-2 text-xs transition-all hover:bg-white/10"
              >
                Alterar zona
              </button>
            </>
          )}
        </section>

        {/* ===================================
            KPIs PRINCIPAIS
           =================================== */}

        <div className="mb-8 grid grid-cols-1 gap-6 md:grid-cols-3">

          {/* PREÇO MÉDIO */}
          <div className="rounded-2xl border border-white/10 bg-slate-900 p-6">
            <p className="mb-1 text-sm text-slate-500">
              Preço médio / m²
            </p>

            <p className="text-3xl font-black">
              {PRICE_FORMATTER.format(
                marketData.avgPrice
              )}{" "}
              €
            </p>
          </div>

          {/* VALORIZAÇÃO */}
          <div className="rounded-2xl border border-white/10 bg-slate-900 p-6">
            <p className="mb-1 text-sm text-slate-500">
              Valorização (semestral)
            </p>

            <p
              className={`text-3xl font-black ${
                marketData.variation >= 0
                  ? "text-emerald-500"
                  : "text-red-400"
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
          </div>

          {/* TRANSAÇÕES */}
          <div className="rounded-2xl border border-white/10 bg-slate-900 p-6">
            <p className="mb-1 text-sm text-slate-500">
              Transações na zona
            </p>

            <p className="text-3xl font-black text-orange-500">
              {marketData.volume}
            </p>
          </div>
        </div>

        {/* ===================================
            GRÁFICO DE EVOLUÇÃO
           =================================== */}

        <section className="rounded-2xl border border-white/10 bg-slate-900 p-8">
          <h2 className="mb-6 font-bold">
            Evolução do valor por m² nos últimos
            5 meses
          </h2>

          <div
            className="flex h-40 items-end gap-4"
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
                    className="flex h-full flex-1 flex-col items-center gap-2"
                  >
                    <div className="flex min-h-0 w-full flex-1 items-end">
                      <div
                        className="w-full rounded-t-lg bg-orange-500 transition-all"
                        style={{
                          height:
                            `${heightPercentage}%`,
                        }}
                        title={`${PRICE_FORMATTER.format(
                          value
                        )} €/m²`}
                      />
                    </div>

                    <span className="shrink-0 text-[10px] text-slate-500">
                      Mês {index + 1}
                    </span>
                  </div>
                );
              }
            )}
          </div>
        </section>
      </div>
    </div>
  );
}