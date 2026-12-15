import { useState } from "react";

// ==========================================
// TIPOS
// ==========================================

export interface LeadAssignmentConsultant {
  userId: number;
  fullName: string;
}

interface LeadAssignmentProps {
  leadId: number;
  consultantId: number | null;
  currentUserId: number;
  consultants?: LeadAssignmentConsultant[];
  disabled?: boolean;
  onAssign: (
    leadId: number,
    consultantId: number
  ) => Promise<void>;
}

// ==========================================
// COMPONENTE
// ==========================================

export default function LeadAssignment({
  leadId,
  consultantId,
  currentUserId,
  consultants = [],
  disabled = false,
  onAssign,
}: LeadAssignmentProps) {
  const [selectedConsultantId, setSelectedConsultantId] =
    useState<string>("");

  const [submitting, setSubmitting] =
    useState<boolean>(false);

  // ========================================
  // PREPARAR CONSULTORES
  // ========================================

  const availableConsultants =
    consultants.filter(
      (consultant) =>
        consultant.userId > 0 &&
        consultant.userId !== currentUserId
    );

  const canAssignToMe =
    consultantId !== currentUserId;

  // ========================================
  // ATRIBUIR LEAD
  // ========================================

  const handleAssign = async (
    targetConsultantId: number
  ): Promise<void> => {
    if (
      disabled ||
      submitting ||
      targetConsultantId <= 0 ||
      targetConsultantId === consultantId
    ) {
      return;
    }

    setSubmitting(true);

    try {
        await onAssign(
            leadId,
            targetConsultantId
        );

        setSelectedConsultantId("");
        } catch {
        // A página principal apresenta a mensagem
        // de erro devolvida pelo serviço.
        } finally {
        setSubmitting(false);
        }
    };

  const isDisabled = disabled || submitting;

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="flex flex-wrap items-center gap-2">
      {/* ATRIBUIR AO PROPRIETÁRIO */}

      {canAssignToMe && (
        <button
          type="button"
          onClick={() =>
            void handleAssign(currentUserId)
          }
          disabled={isDisabled}
          className="whitespace-nowrap rounded-lg border border-accent/30 bg-accent/10 px-3 py-2 text-xs font-medium text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
        >
          {submitting
            ? "A atribuir..."
            : "Atribuir a mim"}
        </button>
      )}

      {/* ATRIBUIR A OUTRO CONSULTOR */}

      {availableConsultants.length > 0 && (
        <div className="flex flex-wrap items-center gap-2">
          <select
            value={selectedConsultantId}
            onChange={(event) =>
              setSelectedConsultantId(
                event.target.value
              )
            }
            disabled={isDisabled}
            aria-label="Escolher consultor responsável"
            className="rounded-lg border border-white/15 bg-primary px-3 py-2 text-xs text-white transition-colors focus:border-accent focus:outline-none disabled:cursor-not-allowed disabled:opacity-50"
          >
            <option value="">
              Escolher consultor
            </option>

            {availableConsultants.map(
              (consultant) => (
                <option
                  key={consultant.userId}
                  value={consultant.userId}
                  disabled={
                    consultant.userId ===
                    consultantId
                  }
                >
                  {consultant.fullName}
                </option>
              )
            )}
          </select>

          <button
            type="button"
            disabled={
              isDisabled ||
              selectedConsultantId === "" ||
              Number(selectedConsultantId) ===
                consultantId
            }
            onClick={() =>
              void handleAssign(
                Number(selectedConsultantId)
              )
            }
            className="rounded-lg border border-accent/30 bg-accent/10 px-3 py-2 text-xs font-medium text-accent transition-colors hover:bg-accent hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
          >
            {submitting
              ? "A atribuir..."
              : "Atribuir"}
          </button>
        </div>
      )}
    </div>
  );
}