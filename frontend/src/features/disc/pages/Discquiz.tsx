
import { useState } from "react";
import type { FormEvent } from "react";

import { API_BASE_URL as API_BASE } from "../../../config/api";

type DiscProfile = "D" | "I" | "S" | "C";
type QuizStep = "intro" | "quiz" | "result";

interface DiscOption {
  label: string;
  type: DiscProfile;
}

interface DiscQuestion {
  id: number;
  text: string;
  options: DiscOption[];
}

interface DiscProfileInfo {
  label: string;
  emoji: string;
  color: string;
  bg: string;
  border: string;
  tagline: string;
  description: string;
  howToWork: string;
  cta: string;
  ctaLink: string;
}

interface LeadForm {
  name: string;
  email: string;
  phone: string;
}

type DiscAnswers = Record<number, DiscProfile>;
type DiscScores = Record<DiscProfile, number>;

const DISC_TYPES: DiscProfile[] = ["D", "I", "S", "C"];

// ==========================================
// PERGUNTAS DO QUESTIONÁRIO
// ==========================================

const QUESTIONS: DiscQuestion[] = [
  {
    id: 1,
    text: "Quando enfrenta um obstáculo inesperado, a sua reação mais natural é:",
    options: [
      {
        label: "Agir imediatamente e encontrar uma solução rápida",
        type: "D",
      },
      {
        label: "Envolver outros para resolver o problema em conjunto",
        type: "I",
      },
      {
        label: "Manter a calma e seguir um processo estabelecido",
        type: "S",
      },
      {
        label: "Analisar os dados antes de tomar qualquer decisão",
        type: "C",
      },
    ],
  },
  {
    id: 2,
    text: "Na hora de tomar uma decisão importante (como comprar casa), prefere:",
    options: [
      {
        label: "Decidir rapidamente e avançar sem hesitação",
        type: "D",
      },
      {
        label: "Falar com pessoas de confiança e ouvir opiniões",
        type: "I",
      },
      {
        label: "Tomar tempo, pesar bem as opções antes de agir",
        type: "S",
      },
      {
        label: "Recolher toda a informação possível e comparar",
        type: "C",
      },
    ],
  },
  {
    id: 3,
    text: "Num processo de negociação, tende a priorizar:",
    options: [
      {
        label: "Obter o melhor resultado possível, mesmo que exija firmeza",
        type: "D",
      },
      {
        label: "Que todas as partes saiam satisfeitas e a relação seja boa",
        type: "I",
      },
      {
        label: "Estabilidade e garantir que não há riscos desnecessários",
        type: "S",
      },
      {
        label: "Que tudo seja justo, documentado e dentro das regras",
        type: "C",
      },
    ],
  },
  {
    id: 4,
    text: "Quando pensa no imóvel ideal, o que pesa mais na sua decisão?",
    options: [
      {
        label: "O potencial de valorização e o retorno do investimento",
        type: "D",
      },
      {
        label: "O ambiente, o bairro e a qualidade de vida para a família",
        type: "I",
      },
      {
        label: "A segurança, a estabilidade e um sítio para criar raízes",
        type: "S",
      },
      {
        label: "As características técnicas, a documentação e o preço justo",
        type: "C",
      },
    ],
  },
  {
    id: 5,
    text: "Como prefere receber informação sobre imóveis?",
    options: [
      {
        label: "Um resumo direto com os pontos mais importantes",
        type: "D",
      },
      {
        label: "Uma conversa presencial com histórias e contexto",
        type: "I",
      },
      {
        label: "Relatórios detalhados enviados com antecedência para analisar",
        type: "S",
      },
      {
        label: "Dados, comparações, estatísticas e toda a documentação",
        type: "C",
      },
    ],
  },
  {
    id: 6,
    text: "Quando visita um imóvel, o que lhe desperta mais atenção imediatamente?",
    options: [
      {
        label: "O potencial de transformação e o que pode ser feito",
        type: "D",
      },
      {
        label: "A energia do espaço e se consegue imaginar a sua vida lá",
        type: "I",
      },
      {
        label: "O estado de conservação e a solidez da construção",
        type: "S",
      },
      {
        label: "Os acabamentos, medidas, orientação solar e anomalias",
        type: "C",
      },
    ],
  },
  {
    id: 7,
    text: "Qual das seguintes afirmações descreve melhor a sua relação com o dinheiro?",
    options: [
      {
        label: "Invisto com confiança quando vejo uma boa oportunidade",
        type: "D",
      },
      {
        label: "O dinheiro é importante, mas a felicidade da família vem primeiro",
        type: "I",
      },
      {
        label: "Prefiro ser conservador e garantir sempre uma reserva de segurança",
        type: "S",
      },
      {
        label: "Analiso tudo ao detalhe antes de comprometer qualquer valor",
        type: "C",
      },
    ],
  },
  {
    id: 8,
    text: "Como descreveria a sua comunicação com o consultor ideal?",
    options: [
      {
        label: "Direto, eficiente, sem rodeios — o meu tempo é valioso",
        type: "D",
      },
      {
        label: "Aberto e caloroso — quero sentir que me conhece como pessoa",
        type: "I",
      },
      {
        label: "Paciente e consistente — prefiro acompanhamento regular e sem pressão",
        type: "S",
      },
      {
        label: "Preciso e profissional — quero respostas concretas e documentadas",
        type: "C",
      },
    ],
  },
  {
    id: 9,
    text: "O que mais o incomoda num processo de compra ou venda?",
    options: [
      {
        label: "Processos lentos, burocracia e falta de decisão",
        type: "D",
      },
      {
        label: "Falta de comunicação ou sentir que não sou ouvido",
        type: "I",
      },
      {
        label: "Mudanças de última hora e pressão para decidir rapidamente",
        type: "S",
      },
      {
        label: "Informação incompleta, erros ou falta de transparência",
        type: "C",
      },
    ],
  },
  {
    id: 10,
    text: "Ao longo do processo imobiliário, o que mais valoriza no consultor?",
    options: [
      {
        label: "Resultados concretos e capacidade de negociação",
        type: "D",
      },
      {
        label: "Empatia, entusiasmo e capacidade de criar confiança",
        type: "I",
      },
      {
        label: "Fiabilidade, paciência e acompanhamento personalizado",
        type: "S",
      },
      {
        label: "Conhecimento técnico, rigor e transparência total",
        type: "C",
      },
    ],
  },
  {
    id: 11,
    text: "Quando um negócio não corre como esperado, como reage?",
    options: [
      {
        label: "Parto para o próximo — não fico preso no passado",
        type: "D",
      },
      {
        label: "Preciso de falar sobre isso e perceber o que correu mal",
        type: "I",
      },
      {
        label: "Fico afetado mas processo com calma e sigo em frente",
        type: "S",
      },
      {
        label: "Analiso o que aconteceu ao detalhe para não repetir o erro",
        type: "C",
      },
    ],
  },
  {
    id: 12,
    text: "O que o faria avançar rapidamente numa decisão de compra?",
    options: [
      {
        label: "Sentir que é uma oportunidade única que não posso perder",
        type: "D",
      },
      {
        label: "Sentir que o consultor acredita genuinamente que é a escolha certa",
        type: "I",
      },
      {
        label: "Ter tempo para refletir e sentir segurança total na decisão",
        type: "S",
      },
      {
        label: "Ter todos os dados confirmados e as condições claras",
        type: "C",
      },
    ],
  },
];

