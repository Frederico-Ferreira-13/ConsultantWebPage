
import { useState } from "react";
import type { FormEvent } from "react";

// ==========================================
// TIPOS
// ==========================================

type AboutTab = "ask" | "quiz";

type QuizStep = 1 | 2 | 3 | 4;

type QuizField = "tipo" | "orcamento";

interface QuizData {
  tipo: string;
  orcamento: string;
  zona: string;
  email: string;
}

// ==========================================
// OPÇÕES DO QUESTIONÁRIO
// ==========================================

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

// ==========================================
// ESTADO INICIAL
// ==========================================

const INITIAL_QUIZ_DATA: QuizData = {
  tipo: "",
  orcamento: "",
  zona: "",
  email: "",
};

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

/**
 * Página pública de apresentação
 * do consultor imobiliário.
 *
 * Inclui:
 * - Apresentação profissional.
 * - Indicadores demonstrativos.
 * - Perguntas rápidas.
 * - Questionário de preferências.
 *
 * Identidade visual:
 * Pedro Fernandes Real Estate.
 */
export default function AboutMe() {

  // ========================================
  // ESTADOS
  // ========================================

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

  // ========================================
  // SELECIONAR OPÇÃO DO QUIZ
  // ========================================

  /**
   * Guarda a opção escolhida
   * e avança para a etapa seguinte.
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

  // ========================================
  // REINICIAR QUESTIONÁRIO
  // ========================================

  const resetQuiz = (): void => {
    setQuizData({
      ...INITIAL_QUIZ_DATA,
    });

    setQuizStep(1);
  };

  // ========================================
  // SUBMETER QUESTIONÁRIO
  // ========================================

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

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <section className="relative flex min-h-screen items-center overflow-hidden bg-background px-6 pt-32 pb-24 text-primary md:px-12">

      {/* =====================================
          ELEMENTOS DECORATIVOS DE FUNDO
         ===================================== */}

      <div className="pointer-events-none absolute top-1/4 -left-32 h-96 w-96 rounded-full bg-accent/5 blur-3xl" />

      <div className="pointer-events-none absolute right-0 bottom-1/4 h-96 w-96 rounded-full bg-surface/40 blur-3xl" />

      {/* =====================================
          CONTEÚDO PRINCIPAL
         ===================================== */}

      <div className="relative z-10 mx-auto grid w-full max-w-6xl grid-cols-1 items-center gap-12 lg:grid-cols-12">

        {/* ===================================
            COLUNA ESQUERDA
            APRESENTAÇÃO DO CONSULTOR
           =================================== */}

        <div className="space-y-6 lg:col-span-5">

          {/* IDENTIFICAÇÃO */}
          <div className="inline-flex items-center gap-2 rounded-full border border-accent/25 bg-accent/10 px-4 py-2 text-xs font-semibold tracking-widest text-accent uppercase">

            <span
              aria-hidden="true"
              className="text-accent"
            >
              ✦
            </span>

            <span>O Consultor</span>
          </div>

          {/* =================================
              TÍTULO PRINCIPAL
             ================================= */}

          <h1 className="text-4xl leading-tight font-black tracking-tight text-primary md:text-5xl">

            Estratégia Humana.

            <span className="mt-1 block text-accent">
              Performance Digital.
            </span>
          </h1>

          {/* =================================
              TEXTO DE APRESENTAÇÃO
             ================================= */}

          <p className="max-w-lg text-base leading-relaxed text-primary/65">
            O mercado imobiliário mudou.
            Esqueça os panfletos na caixa do
            correio e as abordagens antigas.
            Utilizo análise de dados,
            marketing preditivo e tecnologia
            para posicionar o seu imóvel à
            frente dos compradores certos.
          </p>

          {/* =================================
              SEPARADOR DECORATIVO
             ================================= */}

          <div className="h-1 w-16 rounded-full bg-accent" />

          {/* =================================
              INDICADORES
             ================================= */}

          <div className="grid grid-cols-3 gap-4 border-t border-primary/10 pt-6">

            {/* VALOR TRANSACIONADO */}
            <div>
              <p className="text-2xl font-black tracking-tight text-primary">
                +45M€
              </p>

              <p className="mt-2 text-[10px] font-semibold tracking-wide text-primary/50 uppercase">
                Transacionados
              </p>
            </div>

            {/* TEMPO MÉDIO DE VENDA */}
            <div>
              <p className="text-2xl font-black tracking-tight text-accent">
                18 Dias
              </p>

              <p className="mt-2 text-[10px] font-semibold tracking-wide text-primary/50 uppercase">
                Média de Venda
              </p>
            </div>

            {/* SATISFAÇÃO DOS CLIENTES */}
            <div>
              <p className="text-2xl font-black tracking-tight text-primary">
                98%
              </p>

              <p className="mt-2 text-[10px] font-semibold tracking-wide text-primary/50 uppercase">
                Clientes Felizes
              </p>
            </div>
          </div>

          {/* =================================
              AVISO SOBRE OS INDICADORES
             ================================= */}

          <p className="text-[11px] leading-relaxed text-primary/45">
            Indicadores demonstrativos.
            Substituir por métricas reais
            e verificadas antes da publicação.
          </p>
        </div>

        {/* ===================================
            COLUNA DIREITA
            PAINEL INTERATIVO
           =================================== */}

        <div className="rounded-3xl border border-primary/10 bg-background p-6 shadow-xl shadow-primary/5 md:p-8 lg:col-span-7">

          {/* =================================
              NAVEGAÇÃO DAS ABAS
             ================================= */}

          <div
            className="mb-7 flex flex-wrap gap-6 border-b border-primary/10"
            aria-label="Funcionalidades disponíveis"
          >

            {/* =================================
                ABA PERGUNTAS RÁPIDAS
               ================================= */}

            <button
              type="button"
              onClick={() =>
                setActiveTab("ask")
              }
              aria-pressed={
                activeTab === "ask"
              }
              className={`relative pb-4 text-sm font-semibold transition-colors duration-300 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent ${
                activeTab === "ask"
                  ? "text-primary"
                  : "text-primary/45 hover:text-accent"
              }`}
            >
              Perguntas Rápidas

              {activeTab === "ask" && (
                <div className="absolute bottom-0 left-0 h-0.5 w-full rounded-full bg-accent" />
              )}
            </button>

            {/* =================================
                ABA QUESTIONÁRIO
               ================================= */}

            <button
              type="button"
              onClick={() =>
                setActiveTab("quiz")
              }
              aria-pressed={
                activeTab === "quiz"
              }
              className={`relative pb-4 text-sm font-semibold transition-colors duration-300 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent ${
                activeTab === "quiz"
                  ? "text-primary"
                  : "text-primary/45 hover:text-accent"
              }`}
            >
              Encontrar meu Imóvel (Quiz)

              {activeTab === "quiz" && (
                <div className="absolute bottom-0 left-0 h-0.5 w-full rounded-full bg-accent" />
              )}
            </button>
          </div>

          {/* =================================
              ABA 1 - PERGUNTAS RÁPIDAS
             ================================= */}

          {activeTab === "ask" && (
            <div className="animate-fadeIn space-y-5">

              {/* DESCRIÇÃO */}
              <div>
                <p className="text-sm leading-relaxed text-primary/65">
                  Tem alguma dúvida sobre impostos,
                  mais-valias ou o processo de
                  compra? Prepare a sua pergunta
                  para o consultor:
                </p>
              </div>

              {/* =================================
                  CAMPO DA PERGUNTA
                 ================================= */}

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
                  className="min-h-25 w-full resize-none rounded-2xl border border-primary/15 bg-surface/20 p-4 text-sm leading-relaxed text-primary placeholder:text-primary/35 transition-all duration-300 focus:border-accent focus:bg-background focus:ring-2 focus:ring-accent/10 focus:outline-none"
                />
              </div>

              {/* =================================
                  FUNCIONALIDADE PENDENTE
                 ================================= */}

              <button
                type="button"
                disabled
                title="O envio de perguntas ainda não está disponível"
                className="cursor-not-allowed rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white opacity-50 shadow-sm"
              >
                Enviar Pergunta para o Frederico
              </button>

              {/* =================================
                  AVISO SOBRE A API
                 ================================= */}

              <p className="text-xs leading-relaxed text-primary/50">
                O envio de perguntas estará
                disponível quando a integração
                com a API estiver concluída.
              </p>

              {/* =================================
                  PERGUNTAS FREQUENTES
                 ================================= */}

              <div className="space-y-3 border-t border-primary/10 pt-6">

                <p className="text-xs font-bold tracking-wider text-primary/55 uppercase">
                  Perguntas Frequentes
                </p>

                {/* PRIMEIRA PERGUNTA */}
                <div className="rounded-xl border border-primary/10 bg-surface/25 p-4 text-xs leading-relaxed text-primary/75 transition-colors duration-300 hover:border-accent/30 hover:bg-accent/5">

                  <span
                    className="mr-2"
                    aria-hidden="true"
                  >
                    💡
                  </span>

                  <span className="font-semibold">
                    Quanto tempo demora em média
                    a avaliação do meu imóvel?
                  </span>
                </div>

                {/* SEGUNDA PERGUNTA */}
                <div className="rounded-xl border border-primary/10 bg-surface/25 p-4 text-xs leading-relaxed text-primary/75 transition-colors duration-300 hover:border-accent/30 hover:bg-accent/5">

                  <span
                    className="mr-2"
                    aria-hidden="true"
                  >
                    💼
                  </span>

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

              {/* =================================
                  CABEÇALHO DO QUIZ
                 ================================= */}

              <div>

                <div className="mb-6 flex items-center justify-between gap-4">

                  {/* PROGRESSO */}
                  <span className="text-xs font-bold tracking-widest text-accent uppercase">
                    {quizStep <= 3
                      ? `Passo ${quizStep} de 3`
                      : "Concluído"}
                  </span>

                  {/* REINICIAR QUESTIONÁRIO */}
                  {quizStep > 1 && (
                    <button
                      type="button"
                      onClick={resetQuiz}
                      className="text-xs font-medium text-primary/50 underline decoration-primary/20 underline-offset-4 transition-colors duration-300 hover:text-accent"
                    >
                      Reiniciar
                    </button>
                  )}
                </div>

                {/* =================================
                    INDICADOR VISUAL DE PROGRESSO
                   ================================= */}

                {quizStep <= 3 && (
                  <div
                    className="mb-7 h-1.5 overflow-hidden rounded-full bg-surface/70"
                    role="progressbar"
                    aria-label="Progresso do questionário"
                    aria-valuenow={quizStep}
                    aria-valuemin={1}
                    aria-valuemax={3}
                  >
                    <div
                      className="h-full rounded-full bg-accent transition-all duration-500"
                      style={{
                        width: `${(quizStep / 3) * 100}%`,
                      }}
                    />
                  </div>
                )}

                {/* =================================
                    PASSO 1 - TIPO DE IMÓVEL
                   ================================= */}

                {quizStep === 1 && (
                  <div className="space-y-5">

                    {/* TÍTULO */}
                    <h2 className="text-lg font-bold leading-snug text-primary">
                      O que está à procura
                      de comprar ou investir?
                    </h2>

                    {/* OPÇÕES */}
                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">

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
                            className="rounded-xl border border-primary/10 bg-surface/25 p-4 text-left text-sm font-medium text-primary/75 shadow-sm transition-all duration-300 hover:-translate-y-0.5 hover:border-accent/50 hover:bg-accent/10 hover:text-primary focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
                          >
                            {tipo}
                          </button>
                        )
                      )}
                    </div>
                  </div>
                )}

                {/* =================================
                    PASSO 2 - ORÇAMENTO
                   ================================= */}

                {quizStep === 2 && (
                  <div className="space-y-5">

                    {/* TÍTULO */}
                    <h2 className="text-lg font-bold leading-snug text-primary">
                      Qual é o orçamento
                      estimado para esta operação?
                    </h2>

                    {/* OPÇÕES */}
                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">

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
                            className="rounded-xl border border-primary/10 bg-surface/25 p-4 text-left text-sm font-medium text-primary/75 shadow-sm transition-all duration-300 hover:-translate-y-0.5 hover:border-accent/50 hover:bg-accent/10 hover:text-primary focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
                          >
                            {orcamento}
                          </button>
                        )
                      )}
                    </div>
                  </div>
                )}

                {/* =================================
                    PASSO 3 - CONTACTO
                   ================================= */}

                {quizStep === 3 && (
                  <div className="space-y-5">

                    {/* TÍTULO */}
                    <h2 className="text-lg font-bold leading-snug text-primary">
                      Perfeito! Indique o seu
                      contacto para preparar
                      as preferências de procura.
                    </h2>

                    {/* FORMULÁRIO */}
                    <form
                      onSubmit={
                        handleQuizSubmit
                      }
                      className="space-y-4"
                    >

                      {/* EMAIL */}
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
                        className="w-full rounded-2xl border border-primary/15 bg-surface/20 p-4 text-sm text-primary placeholder:text-primary/35 transition-all duration-300 focus:border-accent focus:bg-background focus:ring-2 focus:ring-accent/10 focus:outline-none"
                      />

                      {/* SUBMETER */}
                      <button
                        type="submit"
                        className="w-full rounded-xl bg-accent py-3.5 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
                      >
                        Ver resumo das preferências
                      </button>
                    </form>

                    {/* AVISO */}
                    <p className="text-xs leading-relaxed text-primary/50">
                      Esta versão apresenta
                      apenas um resumo local.
                      Os dados ainda não são
                      enviados para a plataforma.
                    </p>
                  </div>
                )}

                {/* =================================
                    PASSO 4 - RESUMO
                   ================================= */}

                {quizStep === 4 && (
                  <div className="space-y-5 py-4">

                    {/* ÍCONE DE SUCESSO */}
                    <div className="mx-auto flex h-14 w-14 items-center justify-center rounded-full border border-emerald-200 bg-emerald-50 text-2xl text-emerald-600">
                      ✓
                    </div>

                    {/* TÍTULO */}
                    <h2 className="text-center text-xl font-bold text-emerald-700">
                      Preferências definidas!
                    </h2>

                    {/* DESCRIÇÃO */}
                    <p className="text-center text-sm leading-relaxed text-primary/65">
                      Este é o resumo das
                      suas preferências imobiliárias.
                    </p>

                    {/* =================================
                        RESUMO DAS PREFERÊNCIAS
                       ================================= */}

                    <div className="space-y-4 rounded-2xl border border-primary/10 bg-surface/25 p-5 text-sm">

                      {/* TIPO DE IMÓVEL */}
                      <div>
                        <p className="mb-1 text-xs text-primary/50">
                          Tipo de imóvel
                        </p>

                        <p className="font-semibold text-primary">
                          {quizData.tipo}
                        </p>
                      </div>

                      {/* SEPARADOR */}
                      <div className="border-t border-primary/10" />

                      {/* ORÇAMENTO */}
                      <div>
                        <p className="mb-1 text-xs text-primary/50">
                          Orçamento
                        </p>

                        <p className="font-semibold text-primary">
                          {quizData.orcamento}
                        </p>
                      </div>

                      {/* SEPARADOR */}
                      <div className="border-t border-primary/10" />

                      {/* EMAIL */}
                      <div>
                        <p className="mb-1 text-xs text-primary/50">
                          Email indicado
                        </p>

                        <p className="break-all font-semibold text-primary">
                          {quizData.email}
                        </p>
                      </div>
                    </div>

                    {/* AVISO SOBRE O BACKEND */}
                    <p className="text-center text-xs leading-relaxed text-primary/50">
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