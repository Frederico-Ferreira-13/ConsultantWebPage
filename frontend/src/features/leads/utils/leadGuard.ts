import { STATUS_OPTIONS } from "../constants/leadStatus";

import type {
  Lead,
  LeadStatus,
} from "../types/lead";

export function isLeadStatus(
  value: string
): value is LeadStatus {
  return STATUS_OPTIONS.some(
    (status) => status === value
  );
}

export function isLead(
  value: unknown
): value is Lead {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  const validRealEstateId =
    item.realEstateId === null ||
    typeof item.realEstateId === "number";

  const validConsultantId =
    item.consultantId === null ||
    typeof item.consultantId === "number";

  return (
    typeof item.leadId === "number" &&
    Number.isInteger(item.leadId) &&
    item.leadId > 0 &&
    validRealEstateId &&
    validConsultantId &&
    typeof item.clientName === "string" &&
    typeof item.email === "string" &&
    typeof item.phone === "string" &&
    typeof item.message === "string" &&
    typeof item.status === "string" &&
    isLeadStatus(item.status) &&
    typeof item.createdAt === "string"
  );
}

export function parseLeads(
  value: unknown
): Lead[] {
  if (!Array.isArray(value)) {
    throw new Error(
      "A API devolveu uma lista de leads inválida."
    );
  }

  if (!value.every(isLead)) {
    throw new Error(
      "A API devolveu uma ou mais leads com dados inválidos."
    );
  }

  return value;
}