// ==========================================
// PERFIS DISC
// ==========================================

const PROFILES: Record<DiscProfile, DiscProfileInfo> = {
  D: {
    label: "Dominante",
    emoji: "🦁",
    color: "#E54040",
    bg: "#FEF2F2",
    border: "#FECACA",
    tagline:
      "Orientado para resultados. Decide rápido, quer o melhor negócio.",
    description:
      "É uma pessoa de ação — analisa rapidamente e toma decisões com confiança. Valoriza eficiência e espera que o consultor seja direto, competente e focado em resultados. Não gosta de perder tempo com detalhes irrelevantes.",
    howToWork:
      "O Frederico vai preparar uma seleção focada de imóveis com alto potencial, apresentar dados de forma clara e objetiva, e garantir que o processo de negociação é conduzido com firmeza e sem burocracia desnecessária.",
    cta: "Ver imóveis de alto potencial",
    ctaLink: "/imoveis?filter=featured",
  },
  I: {
    label: "Influente",
    emoji: "🌟",
    color: "#F59E0B",
    bg: "#FFFBEB",
    border: "#FDE68A",
    tagline:
      'Movido pelas emoções e pela ligação humana. O imóvel tem de "falar".',
    description:
      "Para si, comprar casa é uma experiência emocional e social. O imóvel tem de criar uma ligação imediata — a energia do espaço, a visão de como a sua vida ali vai ser. A relação com o consultor é tão importante quanto o próprio imóvel.",
    howToWork:
      "O Frederico vai criar uma experiência de procura personalizada, ouvir a sua visão de vida e ajudá-lo a imaginar o futuro em cada espaço. O foco é na conexão humana e na construção de confiança ao longo do processo.",
    cta: "Contar a minha história ao Frederico",
    ctaLink: "/sobre",
  },
  S: {
    label: "Estável",
    emoji: "🏡",
    color: "#10B981",
    bg: "#F0FDF4",
    border: "#A7F3D0",
    tagline:
      "Segurança em primeiro lugar. Quer criar raízes com tranquilidade.",
    description:
      "Valoriza a estabilidade e a segurança acima de tudo. Não gosta de pressão e prefere tomar decisões bem pensadas. Para si, a casa é um porto seguro — um lugar para criar raízes e viver com tranquilidade. Aprecia um consultor paciente e de confiança.",
    howToWork:
      "O Frederico vai acompanhá-lo ao seu ritmo, sem pressas nem pressão. Vai garantir que tem toda a informação necessária, explicar cada passo do processo e estar disponível sempre que precisar de esclarecer alguma dúvida.",
    cta: "Começar um processo sem pressão",
    ctaLink: "/avaliacao",
  },
  C: {
    label: "Conscencioso",
    emoji: "🔬",
    color: "#6366F1",
    bg: "#EEF2FF",
    border: "#C7D2FE",
    tagline:
      "Analítico e rigoroso. Quer dados, factos e total transparência.",
    description:
      "Antes de decidir, precisa de ter todos os dados. Analisa documentação, compara preços, verifica condições técnicas e não avança sem ter certezas. Valoriza um consultor rigoroso, transparente e que apresenta informação completa e verificada.",
    howToWork:
      "O Frederico vai preparar relatórios detalhados com análise comparativa de mercado, documentação completa de cada imóvel e um processo totalmente transparente — para que tome a sua decisão com total confiança e sem surpresas.",
    cta: "Pedir estudo de mercado detalhado",
    ctaLink: "/avaliacao",
  },
};

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

