import type { ReactNode } from "react";

import { useAuth } from "../../features/auth/hooks/useAuth";

// ==========================================
// TIPOS
// ==========================================

interface DashboardCardProps {
  title: string;
  value: string;
  description: string;
  icon: ReactNode;
}

// ==========================================
// COMPONENTE DE INDICADORES
// ==========================================

function DashboardCard({
  title,
  value,
  description,
  icon,
}: DashboardCardProps) {
  return (
    <div className="rounded-2xl border border-white/10 bg-white/5 p-5 transition-colors hover:border-accent/30">

      <div className="mb-5 flex items-center justify-between">

        <span className="text-xs font-medium text-slate-400">
          {title}
        </span>

        <span className="rounded-xl bg-accent/10 p-2.5 text-accent">
          {icon}
        </span>

      </div>

      <p className="text-3xl font-semibold tracking-tight text-white">
        {value}
      </p>

      <p className="mt-2 text-xs text-slate-500">
        {description}
      </p>

    </div>
  );
}

// ==========================================
// ÍCONE DOS CARTÕES
// ==========================================

function MetricIcon({
  type,
}: {
  type: "properties" | "leads" | "visits" | "evaluations";
}) {
  const paths = {
    properties:
      "M3 10.5 12 3l9 7.5V21H3V10.5ZM9 21v-8h6v8",
    leads:
      "M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2m14-14a4 4 0 0 1 0 8m6 6v-2a4 4 0 0 0-3-3.87M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8",
    visits:
      "M8 3v4m8-4v4M3 10h18M5 5h14a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2Zm4 10 2 2 4-4",
    evaluations:
      "M9 3h6m-8 0H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V5a2 2 0 0 0-2-2h-1M8 12h8m-8 4h5",
  };

  return (
    <svg
      className="h-5 w-5"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.5"
      strokeLinecap="round"
      strokeLinejoin="round"
      viewBox="0 0 24 24"
      aria-hidden="true"
    >
      <path d={paths[type]} />
    </svg>
  );
}

// ==========================================
// DASHBOARD DO CONSULTOR
// ==========================================

export default function ConsultantOverview() {
  const { user } = useAuth();

  const displayName =
    user?.userName || "Consultor";

  return (
    <div className="mx-auto max-w-7xl space-y-8">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <section>
        <p className="mb-2 text-[11px] font-semibold tracking-[0.18em] text-accent uppercase">
          Painel de controlo
        </p>

        <h1 className="text-2xl font-bold tracking-tight text-white sm:text-3xl">
          Olá, {displayName}
        </h1>

        <p className="mt-2 text-sm text-slate-400">
          Acompanha a tua atividade imobiliária
          e gere as oportunidades que te são
          atribuídas.
        </p>
      </section>

      {/* =====================================
          INDICADORES
         ===================================== */}

      <section
        aria-label="Indicadores de atividade"
        className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4"
      >

        <DashboardCard
          title="Os meus imóveis"
          value="—"
          description="Imóveis sob a tua responsabilidade"
          icon={<MetricIcon type="properties" />}
        />

        <DashboardCard
          title="Leads recebidas"
          value="—"
          description="Contactos atribuídos à tua conta"
          icon={<MetricIcon type="leads" />}
        />

        <DashboardCard
          title="Visitas agendadas"
          value="—"
          description="Próximas visitas aos imóveis"
          icon={<MetricIcon type="visits" />}
        />

        <DashboardCard
          title="Avaliações pendentes"
          value="—"
          description="Pedidos que aguardam acompanhamento"
          icon={<MetricIcon type="evaluations" />}
        />

      </section>

      {/* =====================================
          ATIVIDADE
         ===================================== */}

      <section className="grid gap-5 lg:grid-cols-3">

        {/* LEADS RECENTES */}

        <div className="rounded-2xl border border-white/10 bg-white/5 lg:col-span-2">

          <div className="border-b border-white/10 px-5 py-4">
            <h2 className="text-sm font-semibold text-white">
              Leads recentes
            </h2>

            <p className="mt-1 text-xs text-slate-500">
              Últimos contactos atribuídos
            </p>
          </div>

          <div className="flex min-h-56 flex-col items-center justify-center px-6 py-10 text-center">

            <div className="mb-4 rounded-full bg-white/5 p-4">
              <MetricIcon type="leads" />
            </div>

            <p className="text-sm font-medium text-slate-200">
              Área de leads
            </p>

            <p className="mt-2 max-w-sm text-xs leading-relaxed text-slate-500">
              As leads atribuídas ao consultor
              serão apresentadas aqui assim que
              ligarmos esta página à API.
            </p>

          </div>
        </div>

        {/* PRÓXIMAS VISITAS */}

        <div className="rounded-2xl border border-white/10 bg-white/5">

          <div className="border-b border-white/10 px-5 py-4">
            <h2 className="text-sm font-semibold text-white">
              Próximas visitas
            </h2>

            <p className="mt-1 text-xs text-slate-500">
              Agenda do consultor
            </p>
          </div>

          <div className="flex min-h-56 flex-col items-center justify-center px-5 py-10 text-center">

            <div className="mb-4 rounded-full bg-white/5 p-4">
              <MetricIcon type="visits" />
            </div>

            <p className="text-sm font-medium text-slate-200">
              Agenda de visitas
            </p>

            <p className="mt-2 text-xs leading-relaxed text-slate-500">
              As visitas agendadas serão
              apresentadas depois da integração
              com o Backend.
            </p>

          </div>
        </div>

      </section>

      {/* =====================================
          RODAPÉ INFORMATIVO
         ===================================== */}

      <p className="border-t border-white/10 pt-5 text-xs text-slate-500">
        Pedro Fernandes Real Estate ·
        Área reservada a consultores
      </p>

    </div>
  );
}