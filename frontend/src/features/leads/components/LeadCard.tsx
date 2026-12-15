import LeadStatusBadge from "./LeadStatusBadge";
import LeadAssignment from "./LeadAssignment";

import type {
  Lead,
  LeadStatus,
} from "../types/lead";

import type {
  LeadAssignmentConsultant,
} from "./LeadAssignment";

import {
  STATUS_OPTIONS,
  STATUS_LABELS,
} from "../constants/leadStatus";

import {
  isLeadStatus,
} from "../utils/leadGuard";

// ==========================================
// PROPRIEDADES
// ==========================================

interface LeadCardProps {
  lead: Lead;

  isAdmin: boolean;
  currentUserId: number | null;

  updating: boolean;
  disabled: boolean;

  consultants?: LeadAssignmentConsultant[];

  onStatusChange: (
    leadId: number,
    status: LeadStatus
  ) => Promise<void>;

  onAssign: (
    leadId: number,
    consultantId: number
  ) => Promise<void>;
}

// ==========================================
// FORMATAR DATA
// ==========================================

function formatDate(
  value: string
): string {
  if (!value) {
    return "";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleDateString("pt-PT", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

// ==========================================
// COMPONENTE
// ==========================================

export default function LeadCard({
  lead,
  isAdmin,
  currentUserId,
  updating,
  disabled,
  consultants = [],
  onStatusChange,
  onAssign,
}: LeadCardProps) {
  const isMyLead =
    currentUserId !== null &&
    lead.consultantId === currentUserId;

  return (
    <article
      className="flex flex-col gap-3 px-6 py-5 transition-colors duration-300 hover:bg-white/5 md:flex-row md:items-center md:gap-6"
    >
      {/* =====================================
          INFORMAÇÃO PRINCIPAL
         ===================================== */}

      <div className="min-w-0 flex-1">
        {/* NOME E ESTADO */}

        <div className="mb-2 flex flex-wrap items-center gap-2">
          <p className="truncate text-sm font-semibold text-white">
            {lead.clientName}
          </p>

          <LeadStatusBadge
            status={lead.status}
          />

          {/* LEAD SEM CONSULTOR */}

          {lead.consultantId === null && (
            <span className="rounded-full border border-white/15 bg-white/5 px-2.5 py-1 text-[10px] font-semibold text-surface/60">
              Sem consultor
            </span>
          )}

          {/* LEAD DO PROPRIETÁRIO */}

          {isAdmin && isMyLead && (
            <span className="rounded-full border border-accent/20 bg-accent/5 px-2.5 py-1 text-[10px] font-semibold text-accent">
              Minha lead
            </span>
          )}

          {/* LEAD DA EQUIPA */}

          {isAdmin &&
            lead.consultantId !== null &&
            !isMyLead && (
              <span className="rounded-full border border-white/15 bg-white/5 px-2.5 py-1 text-[10px] font-semibold text-surface/70">
                Consultor #{lead.consultantId}
              </span>
            )}
        </div>

        {/* CONTACTOS */}

        <p className="truncate text-xs text-surface/70">
          {lead.email || "—"}

          {lead.phone
            ? ` · ${lead.phone}`
            : ""}
        </p>

        {/* MENSAGEM */}

        {lead.message && (
          <p className="mt-2 line-clamp-2 text-xs leading-relaxed text-surface/65">
            {lead.message}
          </p>
        )}

        {/* IMÓVEL */}

        {lead.realEstateId !== null && (
          <p className="mt-2 text-[11px] text-surface/55">
            Imóvel #{lead.realEstateId}
          </p>
        )}

        {/* DATA */}

        {lead.createdAt && (
          <p className="mt-2 text-[11px] text-surface/50">
            {formatDate(lead.createdAt)}
          </p>
        )}
      </div>

      {/* =====================================
          AÇÕES
         ===================================== */}

      <div className="flex shrink-0 flex-wrap items-center gap-2">
        {/* ALTERAR ESTADO */}

        <select
          value={lead.status}
          onChange={(event) => {
            const newStatus =
              event.target.value;

            if (isLeadStatus(newStatus)) {
              void onStatusChange(
                lead.leadId,
                newStatus
              );
            }
          }}
          disabled={disabled}
          aria-label={`Alterar estado de ${lead.clientName}`}
          className="rounded-lg border border-white/15 bg-primary px-3 py-2 text-xs text-white transition-colors duration-300 focus:border-accent focus:outline-none focus:ring-1 focus:ring-accent/20 disabled:cursor-not-allowed disabled:opacity-50"
        >
          {!isLeadStatus(lead.status) && (
            <option value={lead.status}>
              {lead.status}
            </option>
          )}

          {STATUS_OPTIONS.map((status) => (
            <option
              key={status}
              value={status}
            >
              {STATUS_LABELS[status]}
            </option>
          ))}
        </select>

        {/* ATRIBUIÇÃO DE CONSULTOR */}

        {isAdmin && currentUserId !== null && (
          <LeadAssignment
            leadId={lead.leadId}
            consultantId={lead.consultantId}
            currentUserId={currentUserId}
            consultants={consultants}
            disabled={disabled}
            onAssign={onAssign}
          />
        )}

        {/* INDICADOR DE PROCESSAMENTO */}

        {updating && (
          <span
            role="status"
            className="text-xs text-accent"
          >
            A guardar...
          </span>
        )}
      </div>
    </article>
  );
}