function shuffleOptions(
  options: DiscOption[]
): DiscOption[] {
  const shuffled = [...options];

  for (let i = shuffled.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));

    [shuffled[i], shuffled[j]] = [
      shuffled[j],
      shuffled[i],
    ];
  }

  return shuffled;
}

function calculateScores(
  answers: DiscAnswers
): DiscScores {
  const scores: DiscScores = {
    D: 0,
    I: 0,
    S: 0,
    C: 0,
  };

  Object.values(answers).forEach((type) => {
    scores[type] += 1;
  });

  return scores;
}

function calculateProfile(
  scores: DiscScores
): DiscProfile {
  return DISC_TYPES.reduce(
    (highest, current) =>
      scores[current] > scores[highest]
        ? current
        : highest,
    DISC_TYPES[0]
  );
}

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

export default function DiscQuiz() {
  const [step, setStep] =
    useState<QuizStep>("intro");

  const [currentQ, setCurrentQ] =
    useState<number>(0);

  const [answers, setAnswers] =
    useState<DiscAnswers>({});

  const [shuffled, setShuffled] =
    useState<DiscQuestion[]>(() =>
      QUESTIONS.map((question) => ({
        ...question,
        options: shuffleOptions(question.options),
      }))
    );

  const [leadForm, setLeadForm] =
    useState<LeadForm>({
      name: "",
      email: "",
      phone: "",
    });

  const [submitted, setSubmitted] =
    useState<boolean>(false);

  const [submitting, setSubmitting] =
    useState<boolean>(false);

  const [submitError, setSubmitError] =
    useState<string>("");

  const progress = Math.round(
    (currentQ / QUESTIONS.length) * 100
  );

  const scores = calculateScores(answers);
  const profileKey = calculateProfile(scores);
  const profile = PROFILES[profileKey];

  const answeredCount = Object.keys(answers).length;
  const hasCompletedQuiz =
    answeredCount === QUESTIONS.length;

  // ========================================
  // RESPONDER A UMA PERGUNTA
  // ========================================

  function handleAnswer(type: DiscProfile): void {
    const nextAnswers: DiscAnswers = {
      ...answers,
      [currentQ]: type,
    };

    setAnswers(nextAnswers);

    if (currentQ + 1 < QUESTIONS.length) {
      setCurrentQ((current) => current + 1);
    } else {
      setStep("result");
    }
  }

  function handlePreviousQuestion(): void {
    if (currentQ > 0) {
      setCurrentQ((current) => current - 1);
    }
  }

  // ========================================
  // REINICIAR TESTE
  // ========================================

  function handleRestart(): void {
    setStep("intro");
    setCurrentQ(0);
    setAnswers({});

    setLeadForm({
      name: "",
      email: "",
      phone: "",
    });

    setSubmitted(false);
    setSubmitting(false);
    setSubmitError("");

    setShuffled(
      QUESTIONS.map((question) => ({
        ...question,
        options: shuffleOptions(question.options),
      }))
    );
  }

  // ========================================
  // ENVIAR RESULTADO
  // ========================================

  async function handleLeadSubmit(
    event: FormEvent<HTMLFormElement>
  ): Promise<void> {
    event.preventDefault();

    if (
      submitting ||
      submitted ||
      !hasCompletedQuiz
    ) {
      return;
    }

    setSubmitError("");
    setSubmitting(true);

    try {
      const message =
        `Resultado do teste DISC: ` +
        `Perfil ${profile.label} (${profileKey}). ` +
        profile.tagline;

      const response = await fetch(
        `${API_BASE}/leads`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            realEstateId: null,
            consultantId: null,
            clientName: leadForm.name.trim(),
            email: leadForm.email.trim(),
            phone: leadForm.phone.trim(),
            message,
          }),
        }
      );

      if (!response.ok) {
        const errorText = await response.text();

        throw new Error(
          errorText ||
            "Não foi possível enviar o seu perfil. Tente novamente."
        );
      }

      setSubmitted(true);
    } catch (error: unknown) {
      console.error(
        "Erro ao enviar perfil DISC:",
        error
      );

      setSubmitError(
        error instanceof Error
          ? error.message
          : "Não foi possível enviar o seu perfil. Tente novamente."
      );
    } finally {
      setSubmitting(false);
    }
  }

  // ==========================================
  // ECRÃ DE INTRODUÇÃO
  // ==========================================

  if (step === "intro") {
    return (
      <div className="min-h-screen bg-background px-6 pt-16 pb-20 text-primary">
        <div className="mx-auto max-w-3xl space-y-8 text-center">

          {/* IDENTIFICAÇÃO */}
          <div className="inline-flex items-center gap-2 rounded-full border border-accent/30 bg-accent/10 px-4 py-2 text-xs font-semibold tracking-widest text-accent uppercase">
            ✦ Descubra o seu perfil
          </div>

          {/* TÍTULO */}
          <h1 className="text-4xl leading-tight font-black tracking-tight text-primary md:text-5xl">
            Que tipo de
            <span className="block text-accent">
              comprador é você?
            </span>
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mx-auto max-w-xl text-lg leading-relaxed text-primary/65">
            12 perguntas. 3 minutos. Um perfil
            que ajuda o Frederico a trabalhar
            exatamente como você precisa — e
            a encontrar o imóvel certo mais
            depressa.
          </p>

          {/* PERFIS DISC */}
          <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
            {DISC_TYPES.map((key) => {
              const item = PROFILES[key];

              return (
                <div
                  key={key}
                  className="space-y-3 rounded-2xl border border-primary/10 bg-surface/35 p-5 text-center shadow-sm transition-all duration-300 hover:-translate-y-1 hover:border-accent/35 hover:shadow-md"
                >
                  <div className="text-3xl">
                    {item.emoji}
                  </div>

                  <p className="text-xs font-bold tracking-wider text-primary uppercase">
                    {item.label}
                  </p>

                  <p className="text-xs leading-relaxed text-primary/60">
                    {item.tagline.split(".")[0]}
                  </p>
                </div>
              );
            })}
          </div>

          {/* INICIAR */}
          <button
            type="button"
            onClick={() => setStep("quiz")}
            className="rounded-2xl bg-accent px-10 py-4 text-base font-bold text-white shadow-lg shadow-accent/15 transition-all duration-300 hover:bg-primary active:scale-95"
          >
            Iniciar o teste →
          </button>

          <p className="text-xs text-primary/45">
            100% gratuito · Sem registo ·
            Resultado imediato
          </p>
        </div>
      </div>
    );
  }

  // ==========================================
  // ECRÃ DO QUESTIONÁRIO
  // ==========================================

  if (step === "quiz") {
    const question = shuffled[currentQ];

    if (!question) {
      return null;
    }

    return (
      <div className="min-h-screen bg-background px-6 pt-16 pb-20 text-primary">
        <div className="mx-auto max-w-2xl">

          {/* PROGRESSO */}
          <div className="mb-10">
            <div className="mb-3 flex justify-between text-xs font-medium text-primary/55">
              <span>
                Pergunta {currentQ + 1} de{" "}
                {QUESTIONS.length}
              </span>

              <span className="font-semibold text-accent">
                {progress}%
              </span>
            </div>

            <div
              className="h-2 overflow-hidden rounded-full bg-surface"
              role="progressbar"
              aria-label="Progresso do questionário"
              aria-valuenow={progress}
              aria-valuemin={0}
              aria-valuemax={100}
            >
              <div
                className="h-full rounded-full bg-accent transition-all duration-500"
                style={{
                  width: `${progress}%`,
                }}
              />
            </div>
          </div>

          {/* PERGUNTA */}
          <div className="mb-8">
            <p className="text-xl leading-snug font-bold text-primary md:text-2xl">
              {question.text}
            </p>
          </div>

          {/* OPÇÕES */}
          <div className="space-y-3">
            {question.options.map(
              (option, index) => {
                const isSelected =
                  answers[currentQ] === option.type;

                return (
                  <button
                    key={`${question.id}-${index}`}
                    type="button"
                    onClick={() =>
                      handleAnswer(option.type)
                    }
                    aria-pressed={isSelected}
                    className={`group flex w-full items-center rounded-2xl border px-5 py-4 text-left text-sm leading-relaxed transition-all duration-300 ${
                      isSelected
                        ? "border-accent bg-accent/10 text-primary shadow-sm"
                        : "border-primary/10 bg-background text-primary/75 shadow-sm hover:border-accent/50 hover:bg-surface/45 hover:text-primary"
                    }`}
                  >
                    <span
                      className={`mr-4 flex h-8 w-8 shrink-0 items-center justify-center rounded-full border text-xs font-bold transition-colors ${
                        isSelected
                          ? "border-accent bg-accent text-white"
                          : "border-primary/15 bg-surface/50 text-primary/65 group-hover:border-accent group-hover:text-accent"
                      }`}
                    >
                      {String.fromCharCode(65 + index)}
                    </span>

                    {option.label}
                  </button>
                );
              }
            )}
          </div>

          {/* PERGUNTA ANTERIOR */}
          {currentQ > 0 && (
            <button
              type="button"
              onClick={handlePreviousQuestion}
              className="mt-8 text-sm font-medium text-primary/55 transition-colors hover:text-accent"
            >
              ← Pergunta anterior
            </button>
          )}
        </div>
      </div>
    );
  }

  // ==========================================
  // ECRÃ DE RESULTADOS
  // ==========================================

  if (step === "result" && hasCompletedQuiz) {
    const total = QUESTIONS.length;

    return (
      <div className="min-h-screen bg-background px-6 pt-16 pb-24 text-primary">
        <div className="mx-auto max-w-2xl space-y-8">

          {/* RESULTADO PRINCIPAL */}
          <div
            className="rounded-3xl border p-8 text-center shadow-sm"
            style={{
              background: profile.bg,
              borderColor: profile.border,
            }}
          >
            <div className="mb-4 text-5xl">
              {profile.emoji}
            </div>

            <div
              className="mb-4 inline-block rounded-full px-4 py-1.5 text-xs font-bold tracking-widest uppercase"
              style={{
                background: `${profile.color}22`,
                color: profile.color,
              }}
            >
              Perfil {profile.label}
            </div>

            <h2 className="mb-3 text-2xl font-black text-primary">
              {profile.tagline}
            </h2>

            <p className="text-sm leading-relaxed text-primary/75">
              {profile.description}
            </p>
          </div>

          {/* DISTRIBUIÇÃO DOS PERFIS */}
          <div className="rounded-2xl border border-primary/10 bg-surface/30 p-6 shadow-sm">
            <p className="mb-5 text-xs font-bold tracking-wider text-primary/65 uppercase">
              Distribuição do seu perfil
            </p>

            <div className="space-y-4">
              {DISC_TYPES.map((key) => {
                const item = PROFILES[key];

                const percentage = Math.round(
                  (scores[key] / total) * 100
                );

                const isMainProfile =
                  key === profileKey;

                return (
                  <div
                    key={key}
                    className="flex items-center gap-3"
                  >
                    <span
                      className="w-28 shrink-0 text-sm font-medium"
                      style={{
                        color: isMainProfile
                          ? item.color
                          : "#64748b",
                      }}
                    >
                      {item.emoji} {item.label}
                    </span>

                    <div className="h-2.5 flex-1 overflow-hidden rounded-full bg-primary/10">
                      <div
                        className="h-full rounded-full transition-all duration-700"
                        style={{
                          width: `${percentage}%`,
                          background: isMainProfile
                            ? item.color
                            : "#A47B67",
                        }}
                      />
                    </div>

                    <span className="w-10 text-right text-xs font-semibold text-primary/60">
                      {percentage}%
                    </span>
                  </div>
                );
              })}
            </div>
          </div>

          {/* ACOMPANHAMENTO */}
          <div className="rounded-2xl border border-primary/10 bg-surface/35 p-6 shadow-sm">
            <p className="mb-3 text-xs font-bold tracking-wider text-accent uppercase">
              Como o Frederico vai trabalhar consigo
            </p>

            <p className="text-sm leading-relaxed text-primary/75">
              {profile.howToWork}
            </p>
          </div>

          {/* FORMULÁRIO DE CONTACTO */}
          <div className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm">
            {!submitted ? (
              <>
                <p className="mb-2 text-base font-bold text-primary">
                  Partilhe o seu resultado
                  com o Frederico
                </p>

                <p className="mb-5 text-xs leading-relaxed text-primary/60">
                  O Frederico poderá analisar
                  o seu perfil e entrar em
                  contacto com imóveis
                  adaptados às suas preferências.
                </p>

                <form
                  onSubmit={(event) =>
                    void handleLeadSubmit(event)
                  }
                  className="space-y-4"
                >
                  {/* NOME */}
                  <input
                    required
                    type="text"
                    name="name"
                    autoComplete="name"
                    placeholder="O seu nome"
                    aria-label="O seu nome"
                    value={leadForm.name}
                    onChange={(event) =>
                      setLeadForm((current) => ({
                        ...current,
                        name: event.target.value,
                      }))
                    }
                    className="w-full rounded-xl border border-primary/15 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/40 transition-colors focus:border-accent focus:ring-1 focus:ring-accent/20 focus:outline-none"
                  />

                  {/* EMAIL */}
                  <input
                    required
                    type="email"
                    name="email"
                    autoComplete="email"
                    placeholder="Email"
                    aria-label="Email"
                    value={leadForm.email}
                    onChange={(event) =>
                      setLeadForm((current) => ({
                        ...current,
                        email: event.target.value,
                      }))
                    }
                    className="w-full rounded-xl border border-primary/15 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/40 transition-colors focus:border-accent focus:ring-1 focus:ring-accent/20 focus:outline-none"
                  />

                  {/* TELEFONE */}
                  <input
                    required
                    type="tel"
                    name="phone"
                    autoComplete="tel"
                    placeholder="Telefone"
                    aria-label="Telefone"
                    value={leadForm.phone}
                    onChange={(event) =>
                      setLeadForm((current) => ({
                        ...current,
                        phone: event.target.value,
                      }))
                    }
                    className="w-full rounded-xl border border-primary/15 bg-surface/25 px-4 py-3 text-sm text-primary placeholder:text-primary/40 transition-colors focus:border-accent focus:ring-1 focus:ring-accent/20 focus:outline-none"
                  />

                  {/* ERRO */}
                  {submitError && (
                    <p
                      role="alert"
                      className="text-xs text-red-600"
                    >
                      {submitError}
                    </p>
                  )}

                  {/* SUBMETER */}
                  <button
                    type="submit"
                    disabled={submitting}
                    className="w-full rounded-xl bg-accent py-3 font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
                  >
                    {submitting
                      ? "A enviar..."
                      : "Enviar perfil para o Frederico"}
                  </button>
                </form>
              </>
            ) : (
              /* CONFIRMAÇÃO */
              <div
                role="status"
                className="space-y-3 py-4 text-center"
              >
                <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-100 text-xl text-emerald-700">
                  ✓
                </div>

                <p className="font-semibold text-emerald-700">
                  Perfil enviado com sucesso!
                </p>

                <p className="text-xs text-primary/60">
                  O Frederico poderá analisar
                  o seu perfil e entrar em
                  contacto consigo.
                </p>
              </div>
            )}
          </div>

          {/* REINICIAR */}
          <button
            type="button"
            onClick={handleRestart}
            className="w-full py-2 text-sm font-medium text-primary/55 transition-colors hover:text-accent"
          >
            Refazer o teste
          </button>
        </div>
      </div>
    );
  }

  // ==========================================
  // ESTADO DE RECUPERAÇÃO
  // ==========================================

  return (
    <div className="flex min-h-screen items-center justify-center bg-background px-6 text-primary">
      <button
        type="button"
        onClick={handleRestart}
        className="rounded-xl bg-accent px-6 py-3 font-semibold text-white transition-all hover:bg-primary"
      >
        Recomeçar o questionário
      </button>
    </div>
  );
}
