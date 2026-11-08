
import { useState } from "react";
import type { FormEvent } from "react";

type AboutTab = "ask" | "quiz";

type QuizStep = 1 | 2 | 3 | 4;

type QuizField = "tipo" | "orcamento";

interface QuizData {
  tipo: string;
  orcamento: string;
  zona: string;
  email: string;
}

const PROPERTY_OPTIONS = [
  "Moradia Moderna",
  "Apartamento / Penthouse",
  "Terreno para Construção",
  "Investimento Comercial",
] as const;

const BUDGET_OPTIONS = [
  "Até 250.000€",
  "250.000€ a 500.000€",
  "500.000€ a 1M€",
  "Segmento de Luxo (+1M€)",
] as const;

const INITIAL_QUIZ_DATA: QuizData = {
  tipo: "",
  orcamento: "",
  zona: "",
  email: "",
};

export default function AboutMe() {

  const [activeTab, setActiveTab] =
    useState<AboutTab>("ask");

  const [question, setQuestion] =
    useState<string>("");

  const [quizStep, setQuizStep] =
    useState<QuizStep>(1);

  const [quizData, setQuizData] =
    useState<QuizData>({
      ...INITIAL_QUIZ_DATA,
    });

  /**
   * Guarda a opção escolhida e avança
   * para a etapa seguinte.
   */
  const handleQuizSelect = (
    field: QuizField,
    value: string
  ): void => {
    setQuizData((current) => ({
      ...current,
      [field]: value,
    }));

    setQuizStep((current) => {
      if (current === 1) return 2;
      if (current === 2) return 3;

      return current;
    });
  };

  const resetQuiz = (): void => {
    setQuizData({
      ...INITIAL_QUIZ_DATA,
    });

    setQuizStep(1);
  };

  /**
   * Apresenta um resumo local.
   *
   * Ainda não envia os dados à API.
   * O endpoint será integrado quando
   * confirmarmos o contrato do Backend.
   */
  const handleQuizSubmit = (
    event: FormEvent<HTMLFormElement>
  ): void => {
    event.preventDefault();

    if (
      !quizData.tipo ||
      !quizData.orcamento ||
      !quizData.email.trim()
    ) {
      return;
    }

    setQuizStep(4);
  };

  return (
    <section className="relative flex min-h-screen items-center overflow-hidden bg-slate-950 px-6 pt-32 pb-24 text-white md:px-12">

      {/* =====================================
          EFEITOS VISUAIS DE FUNDO
         ===================================== */}

      <div className="pointer-events-none absolute top-1/4 left-0 h-96 w-96 rounded-full bg-orange-500/10 blur-3xl" />

      <div className="pointer-events-none absolute right-0 bottom-1/4 h-96 w-96 rounded-full bg-blue-500/10 blur-3xl" />

      {/* =====================================
          CONTEÚDO
         ===================================== */}

      <div className="relative z-10 mx-auto grid w-full max-w-6xl grid-cols-1 items-center gap-12 lg:grid-cols-12">

        {/* ===================================
            COLUNA ESQUERDA
           =================================== */}

        <div className="space-y-6 lg:col-span-5">

          {/* IDENTIFICAÇÃO */}
          <div className="inline-flex items-center gap-2 rounded-full border border-white/10 bg-white/5 px-3 py-1 text-xs font-semibold tracking-widest text-orange-500 uppercase">
            <span>⚡ O Consultor</span>
          </div>

          {/* TÍTULO */}
          <h1 className="text-4xl leading-none font-black tracking-tight md:text-5xl">
            Estratégia Humana.
            <br />

            <span className="bg-linear-to-r from-orange-500 to-orange-400 bg-clip-text text-transparent">
              Performance Digital.
            </span>
          </h1>

          {/* APRESENTAÇÃO */}
          <p className="text-base leading-relaxed text-slate-400">
            O mercado imobiliário mudou.
            Esqueça os panfletos na caixa do
            correio e as abordagens antigas.
            Utilizo análise de dados,
            marketing preditivo e tecnologia
            para posicionar o seu imóvel à
            frente dos compradores certos.
          </p>

          {/* MÉTRICAS */}
          <div className="grid grid-cols-3 gap-4 border-t border-white/10 pt-4">

            <div>
              <p className="text-2xl font-black text-white">
                +45M€
              </p>

              <p className="mt-1 text-xs font-medium text-slate-500 uppercase">
                Transacionados
              </p>
            </div>

            <div>
              <p className="text-2xl font-black text-orange-500">
                18 Dias
              </p>

              <p className="mt-1 text-xs font-medium text-slate-500 uppercase">
                Média de Venda
              </p>
            </div>

            <div>
              <p className="text-2xl font-black text-white">
                98%
              </p>

              <p className="mt-1 text-xs font-medium text-slate-500 uppercase">
                Clientes Felizes
              </p>
            </div>
          </div>

          <p className="text-[11px] text-slate-600">
            Indicadores demonstrativos.
            Substituir por métricas reais
            e verificadas antes da publicação.
          </p>
        </div>

        {/* ===================================
            COLUNA DIREITA
           =================================== */}

        <div className="rounded-3xl border border-white/10 bg-slate-900/60 p-6 shadow-2xl backdrop-blur-md md:p-8 lg:col-span-7">

          {/* =================================
              NAVEGAÇÃO DAS ABAS
             ================================= */}

          <div
            className="mb-6 flex gap-4 border-b border-white/5"
            aria-label="Funcionalidades disponíveis"
          >

            {/* PERGUNTAS */}
            <button
              type="button"
              onClick={() =>
                setActiveTab("ask")
              }
              aria-pressed={
                activeTab === "ask"
              }
              className={`relative pb-3 text-sm font-semibold transition-all ${
                activeTab === "ask"
                  ? "text-white"
                  : "text-slate-500 hover:text-slate-300"
              }`}
            >
              Perguntas Rápidas

              {activeTab === "ask" && (
                <div className="absolute bottom-0 left-0 h-0.5 w-full bg-orange-500" />
              )}
            </button>

            {/* QUESTIONÁRIO */}
            <button
              type="button"
              onClick={() =>
                setActiveTab("quiz")
              }
              aria-pressed={
                activeTab === "quiz"
              }
              className={`relative pb-3 text-sm font-semibold transition-all ${
                activeTab === "quiz"
                  ? "text-white"
                  : "text-slate-500 hover:text-slate-300"
              }`}
            >
              Encontrar meu Imóvel (Quiz)

              {activeTab === "quiz" && (
                <div className="absolute bottom-0 left-0 h-0.5 w-full bg-orange-500" />
              )}
            </button>
          </div>

          {/* =================================
              ABA 1 - PERGUNTAS RÁPIDAS
             ================================= */}

          {activeTab === "ask" && (
            <div className="animate-fadeIn space-y-4">

              <p className="text-sm text-slate-400">
                Tem alguma dúvida sobre impostos,
                mais-valias ou o processo de
                compra? Prepare a sua pergunta
                para o consultor:
              </p>

              {/* PERGUNTA */}
              <div className="relative">
                <textarea
                  value={question}
                  onChange={(event) =>
                    setQuestion(
                      event.target.value
                    )
                  }
                  placeholder="Ex: Como funcionam as mais-valias na venda de habitação própria?"
                  aria-label="A sua pergunta"
                  rows={4}
                  className="min-h-25 w-full resize-none rounded-2xl border border-white/10 bg-slate-950 p-4 text-sm text-white placeholder-slate-600 transition-colors focus:border-orange-500 focus:outline-none"
                />
              </div>

              {/* FUNCIONALIDADE PENDENTE */}
              <button
                type="button"
                disabled
                title="O envio de perguntas ainda não está disponível"
                className="cursor-not-allowed rounded-xl bg-orange-500 px-6 py-3 text-sm font-semibold text-white opacity-50 shadow-lg shadow-orange-500/10"
              >
                Enviar Pergunta para o Frederico
              </button>

              <p className="text-xs text-slate-500">
                O envio de perguntas estará
                disponível quando a integração
                com a API estiver concluída.
              </p>

              {/* PERGUNTAS FREQUENTES */}
              <div className="space-y-3 border-t border-white/5 pt-4">

                <p className="text-xs font-bold tracking-wider text-slate-500 uppercase">
                  Perguntas Frequentes
                </p>

                <div className="rounded-xl border border-white/5 bg-white/5 p-3 text-xs text-slate-300">
                  💡{" "}
                  <span className="font-semibold">
                    Quanto tempo demora em média
                    a avaliação do meu imóvel?
                  </span>
                </div>

                <div className="rounded-xl border border-white/5 bg-white/5 p-3 text-xs text-slate-300">
                  💼{" "}
                  <span className="font-semibold">
                    Quais os documentos necessários
                    para colocar uma casa à venda?
                  </span>
                </div>
              </div>
            </div>
          )}

          {/* =================================
              ABA 2 - QUESTIONÁRIO
             ================================= */}

          {activeTab === "quiz" && (
            <div className="animate-fadeIn flex min-h-70 flex-col justify-between">

              {/* CABEÇALHO DO QUIZ */}
              <div>

                <div className="mb-4 flex items-center justify-between">
                  <span className="text-xs font-bold tracking-widest text-orange-500 uppercase">
                    {quizStep <= 3
                      ? `Passo ${quizStep} de 3`
                      : "Concluído"}
                  </span>

                  {quizStep > 1 && (
                    <button
                      type="button"
                      onClick={resetQuiz}
                      className="text-xs text-slate-500 underline hover:text-white"
                    >
                      Reiniciar
                    </button>
                  )}
                </div>

                {/* ===========================
                    PASSO 1 - TIPO DE IMÓVEL
                   =========================== */}

                {quizStep === 1 && (
                  <div className="space-y-3">

                    <h2 className="text-base font-bold">
                      O que está à procura
                      de comprar ou investir?
                    </h2>

                    <div className="grid grid-cols-2 gap-3">
                      {PROPERTY_OPTIONS.map(
                        (tipo) => (
                          <button
                            key={tipo}
                            type="button"
                            onClick={() =>
                              handleQuizSelect(
                                "tipo",
                                tipo
                              )
                            }
                            className="rounded-xl border border-white/10 bg-white/5 p-4 text-left text-sm font-medium transition-all hover:border-orange-500 hover:bg-orange-500/10"
                          >
                            {tipo}
                          </button>
                        )
                      )}
                    </div>
                  </div>
                )}

                {/* ===========================
                    PASSO 2 - ORÇAMENTO
                   =========================== */}

                {quizStep === 2 && (
                  <div className="space-y-3">

                    <h2 className="text-base font-bold">
                      Qual é o orçamento
                      estimado para esta operação?
                    </h2>

                    <div className="grid grid-cols-2 gap-3">
                      {BUDGET_OPTIONS.map(
                        (orcamento) => (
                          <button
                            key={orcamento}
                            type="button"
                            onClick={() =>
                              handleQuizSelect(
                                "orcamento",
                                orcamento
                              )
                            }
                            className="rounded-xl border border-white/10 bg-white/5 p-4 text-left text-sm font-medium transition-all hover:border-orange-500 hover:bg-orange-500/10"
                          >
                            {orcamento}
                          </button>
                        )
                      )}
                    </div>
                  </div>
                )}

                {/* ===========================
                    PASSO 3 - CONTACTO
                   =========================== */}

                {quizStep === 3 && (
                  <div className="space-y-4">

                    <h2 className="text-base font-bold">
                      Perfeito! Indique o seu
                      contacto para preparar
                      as preferências de procura.
                    </h2>

                    <form
                      onSubmit={
                        handleQuizSubmit
                      }
                      className="space-y-3"
                    >
                      <input
                        required
                        type="email"
                        autoComplete="email"
                        placeholder="O seu melhor email..."
                        aria-label="Email"
                        value={
                          quizData.email
                        }
                        onChange={(event) =>
                          setQuizData(
                            (current) => ({
                              ...current,
                              email:
                                event.target.value,
                            })
                          )
                        }
                        className="w-full rounded-2xl border border-white/10 bg-slate-950 p-4 text-sm text-white focus:border-orange-500 focus:outline-none"
                      />

                      <button
                        type="submit"
                        className="w-full rounded-xl bg-orange-500 py-3 font-semibold text-white transition-all hover:bg-orange-600"
                      >
                        Ver resumo das preferências
                      </button>
                    </form>

                    <p className="text-xs text-slate-500">
                      Esta versão apresenta
                      apenas um resumo local.
                      Os dados ainda não são
                      enviados para a plataforma.
                    </p>
                  </div>
                )}

                {/* ===========================
                    PASSO 4 - RESUMO
                   =========================== */}

                {quizStep === 4 && (
                  <div className="space-y-4 py-4">

                    <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-500/20 text-xl text-emerald-400">
                      ✓
                    </div>

                    <h2 className="text-center text-lg font-bold text-emerald-400">
                      Preferências definidas!
                    </h2>

                    <p className="text-center text-sm text-slate-400">
                      Este é o resumo das
                      suas preferências imobiliárias.
                    </p>

                    <div className="space-y-3 rounded-xl border border-white/10 bg-white/5 p-4 text-sm">

                      <div>
                        <p className="text-xs text-slate-500">
                          Tipo de imóvel
                        </p>

                        <p className="font-medium text-white">
                          {quizData.tipo}
                        </p>
                      </div>

                      <div>
                        <p className="text-xs text-slate-500">
                          Orçamento
                        </p>

                        <p className="font-medium text-white">
                          {quizData.orcamento}
                        </p>
                      </div>

                      <div>
                        <p className="text-xs text-slate-500">
                          Email indicado
                        </p>

                        <p className="break-all font-medium text-white">
                          {quizData.email}
                        </p>
                      </div>
                    </div>

                    <p className="text-center text-xs text-slate-500">
                      Ainda não foi criado
                      nenhum pedido no Backend
                      nem gerado um portfólio.
                    </p>
                  </div>
                )}
              </div>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}